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
    // Up/Down (or D-pad) to pick, Left/Right to change difficulty, Enter / A / Start to choose.
    internal class TitleScreenState : IGameState
    {
        private static readonly GameDifficulty[] Difficulties = { GameDifficulty.Easy, GameDifficulty.Hard, GameDifficulty.Hell };
        private static readonly Dictionary<GameDifficulty, string> About = new()
        {
            { GameDifficulty.Easy, "Enemies wander. Good for a first run." },
            { GameDifficulty.Hard, "Enemies chase you down." },
            { GameDifficulty.Hell, "Darkness, and every enemy is Aquamentus." },
        };

        private readonly Game1 game;
        private readonly string[] options;
        private readonly string saveSummary;
        private readonly MenuList menu = new();

        public TitleScreenState(Game1 game)
        {
            this.game = game;
            var save = SaveGame.Peek();
            var list = new List<string>();
            if (save != null)
            {
                list.Add("CONTINUE");
                var time = TimeSpan.FromSeconds(save.PlayTime);
                saveSummary = $"Room {save.Room} - {save.Health / 2f:0.#} hearts - {save.GreenRupees} rupees - {(int)time.TotalMinutes}:{time.Seconds:00}";
            }
            list.AddRange(new[] { "NEW GAME", "DIFFICULTY", "QUIT" });
            options = list.ToArray();
        }

        public void LoadContent(ContentManager content) { }

        public void Update(GameTime gameTime)
        {
            menu.Navigate(options.Length);
            string current = menu.Current(options);

            if (current == "DIFFICULTY" && (Input.MenuLeft || Input.MenuRight))
            {
                int i = Array.IndexOf(Difficulties, DifficultyManager.Instance.CurrentDifficulty);
                i = (i + (Input.MenuRight ? 1 : Difficulties.Length - 1)) % Difficulties.Length;
                DifficultyManager.Instance.SetDifficulty(Difficulties[i]);
            }

            if (!(Input.Confirm || Input.Pressed(Buttons.Start))) return;
            switch (current)
            {
                case "CONTINUE":
                    if (SaveGame.Load()) GameStateManager.SetState(new GamePlayState(game));
                    break;
                case "NEW GAME":
                    GameState.Player.Reset();
                    GameStateManager.SetState(new GamePlayState(game));
                    break;
                case "QUIT":
                    game.Exit();
                    break;
            }
        }

        public void Draw(SpriteBatch sb)
        {
            Ui.Rect(sb, new Rectangle(0, 0, Game1.VirtualWidth, Game1.VirtualHeight), Ui.Bg);
            // soft glow behind the logo
            for (int i = 6; i > 0; i--)
                Ui.Rect(sb, new Rectangle(640 - i * 90, 330 - i * 55, i * 180, i * 110), new Color(0x1E, 0x25, 0x40) * 0.18f);

            int bob = (int)(6 * Ui.Wave(2.4)); // floats gently
            Ui.Triforce(sb, new Vector2(640, 96 + bob), 7);

            Ui.TextCentered(sb, "THE LEGEND OF", 640, 368, 3, Ui.Muted);
            Ui.TextCentered(sb, "ZELDA", 640, 410, 11, Ui.Gold, Ui.GoldDark);
            string credit = "a FiveGuys fan project";
            Ui.BodyText(sb, credit, new Vector2(640 - Ui.BodyWidth(credit) / 2, 518), Ui.Dim);

            var d = DifficultyManager.Instance.CurrentDifficulty;
            var panel = new Rectangle(340, 580, 600, MenuList.Height(options.Length));
            menu.Draw(sb, panel, options,
                sub: i => options[i] == "CONTINUE" ? saveSummary : null,
                labelColor: i => options[i] == "QUIT" ? Ui.Muted : Ui.Cream,
                custom: (s, i, row) =>
                {
                    if (options[i] == "DIFFICULTY")
                    {
                        string v = $"< {d.ToString().ToUpper()} >";
                        Ui.Text(s, v, new Vector2(row.Right - Ui.TextWidth(v, 2), row.Y + 24), 2, Ui.DifficultyColor(d));
                    }
                });

            if (menu.Current(options) == "DIFFICULTY")
            {
                string about = About[d];
                Ui.BodyText(sb, about, new Vector2(640 - Ui.BodyWidth(about) / 2, panel.Bottom + 18), Ui.DifficultyColor(d));
            }

            Ui.HintCentered(sb, "[^] [v] choose     [<] [>] change     [ENTER] / [A] start", 1060);
            Ui.TextCentered(sb, "(C) TEAM FIVEGUYS", 640, 1116, 1, Ui.Dim);
        }
    }
}
