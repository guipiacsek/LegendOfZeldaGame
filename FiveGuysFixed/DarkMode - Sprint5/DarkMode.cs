using System;
using FiveGuysFixed.GameStates;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FiveGuysFixed.DarkMode
{
    // Darkness with a soft circle of light around Link: a small circle picture, plus plain black everywhere else.
    // (It used to be one 8000x8000 picture: 244 MB of the game's 305 MB of content.)
    internal class DarkMode
    {
        public void draw(SpriteBatch spriteBatch)
        {
            Texture2D circle = GameState.contentLoader.darkModeTexture;
            Texture2D pixel = GameState.contentLoader.Pixel;
            var ps = GameState.PlayerState;
            Vector2 center = GameState.Smooth(ps.previousPosition, ps.position) + ps.transitionOffset;

            int size = circle.Width;
            int left = (int)center.X - size / 2, top = (int)center.Y - size / 2;
            int w = GameState.WindowWidth, h = GameState.WindowHeight;

            spriteBatch.Draw(circle, new Vector2(left, top), Color.White);
            spriteBatch.Draw(pixel, new Rectangle(0, 0, w, Math.Max(0, top)), Color.Black);                                  // above
            spriteBatch.Draw(pixel, new Rectangle(0, top + size, w, Math.Max(0, h - top - size)), Color.Black);              // below
            spriteBatch.Draw(pixel, new Rectangle(0, top, Math.Max(0, left), size), Color.Black);                            // left
            spriteBatch.Draw(pixel, new Rectangle(left + size, top, Math.Max(0, w - left - size), size), Color.Black);       // right
        }
    }
}
