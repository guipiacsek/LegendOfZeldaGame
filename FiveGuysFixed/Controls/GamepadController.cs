using FiveGuys.Controls;
using FiveGuysFixed.Commands;
using FiveGuysFixed.Common;
using FiveGuysFixed.GameStates;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace FiveGuysFixed.Controls
{
    // gamepad input during gameplay: D-pad/left stick move, A sword, X boomerang, B item, Start pause, Back quit
    public class GamepadController : IController
    {
        private static readonly (Buttons button, Dir dir)[] movementButtons =
        {
            (Buttons.DPadUp, Dir.UP), (Buttons.DPadDown, Dir.DOWN), (Buttons.DPadLeft, Dir.LEFT), (Buttons.DPadRight, Dir.RIGHT),
            (Buttons.LeftThumbstickUp, Dir.UP), (Buttons.LeftThumbstickDown, Dir.DOWN),
            (Buttons.LeftThumbstickLeft, Dir.LEFT), (Buttons.LeftThumbstickRight, Dir.RIGHT)
        };

        private GamePadState previousState;
        private GamePadState currentState;
        private Game1 game;

        public GamepadController(Game1 game)
        {
            this.game = game;
            this.currentState = GamePad.GetState(PlayerIndex.One);
            this.previousState = currentState;
        }

        public void Update()
        {
            currentState = GamePad.GetState(PlayerIndex.One);

            foreach (var (button, dir) in movementButtons)
            {
                bool down = currentState.IsButtonDown(button);
                if (down != previousState.IsButtonDown(button))
                    new MovementCommand(game, dir, down).Execute();
            }

            if (Pressed(Buttons.A)) GameState.Player.Attack();
            if (Pressed(Buttons.X)) GameState.Player.ThrowBoomerang();
            if (Pressed(Buttons.B)) GameState.Player.UseBItem();
            if (Pressed(Buttons.Back)) game.Exit();
            if (Pressed(Buttons.Start) && GameStateManager.CurrentState is GamePlayState)
                GameStateManager.SetState(new PauseState(game));

            previousState = currentState;
        }

        private bool Pressed(Buttons button) => currentState.IsButtonDown(button) && !previousState.IsButtonDown(button);
    }
}
