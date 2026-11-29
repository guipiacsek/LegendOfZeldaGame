using System.Collections.Generic;
using FiveGuysFixed.Config;
using FiveGuysFixed.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FiveGuysFixed.GameStates
{
    // Up/Down (or D-pad) to pick, Enter / A / Start to choose.
    internal class TitleScreenState : IGameState
    {
        private readonly Game1 game;
        private readonly List<string> menuOptions = new List<string>();
        private Texture2D backgroundTexture;
        private int selectedIndex = 0;
        private Color selectedColor = Color.Yellow;
        private Color normalColor = Color.OrangeRed;

        public TitleScreenState(Game1 game)
        {
            this.game = game;
            if (SaveGame.Exists) menuOptions.Add("Continue");
            menuOptions.AddRange(new[] { "New Game", "Select Difficulty", "Exit" });
        }

        public void LoadContent(ContentManager content)
        {
            backgroundTexture = content.Load<Texture2D>("LOZTitle");
        }

        public void Update(GameTime gameTime)
        {
            if (Input.MenuUp) selectedIndex = (selectedIndex + menuOptions.Count - 1) % menuOptions.Count;
            if (Input.MenuDown) selectedIndex = (selectedIndex + 1) % menuOptions.Count;

            if (!(Input.Confirm || Input.Pressed(Buttons.Start))) return;
            switch (menuOptions[selectedIndex])
            {
                case "Continue":
                    if (SaveGame.Load()) GameStateManager.SetState(new GamePlayState(game));
                    break;
                case "New Game":
                    GameState.Player.Reset();
                    GameStateManager.SetState(new GamePlayState(game));
                    break;
                case "Select Difficulty":
                    GameStateManager.SetState(new DifficultySelectState(game));
                    break;
                case "Exit":
                    game.Exit();
                    break;
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            var font = GameState.contentLoader.DefaultFont;
            spriteBatch.Draw(backgroundTexture, new Rectangle(0, 0, Game1.VirtualWidth, Game1.VirtualHeight), Color.White);

            spriteBatch.DrawString(font, "Team FiveGuys", new Vector2(25, 40), Color.OrangeRed);
            for (int i = 0; i < menuOptions.Count; i++)
            {
                Color textColor = (i == selectedIndex) ? selectedColor : normalColor;
                spriteBatch.DrawString(font, menuOptions[i], new Vector2(25, 100 + i * 40), textColor);
            }

            spriteBatch.DrawString(font, "Arrows / D-pad to select, Enter / A to confirm", new Vector2(25, 290), Color.White);
            spriteBatch.DrawString(font, "Difficulty: " + DifficultyManager.Instance.CurrentDifficulty, new Vector2(25, 330), Color.White);
        }
    }
}
