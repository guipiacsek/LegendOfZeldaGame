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
    // Pause menu over the frozen game. Up/Down to pick, Enter/A to choose, Left/Right for volume,
    // Esc / Start / B to resume.
    public class PauseState : IGameState
    {
        private static readonly string[] Options = { "RESUME", "VOLUME", "FULL SCREEN", "SAVE & QUIT", "QUIT GAME" };
        private static readonly (string keyboard, string pad)[] Controls =
        {
            ("[WASD] move   [SPACE] sword", "[STICK] move   [A] sword"),
            ("[K] boomerang  [L] bow  [B] item", "[X] boomerang  [Y] bow  [B] item"),
            ("[C] inventory  [X] shop  [M] mute", "[RB] inventory  [LB] shop"),
        };

        private readonly Game1 game;
        private readonly MenuList menu = new();

        public PauseState(Game1 game)
        {
            this.game = game;
        }

        public void LoadContent(ContentManager content) { }

        public void Update(GameTime gameTime)
        {
            if (Input.Back || Input.Pressed(Buttons.Start))
            {
                GameStateManager.SetState(new GamePlayState(game));
                return;
            }

            menu.Navigate(Options.Length);
            string current = menu.Current(Options);

            if (current == "VOLUME" && (Input.MenuLeft || Input.MenuRight))
            {
                GameState.Volume = Math.Clamp(GameState.Volume + (Input.MenuRight ? 0.1f : -0.1f), 0f, 1f);
                game.ApplyVolume();
            }

            if (!Input.Confirm) return;
            switch (current)
            {
                case "RESUME":
                    GameStateManager.SetState(new GamePlayState(game));
                    break;
                case "FULL SCREEN":
                    game.ToggleFullScreen();
                    break;
                case "SAVE & QUIT":
                    SaveGame.Save();
                    GameStateManager.SetState(new TitleScreenState(game));
                    break;
                case "QUIT GAME":
                    game.Exit();
                    break;
            }
        }

        public void Draw(SpriteBatch sb)
        {
            game.GameDrawLogic(sb);
            Ui.Rect(sb, new Rectangle(0, 0, Game1.VirtualWidth, Game1.VirtualHeight), new Color(5, 6, 10) * 0.82f);

            Ui.TextCentered(sb, "PAUSED", 640, 110, 6, Ui.Gold, Ui.GoldDark);

            int volume = (int)Math.Round(GameState.Volume * 10);
            var panel = new Rectangle(340, 200, 600, MenuList.Height(Options.Length));
            menu.Draw(sb, panel, Options,
                value: i => Options[i] == "FULL SCREEN" ? (game.IsFullScreen ? "ON" : "OFF") : null,
                labelColor: i => Options[i] == "QUIT GAME" ? Ui.Red : Ui.Cream,
                custom: (s, i, row) =>
                {
                    if (Options[i] != "VOLUME") return;
                    for (int b = 0; b < 10; b++)
                        Ui.Rect(s, new Rectangle(row.Right - 10 * 20 + b * 20, row.Y + 20, 16, 24), b < volume ? Ui.Green : new Color(0x2A, 0x30, 0x44));
                });

            var help = new Rectangle(160, panel.Bottom + 40, 960, 72 + Controls.Length * 44);
            Ui.Panel(sb, help);
            Ui.Text(sb, "KEYBOARD", new Vector2(help.X + 32, help.Y + 28), 2, Ui.Dim);
            Ui.Text(sb, "GAMEPAD", new Vector2(help.X + 512, help.Y + 28), 2, Ui.Dim);
            for (int i = 0; i < Controls.Length; i++)
            {
                int y = help.Y + 64 + i * 44;
                Ui.Hint(sb, Controls[i].keyboard, new Vector2(help.X + 32, y), Ui.Cream);
                Ui.Hint(sb, Controls[i].pad, new Vector2(help.X + 512, y), Ui.Cream);
            }

            Ui.HintCentered(sb, "[^] [v] choose     [<] [>] volume     [ESC] / [START] resume", help.Bottom + 28);
        }
    }
}
