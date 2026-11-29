using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FiveGuysFixed.Enemies
{
    public class Moblin : Enemy
    {
        public Moblin(Vector2 position, Texture2D enemyTexture)
            : base(position, null)
        {
            SetFacingSprites(enemyTexture, 320, downX: 16, upX: 48, rightX: 80, leftX: 112);
        }
    }
}
