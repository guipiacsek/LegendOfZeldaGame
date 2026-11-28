using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using FiveGuysFixed.GameStates;

namespace FiveGuysFixed.HUD
{
    public class Hearts : IHUDElement
    {
        private Rectangle fullHeartRectangle = new Rectangle(645, 117, 8, 8);
        private Rectangle halfHeartRectangle = new Rectangle(636, 117, 8, 8);
        private Rectangle emptyHeartRectangle = new Rectangle(627, 117, 8, 8);
        private static int heartsPositionX = 935;
        private static int heartsPositionY = 880 + 168;
        private static int scale = 9;

        public Hearts() { }

        // 3 hearts, 2 health each: full, half or empty
        public void Draw(SpriteBatch spriteBatch)
        {
            for (int i = 0; i < 3; i++)
            {
                int h = GameState.PlayerState.health - 2 * i;
                Rectangle source = h >= 2 ? fullHeartRectangle : h == 1 ? halfHeartRectangle : emptyHeartRectangle;
                Vector2 pos = new Vector2(heartsPositionX + i * 8 * scale, heartsPositionY);
                spriteBatch.Draw(GameState.contentLoader.HudTexture, pos, source, Color.White, 0, Vector2.Zero, scale, SpriteEffects.None, 0f);
            }
        }

        public void Update(GameTime gametime)
        {
            // No need to update anything for now.
        }
    }
}
