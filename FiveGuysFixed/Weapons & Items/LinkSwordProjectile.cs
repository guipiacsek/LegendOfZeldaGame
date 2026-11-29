using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using FiveGuysFixed.Animation;
using FiveGuysFixed.GameStates;
using FiveGuysFixed.Common;

namespace FiveGuysFixed.Projectiles
{
    // Something Link sends flying in a straight line: a sword beam, a short sword swing, or an arrow.
    public class LinkSwordProjectile : IProjectile
    {
        private const float Speed = 10f, Scale = 5f;

        private readonly Sprite sprite;
        private readonly Dir dir;
        private readonly int flightFrames, stillFrames;
        private Vector2 position;
        private Vector2 velocity;
        private bool isFinished;
        private int currentTime;

        // upX / sideX: where the up-pointing and right-pointing pictures are in the sheet (same row)
        private LinkSwordProjectile(Texture2D texture, Vector2 start, Dir dir, int upX, int sideX, int sourceY, int flightFrames, int stillFrames)
        {
            position = start;
            this.dir = dir;
            this.flightFrames = flightFrames;
            this.stillFrames = stillFrames;
            bool vertical = dir == Dir.UP || dir == Dir.DOWN;
            sprite = vertical ? new Sprite(texture, upX, sourceY, 8, 16, 1) : new Sprite(texture, sideX, sourceY, 16, 16, 1);
            velocity = dir switch
            {
                Dir.UP => new Vector2(0, -Speed),
                Dir.DOWN => new Vector2(0, Speed),
                Dir.LEFT => new Vector2(-Speed, 0),
                _ => new Vector2(Speed, 0),
            };
        }

        // at full health the sword fires a beam across the room; otherwise it is a short swing in front of Link
        public static LinkSwordProjectile Sword(Texture2D texture, Vector2 start, Dir dir, bool beam)
        {
            bool white = GameState.PlayerState.heldWeapon == WeaponType.WHITESWORD;
            return new LinkSwordProjectile(texture, start, dir, white ? 36 : 1, white ? 45 : 10, 154,
                flightFrames: beam ? 35 : 3, stillFrames: beam ? 10 : 4);
        }

        public static LinkSwordProjectile Arrow(Texture2D texture, Vector2 start, Dir dir)
        {
            return new LinkSwordProjectile(texture, start, dir, 1, 10, 185, flightFrames: 60, stillFrames: 0);
        }

        public bool isEnemyProjectile()
        {
            return false;
        }

        public void Update(GameTime gameTime)
        {
            if (currentTime < flightFrames)
            {
                position += velocity;
            }
            else if (currentTime >= flightFrames + stillFrames)
            {
                isFinished = true;
            }
            currentTime++;

            sprite.Update(gameTime);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            var flip = dir == Dir.LEFT ? SpriteEffects.FlipHorizontally : dir == Dir.DOWN ? SpriteEffects.FlipVertically : SpriteEffects.None;
            sprite.Draw(spriteBatch, position, null, Scale, flip);
        }

        public bool IsFinished()
        {
            return isFinished;
        }

        // centered on the drawn picture, same size
        public Rectangle BoundingBox
        {
            get
            {
                int w = (int)(sprite.Width * Scale), h = (int)(sprite.Height * Scale);
                return new Rectangle((int)position.X - w / 2, (int)position.Y - h / 2, w, h);
            }
        }
    }
}
