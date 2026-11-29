using FiveGuysFixed.Config;
using FiveGuysFixed.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FiveGuysFixed.GameStates
{
    // Enter / A: go back to the last room you entered (if there is a save). R / Start: start over in room 1.
    public class GameOverState : IGameState
    {
        private readonly Game1 game;

        public GameOverState(Game1 game)
        {
            this.game = game;
            GameState.Stats.Deaths++;
        }

        public void LoadContent(ContentManager content) { }

        public void Update(GameTime gameTime)
        {
            if (Input.Confirm && SaveGame.Exists)
            {
                int deaths = GameState.Stats.Deaths; // the save was made before this death
                if (SaveGame.Load())
                {
                    GameState.Stats.Deaths = deaths;
                    GameStateManager.SetState(new GamePlayState(game));
                    return;
                }
            }
            if (Input.Pressed(Keys.R) || Input.Pressed(Buttons.Start) || (Input.Confirm && !SaveGame.Exists))
            {
                GameState.Player.Reset(keepStats: true);
                GameStateManager.SetState(new GamePlayState(game));
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            game.GameDrawLogic(spriteBatch);

            string text = SaveGame.Exists
                ? "        Game Over!\nEnter / A: back to the last room\n  R / Start: start over"
                : "        Game Over!\n  Enter / R: start over";
            spriteBatch.DrawString(GameState.contentLoader.DefaultFont, text, new Vector2(420, 150), Color.Red);
        }
    }
}
