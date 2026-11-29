using System;
using FiveGuysFixed.Config;
using FiveGuysFixed.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FiveGuysFixed.GameStates
{
    // Victory screen with the run's stats. R / Enter / A: new game. Q / Esc / B: quit.
    public class WinState : IGameState
    {
        private static readonly Rectangle LinkFrame = new Rectangle(214, 11, 13, 16);
        private const float playerScale = 8.0f;
        private const float triforceScale = 5.0f;

        private readonly Game1 game;
        private Texture2D triforceTexture;
        private Texture2D linkSpriteTexture;

        public WinState(Game1 game)
        {
            this.game = game;
        }

        public void LoadContent(ContentManager content)
        {
            triforceTexture = content.Load<Texture2D>("Triforce");
            linkSpriteTexture = content.Load<Texture2D>("linkSprite");

            ContentLoader.victorySound.Play();
            SaveGame.Delete(); // the run is over; "Continue" would drop you next to the Triforce again
        }

        public void Update(GameTime gameTime)
        {
            if (Input.Pressed(Keys.R) || Input.Confirm)
            {
                GameState.Player.Reset();
                GameStateManager.SetState(new GamePlayState(game));
            }
            else if (Input.Pressed(Keys.Q) || Input.Back)
            {
                game.Exit();
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            var font = GameState.contentLoader.DefaultFont;
            spriteBatch.DrawString(font, "YOU WIN!", new Vector2(600, 120), Color.Red);

            Vector2 center = new Vector2(GameState.WindowWidth / 2 + 40, GameState.WindowHeight / 2 + 150);
            spriteBatch.Draw(linkSpriteTexture, center, LinkFrame, Color.White, 0f, new Vector2(8, 8), playerScale, SpriteEffects.None, 0f);
            spriteBatch.Draw(triforceTexture, new Vector2(center.X - 240, center.Y - 300), null, Color.White, 0f, Vector2.Zero, triforceScale, SpriteEffects.None, 0f);

            var s = GameState.Stats;
            var time = TimeSpan.FromSeconds(s.PlayTime);
            string stats = $"Time  {(int)time.TotalMinutes}:{time.Seconds:00}     Enemies beaten  {s.Kills}     Deaths  {s.Deaths}     Rupees found  {s.RupeesCollected}";
            spriteBatch.DrawString(font, stats, new Vector2((GameState.WindowWidth - font.MeasureString(stats).X) / 2, GameState.WindowHeight + 60), Color.Black);
            spriteBatch.DrawString(font, "R / Enter / A: new game     Q / Esc / B: quit", new Vector2(360, GameState.WindowHeight + 120), Color.Black);
        }
    }
}
