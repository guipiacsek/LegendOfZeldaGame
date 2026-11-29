using System;
using FiveGuysFixed.Config;
using FiveGuysFixed.Controls;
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
        private static readonly string[] Options = { "Resume", "Volume", "Full screen", "Save & quit to title", "Quit game" };
        private const string Controls =
            "Move: WASD / arrows     Sword: Space / J / ,     Boomerang: K / .\n" +
            "Bow: L     Item: B     Inventory: C     Shop: X (start room)\n" +
            "Mute: M     Full screen: F11\n\n" +
            "Gamepad: stick / D-pad move, A sword, X boomerang, Y bow,\n" +
            "B item, RB inventory, LB shop";

        private readonly Game1 game;
        private int selected;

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

            if (Input.MenuUp) selected = (selected + Options.Length - 1) % Options.Length;
            if (Input.MenuDown) selected = (selected + 1) % Options.Length;

            if (Options[selected] == "Volume" && (Input.MenuLeft || Input.MenuRight))
            {
                GameState.Volume = Math.Clamp(GameState.Volume + (Input.MenuRight ? 0.1f : -0.1f), 0f, 1f);
                game.ApplyVolume();
            }

            if (!Input.Confirm) return;
            switch (Options[selected])
            {
                case "Resume":
                    GameStateManager.SetState(new GamePlayState(game));
                    break;
                case "Full screen":
                    game.ToggleFullScreen();
                    break;
                case "Save & quit to title":
                    SaveGame.Save();
                    GameStateManager.SetState(new TitleScreenState(game));
                    break;
                case "Quit game":
                    game.Exit();
                    break;
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            game.GameDrawLogic(spriteBatch);

            var font = GameState.contentLoader.DefaultFont;
            spriteBatch.Draw(GameState.contentLoader.Pixel, new Rectangle(0, 0, GameState.WindowWidth, GameState.WindowHeight), Color.Black * 0.7f);
            spriteBatch.DrawString(font, "PAUSED", new Vector2(560, 150), Color.Red);

            for (int i = 0; i < Options.Length; i++)
            {
                string text = Options[i] == "Volume" ? $"Volume  < {(int)Math.Round(GameState.Volume * 100)}% >" : Options[i];
                spriteBatch.DrawString(font, (i == selected ? "> " : "  ") + text, new Vector2(500, 220 + i * 45), i == selected ? Color.Yellow : Color.White);
            }

            spriteBatch.DrawString(font, Controls, new Vector2((GameState.WindowWidth - font.MeasureString(Controls).X) / 2, 500), Color.LightGray);
        }
    }
}
