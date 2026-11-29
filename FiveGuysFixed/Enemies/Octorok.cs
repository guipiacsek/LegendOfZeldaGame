using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FiveGuysFixed.Enemies
{
    public class Octorok : Enemy
    {
        public Octorok(Vector2 position, Texture2D enemyTexture)
            : base(position, null)
        {
            SetFacingSprites(enemyTexture, 304, downX: 16, upX: 112, rightX: 80, leftX: 48);
        }
    }
}
