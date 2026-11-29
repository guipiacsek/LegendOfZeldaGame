using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FiveGuysFixed.Enemies
{
    public class Stalfos : Enemy
    {
        public Stalfos(Vector2 position, Texture2D enemyTexture)
            : base(position, new EnemySprite(enemyTexture, 16, 96, 16, 16, 2)) { }

        protected override float SpeedFactor => 0.9f;
    }
}
