using System;
using FiveGuysFixed.Animation;
using FiveGuysFixed.Common;
using FiveGuysFixed.GameStates;
using FiveGuysFixed.Projectiles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace FiveGuysFixed.LinkPlayer
{
    public class Player : IPlayer
    {
        private const int MaxHealth = 6;
        private const float BoomerangSpeed = 10f;

        private LinkWalkAnimation linkSprite;
        private LinkSwordAnimation swordAnimation;

        private SoundEffect harmedSound; // harmed sound
        private SoundEffect hitSound;    // hit sound
        public SoundEffect ItemPickupSound; // item pickup sound

        private bool isInvincible;
        private float invincibilityTimer;

        public bool IsInvincible => isInvincible;
        public double Rad { get { return Math.Max(linkSprite.Height, linkSprite.Width); } }
        public Vector2 position { get { return GameState.PlayerState.position; } }

        private Game1 game;
        public Player(Game1 game)
        {
            this.game = game;
            linkSprite = new LinkWalkAnimation();
            swordAnimation = new LinkSwordAnimation();
            GameState.PlayerState.health = MaxHealth;
        }

        public void Move(Dir newDir)
        {
            GameState.PlayerState.direction = newDir;
            linkSprite.animate();
            GameState.PlayerState.isMoving = true;
            linkSprite.facingDirection(newDir);
        }

        public void Idle()
        {
            GameState.PlayerState.isMoving = false;
            linkSprite.idle();
        }

        // swings the held sword; does nothing without a sword or mid-swing
        public void Attack()
        {
            var ps = GameState.PlayerState;
            if (ps.isAttacking || (ps.heldWeapon != WeaponType.WOODSWORD && ps.heldWeapon != WeaponType.WHITESWORD))
                return;

            ps.isAttacking = true;
            bool beam = ps.health >= MaxHealth; // the sword beam only fires at full health
            GameState.roomManager.getCurrentRoom().Projectiles.Add(swordAnimation.GetSwordProjectile(ps.direction, ps.position, beam));
            hitSound?.Play(volume: 0.3f, pitch: 0.0f, pan: 0.0f);
        }

        // fires an arrow if Link has the bow; each arrow costs one green rupee
        public void ShootArrow()
        {
            var ps = GameState.PlayerState;
            if (!ps.hasBow || ps.greenRupees < 1) return;

            ps.greenRupees--;
            GameState.roomManager.getCurrentRoom().Projectiles.Add(
                LinkSwordProjectile.Arrow(GameState.contentLoader.swordTexture, ps.position, ps.direction));
            hitSound?.Play(volume: 0.3f, pitch: 0.3f, pan: 0.0f);
        }

        // throws Link's boomerang in the facing direction; only one can be out at a time
        public void ThrowBoomerang()
        {
            var projectiles = GameState.roomManager.getCurrentRoom().Projectiles;
            if (projectiles.Exists(p => p is Boomerang)) return;

            Vector2 startPos = GameState.PlayerState.position;
            Vector2 velocity = GameState.PlayerState.direction switch
            {
                Dir.UP => new Vector2(0, -BoomerangSpeed),
                Dir.DOWN => new Vector2(0, BoomerangSpeed),
                Dir.LEFT => new Vector2(-BoomerangSpeed, 0),
                _ => new Vector2(BoomerangSpeed, 0),
            };
            startPos += Vector2.Normalize(velocity) * 20;

            projectiles.Add(new Boomerang(GameState.contentLoader.swordTexture, startPos.X, startPos.Y, velocity));
        }

        // uses the item equipped in the B slot: drops a bomb (already paid for in the shop) or eats food (heals one)
        public void UseBItem()
        {
            var slot = GameState.EquippedB;
            if (slot == null) return;

            int count = slot.GetCount();
            if (count > 0)
            {
                if (slot.Name == "Bomb")
                {
                    GameState.PendingBomb = true;
                    GameState.PendingPos = GameState.PlayerState.position;
                }
                else if (slot.Name == "Food")
                {
                    Heal(1);
                }
                slot.SetCount(--count);
            }
            if (count <= 0) GameState.EquippedB = null;
        }

        public void Draw(SpriteBatch _spriteBatch)
        {
            if (GameState.PlayerState.isAttacking)
            {
                swordAnimation.Draw(_spriteBatch);
            }
            else
            {
                var ps = GameState.PlayerState;
                Vector2 drawPos = GameState.Smooth(ps.previousPosition, ps.position) + ps.transitionOffset;
                linkSprite.Draw(_spriteBatch, drawPos);
            }
        }

        public void Update(GameTime gt)
        {
            Vector2 newPos = GameState.PlayerState.position;
            if (GameState.PlayerState.isMoving)
            {
                if (GameState.PlayerState.direction == Dir.UP)
                {
                    newPos.Y -= 5;
                }
                else if (GameState.PlayerState.direction == Dir.DOWN)
                {
                    newPos.Y += 5;
                }
                else if (GameState.PlayerState.direction == Dir.RIGHT)
                {
                    newPos.X += 5;
                }
                else if (GameState.PlayerState.direction == Dir.LEFT)
                {
                    newPos.X -= 5;
                }
            }
            GameState.PlayerState.position = newPos;
            if (GameState.PlayerState.isAttacking)
            {
                swordAnimation.Update(gt);
            }
            else
            {
                linkSprite.Update(gt);
            }

            if (isInvincible)
            {
                invincibilityTimer -= (float)gt.ElapsedGameTime.TotalSeconds;
                if (invincibilityTimer <= 0)
                {
                    isInvincible = false;
                }
            }
        }

        public void LoadContent(ContentManager content)
        {
            linkSprite.LoadContent(content);
            swordAnimation.LoadContent(content);
            harmedSound = content.Load<SoundEffect>("harmed");
            hitSound = content.Load<SoundEffect>("hit");
            ItemPickupSound = content.Load<SoundEffect>("item-pick-up");
        }

        // full restart: fresh player, fresh rooms (enemies and items back), back to room 1.
        // keepStats: a retry inside the same run (R key, game over) keeps time, kills and deaths for the win screen.
        public void Reset(bool keepStats = false)
        {
            GameState.PlayerState = new PlayerState(new Vector2(GameState.WindowWidth / 2, GameState.WindowHeight / 2));
            isInvincible = false;
            MovementCommandManager.Clear();
            GameState.EquippedB = null;
            GameState.PendingBomb = false;
            GameState.collectedItems.Clear();
            GameState.itemsToRemove.Clear();
            GameState.VisitedRooms.Clear();
            if (!keepStats) GameState.Stats = new RunStats();
            GameState.roomManager.LoadRooms();
            GameState.roomManager.SwitchRoom(1);
        }

        public void TakeDamage(int damage)
        {
            if (isInvincible) return;

            linkSprite.takeDamage();
            GameState.PlayerState.health -= damage;
            harmedSound?.Play();
            if (GameState.PlayerState.health <= 0 && GameStateManager.CurrentState is not GameOverState)
            {
                GameStateManager.SetState(new GameOverState(game));
            }
        }

        public void Heal(int healing)
        {
            linkSprite.heal();
            GameState.PlayerState.health = Math.Min(GameState.PlayerState.health + healing, MaxHealth);
        }

        public void SetInvincibility(float duration)
        {
            isInvincible = true;
            invincibilityTimer = duration;
        }
    }
}
