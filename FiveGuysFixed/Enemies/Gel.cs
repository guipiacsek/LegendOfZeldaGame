using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FiveGuysFixed.Enemies
{
    public class Gel : Enemy
    {
        public Gel(Vector2 position, Texture2D enemyTexture)
            : base(position, new EnemySprite(enemyTexture, 16, 0, 16, 16, 2), 3.5f) { }
    }
}
