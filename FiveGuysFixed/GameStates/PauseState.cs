using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Content;

namespace FiveGuysFixed.GameStates
{
    public class PauseState : IGameState
    {
        private Game1 game;
        private KeyboardState previousState;
        private KeyboardState currentState;
        private GamePadState previousPad;

        public PauseState(Game1 game)
        {
            this.game = game;
            previousState = Keyboard.GetState();
            previousPad = GamePad.GetState(PlayerIndex.One);
        }

        public void LoadContent(ContentManager content)
        {
            // Load any content needed for the Pause state here
        }

        public void Update(GameTime gameTime)
        {
            currentState = Keyboard.GetState();
            GamePadState pad = GamePad.GetState(PlayerIndex.One);

            bool enter = currentState.IsKeyDown(Keys.Enter) && !previousState.IsKeyDown(Keys.Enter);
            bool start = pad.IsButtonDown(Buttons.Start) && !previousPad.IsButtonDown(Buttons.Start);
            if (enter || start)
            {
                GameStateManager.SetState(new GamePlayState(game));
            }
            previousState = currentState;
            previousPad = pad;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            game.GameDrawLogic(spriteBatch);

            spriteBatch.DrawString(
                GameState.contentLoader.DefaultFont,
                "       Game Paused\nPress Enter to Resume",
                new Vector2(450, 150),
                Color.Red
            );
        }
    }
}

