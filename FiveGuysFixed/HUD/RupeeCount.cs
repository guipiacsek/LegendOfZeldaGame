using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using FiveGuysFixed.GameStates;

namespace FiveGuysFixed.HUD
{
    // green rupees, red rupees and keys, each as "icon x count" (any number of digits; it used to stop at 9)
    public class RupeeCount : IHUDElement
    {
        private static readonly Rectangle GreenRupee = new Rectangle(35, 2, 14, 26);  // rupeeSprite.png
        private static readonly Rectangle RedRupee = new Rectangle(35, 58, 14, 26);
        private static readonly Rectangle KeyIcon = new Rectangle(579, 156, 8, 16);   // HUDClean.png
        private static readonly Rectangle XMark = new Rectangle(519, 117, 8, 8);
        private const int X = 430, GreenY = 880 + 115, RedY = 880 + 170, KeyY = 880 + 225;
        private const float DigitScale = 4f;

        public RupeeCount() { }

        public void Draw(SpriteBatch spriteBatch)
        {
            var loader = GameState.contentLoader;
            var ps = GameState.PlayerState;
            DrawRow(spriteBatch, loader.rupeeTexture, GreenRupee, 1.5f, GreenY, ps.greenRupees);
            DrawRow(spriteBatch, loader.rupeeTexture, RedRupee, 1.5f, RedY, ps.redRupees);
            DrawRow(spriteBatch, loader.HudTexture, KeyIcon, 2.5f, KeyY, ps.keyCount);
        }

        private static void DrawRow(SpriteBatch spriteBatch, Texture2D iconTexture, Rectangle icon, float iconScale, int y, int count)
        {
            spriteBatch.Draw(iconTexture, new Vector2(X, y), icon, Color.White, 0, Vector2.Zero, iconScale, SpriteEffects.None, 0f);
            spriteBatch.Draw(GameState.contentLoader.HudTexture, new Vector2(X + 28, y + 3), XMark, Color.White, 0, Vector2.Zero, DigitScale, SpriteEffects.None, 0f);
            DrawNumber(spriteBatch, count, new Vector2(X + 60, y + 3));
        }

        // draws a number with the HUD's pixel-font digits (they sit right after the "x" in HUDClean.png)
        public static void DrawNumber(SpriteBatch spriteBatch, int value, Vector2 position)
        {
            string digits = Math.Max(0, value).ToString();
            for (int i = 0; i < digits.Length; i++)
            {
                var source = new Rectangle(519 + 9 * (digits[i] - '0' + 1), 117, 8, 8);
                spriteBatch.Draw(GameState.contentLoader.HudTexture, position + new Vector2(i * 8 * DigitScale, 0), source, Color.White, 0, Vector2.Zero, DigitScale, SpriteEffects.None, 0f);
            }
        }

        public void Update(GameTime gametime) { }
    }
}
