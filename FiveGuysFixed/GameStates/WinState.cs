using System;
using FiveGuysFixed.Config;
using FiveGuysFixed.Controls;
using FiveGuysFixed.HUD;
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

        private readonly Game1 game;
        private Texture2D linkSpriteTexture;

        public WinState(Game1 game)
        {
            this.game = game;
        }

        public void LoadContent(ContentManager content)
        {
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

        public void Draw(SpriteBatch sb)
        {
            Ui.Rect(sb, new Rectangle(0, 0, Game1.VirtualWidth, Game1.VirtualHeight), Ui.Bg);
            Ui.TextCentered(sb, "YOU WIN!", 640, 110, 7, Ui.Gold, Ui.GoldDark);

            int bob = (int)(8 * Ui.Wave(2.4));
            Ui.Triforce(sb, new Vector2(640, 220 + bob), 7);
            sb.Draw(linkSpriteTexture, new Vector2(640, 620), LinkFrame, Color.White, 0f, new Vector2(6.5f, 8), playerScale, SpriteEffects.None, 0f);

            var s = GameState.Stats;
            var time = TimeSpan.FromSeconds(s.PlayTime);
            var panel = new Rectangle(240, 760, 800, 150);
            Ui.Panel(sb, panel);
            string[] labels = { "TIME", "ENEMIES", "DEATHS", "RUPEES" };
            string[] values = { $"{(int)time.TotalMinutes}:{time.Seconds:00}", s.Kills.ToString(), s.Deaths.ToString(), s.RupeesCollected.ToString() };
            for (int i = 0; i < 4; i++)
            {
                float cx = panel.X + 100 + i * 200;
                Ui.TextCentered(sb, labels[i], cx, panel.Y + 40, 2, Ui.Dim);
                Ui.TextCentered(sb, values[i], cx, panel.Y + 80, 3, Ui.Cream);
            }

            Ui.HintCentered(sb, "[R] / [ENTER] / [A] new game     [Q] / [ESC] / [B] quit", 1080);
        }
    }
}
