using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using FiveGuysFixed.Sprites;
using FiveGuysFixed.GameStates;
using FiveGuysFixed.Config;
using FiveGuysFixed.RoomHandling;

namespace FiveGuysFixed.Enemies
{
    // Shared enemy behavior: walk in a direction, pick a new one every TurnFrames steps, take damage, drop loot.
    public abstract class Enemy : IEnemy
    {
        protected static readonly Random rnd = new Random();
        private const int TurnFrames = 45;
        // enemies now walk all the time (they used to move 15 steps, then freeze for 30), so they walk slower
        private const float WalkSpeed = 0.5f;
        private const float HitboxSize = 0.8f; // hitbox is 80% of the drawn sprite, centered on it

        public Vector2 Position { get; set; }
        public Vector2 PreviousPosition; // position one game step ago, for smooth drawing
        protected ISprite sprite;
        public int health = 1;
        public float scale = 5.0f;
        protected Vector2 velocity;
        private int turnTimer;
        private ISprite[] facingSprites; // down, up, right, left; null for enemies that look the same every way

        protected virtual float SpeedFactor => 1f;

        public Enemy(Vector2 position, ISprite sprite, float scale = 5f)
        {
            Position = position;
            PreviousPosition = position;
            this.sprite = sprite;
            this.scale = scale;
        }

        // one sprite per direction, made once (making a new one on every turn restarted the animation)
        protected void SetFacingSprites(Texture2D texture, int sourceY, int downX, int upX, int rightX, int leftX)
        {
            facingSprites = new ISprite[]
            {
                new EnemySprite(texture, downX, sourceY, 16, 16, 2),
                new EnemySprite(texture, upX, sourceY, 16, 16, 2),
                new EnemySprite(texture, rightX, sourceY, 16, 16, 2),
                new EnemySprite(texture, leftX, sourceY, 16, 16, 2),
            };
            sprite = facingSprites[0];
        }

        public void TakeDamage(int damage)
        {
            health -= damage;
            var room = GameState.roomManager.getCurrentRoom();
            if (health <= 0 && room.Enemies.Remove(this))
            {
                GameState.Stats.Kills++;
                RoomContents.DropLoot(room, Position);
            }
        }

        public virtual void Update(GameTime gameTime)
        {
            if (--turnTimer <= 0)
            {
                ChooseDirection();
                turnTimer = TurnFrames;
            }
            Position += velocity;
            sprite.Update(gameTime);
        }

        protected virtual void ChooseDirection()
        {
            Vector2 dir = DifficultyManager.Instance.ShouldEnemiesTrackPlayer()
                ? EnemyAI.GetMovementDirection(Position)
                : rnd.Next(4) switch { 0 => new Vector2(0, 1), 1 => new Vector2(0, -1), 2 => new Vector2(1, 0), _ => new Vector2(-1, 0) };

            velocity = dir * EnemyAI.GetEnemySpeed() * WalkSpeed * SpeedFactor;

            if (facingSprites != null && dir != Vector2.Zero)
                sprite = facingSprites[Math.Abs(dir.Y) > Math.Abs(dir.X) ? (dir.Y > 0 ? 0 : 1) : (dir.X > 0 ? 2 : 3)];
        }

        public virtual void Draw(SpriteBatch spriteBatch)
        {
            Draw(spriteBatch, Vector2.Zero);
        }

        public virtual void Draw(SpriteBatch spriteBatch, Vector2 offset)
        {
            Vector2 at = GameState.IsTransitioning ? Position : GameState.Smooth(PreviousPosition, Position);
            sprite.Draw(spriteBatch, at + offset, null, scale);
        }

        // centered on the enemy, like the sprite
        public virtual Rectangle BoundingBox
        {
            get
            {
                int size = (int)(sprite.Width * scale * HitboxSize);
                return new Rectangle((int)Position.X - size / 2, (int)Position.Y - size / 2, size, size);
            }
        }
    }
}
