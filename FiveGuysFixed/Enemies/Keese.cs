using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FiveGuysFixed.Enemies
{
    public class Keese : Enemy
    {
        public Keese(Vector2 position, Texture2D enemyTexture)
            : base(position, new EnemySprite(enemyTexture, 16, 32, 16, 16, 2)) { }

        protected override float SpeedFactor => 1.2f;
    }
}
