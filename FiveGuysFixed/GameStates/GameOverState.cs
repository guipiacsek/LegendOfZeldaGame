using System;
using System.Collections.Generic;
using FiveGuysFixed.Config;
using FiveGuysFixed.Controls;
using FiveGuysFixed.HUD;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FiveGuysFixed.GameStates
{
    // Try again (back to the last room you entered, if there is a save), start over in room 1, or quit to the title.
    // R / Start still start over straight away.
    public class GameOverState : IGameState
    {
        private readonly Game1 game;
        private readonly string[] options;
        private readonly MenuList menu = new();
        private readonly int saveRoom;

        public GameOverState(Game1 game)
        {
            this.game = game;
            GameState.Stats.Deaths++;
            var save = SaveGame.Peek();
            var list = new List<string>();
            if (save != null) { list.Add("TRY AGAIN"); saveRoom = save.Room; }
            list.AddRange(new[] { "START OVER", "QUIT TO TITLE" });
            options = list.ToArray();
        }

        public void LoadContent(ContentManager content) { }

        public void Update(GameTime gameTime)
        {
            menu.Navigate(options.Length);
            if (Input.Pressed(Keys.R) || Input.Pressed(Buttons.Start)) { StartOver(); return; }
            if (!Input.Confirm) return;

            switch (menu.Current(options))
            {
                case "TRY AGAIN":
                    int deaths = GameState.Stats.Deaths; // the save was made before this death
                    if (SaveGame.Load())
                    {
                        GameState.Stats.Deaths = deaths;
                        GameStateManager.SetState(new GamePlayState(game));
                    }
                    break;
                case "START OVER":
                    StartOver();
                    break;
                case "QUIT TO TITLE":
                    GameStateManager.SetState(new TitleScreenState(game));
                    break;
            }
        }

        private void StartOver()
        {
            GameState.Player.Reset(keepStats: true);
            GameStateManager.SetState(new GamePlayState(game));
        }

        public void Draw(SpriteBatch sb)
        {
            game.GameDrawLogic(sb);
            Ui.Rect(sb, new Rectangle(0, 0, Game1.VirtualWidth, Game1.VirtualHeight), new Color(0x2A, 0x05, 0x08) * 0.88f);

            Ui.DrawIcon(sb, Ui.Icon.HeartEmpty, new Vector2(640, 220), 12, new Color(0x8A, 0x3A, 0x40));
            Ui.TextCentered(sb, "GAME OVER", 640, 300, 7, Ui.Red, new Color(0x4A, 0x12, 0x15));

            var s = GameState.Stats;
            var time = TimeSpan.FromSeconds(s.PlayTime);
            string stats = $"Time {(int)time.TotalMinutes}:{time.Seconds:00}      Enemies {s.Kills}      Deaths {s.Deaths}";
            Ui.BodyText(sb, stats, new Vector2(640 - Ui.BodyWidth(stats) / 2, 390), new Color(0xD9, 0xC9, 0xCB));

            var panel = new Rectangle(340, 460, 600, MenuList.Height(options.Length));
            menu.Draw(sb, panel, options,
                sub: i => options[i] == "TRY AGAIN" ? $"Back to the start of Room {saveRoom}" : null);

            Ui.HintCentered(sb, "[^] [v] choose     [ENTER] / [A] confirm", panel.Bottom + 32, new Color(0xD9, 0xC9, 0xCB));
        }
    }
}
