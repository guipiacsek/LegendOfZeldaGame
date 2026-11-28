using FiveGuys.Controls;
using FiveGuysFixed.Commands;
using FiveGuysFixed.Common;
using FiveGuysFixed.GameStates;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace FiveGuysFixed.Controls
{
    // keyboard input during gameplay; menus (pause, inventory, shop) read their own keys
    public class KeyboardController : IController
    {
        private static readonly (Keys key, Dir dir)[] movementKeys =
        {
            (Keys.W, Dir.UP), (Keys.A, Dir.LEFT), (Keys.S, Dir.DOWN), (Keys.D, Dir.RIGHT),
            (Keys.Up, Dir.UP), (Keys.Down, Dir.DOWN), (Keys.Left, Dir.LEFT), (Keys.Right, Dir.RIGHT)
        };

        private KeyboardState previousState;
        private KeyboardState currentState;
        private Game1 game;

        public KeyboardController(Game1 game)
        {
            this.game = game;
            this.currentState = Keyboard.GetState();
            this.previousState = Keyboard.GetState();
        }

        public void Update()
        {
            currentState = Keyboard.GetState();

            if (Released(Keys.OemComma)) GameState.Player.Attack();

            if (Pressed(Keys.Q)) game.Exit();
            if (Pressed(Keys.R)) GameState.Player.Reset();
            if (Pressed(Keys.L)) GameState.darkMode = !GameState.darkMode;
            if (GameStateManager.CurrentState is GamePlayState)
            {
                if (Pressed(Keys.Enter)) GameStateManager.SetState(new PauseState(game));
                else if (Pressed(Keys.C)) GameStateManager.SetState(new Inventory(game));
                else if (Pressed(Keys.X)) GameStateManager.SetState(new ShopState(game));
            }

            foreach (var (key, dir) in movementKeys)
            {
                bool down = currentState.IsKeyDown(key);
                if (down != previousState.IsKeyDown(key))
                    new MovementCommand(game, dir, down).Execute();
            }

            if (Released(Keys.B)) GameState.Player.UseBItem();

            if (Pressed(Keys.M))
            {
                game.isMuted = !game.isMuted;
                MediaPlayer.Volume = game.isMuted ? 0f : Game1.MusicVolume;
                if (!game.isMuted && MediaPlayer.State != MediaState.Playing)
                    MediaPlayer.Play(game.backgroundMusic);
            }

            if (Pressed(Keys.OemPeriod)) GameState.Player.ThrowBoomerang();

            previousState = currentState;
        }

        private bool Pressed(Keys key) => currentState.IsKeyDown(key) && !previousState.IsKeyDown(key);
        private bool Released(Keys key) => !currentState.IsKeyDown(key) && previousState.IsKeyDown(key);
    }
}
