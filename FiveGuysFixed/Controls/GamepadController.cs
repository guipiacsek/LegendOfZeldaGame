using FiveGuys.Controls;
using FiveGuysFixed.Commands;
using FiveGuysFixed.Common;
using FiveGuysFixed.GameStates;
using Microsoft.Xna.Framework.Input;

namespace FiveGuysFixed.Controls
{
    // gamepad buttons during gameplay (D-pad/left stick movement is read with the keyboard's, in KeyboardController): A sword, X boomerang, Y bow, B item,
    // Start pause, Back or RB inventory, LB shop (in the shop room)
    public class GamepadController : IController
    {
        private Game1 game;

        public GamepadController(Game1 game)
        {
            this.game = game;
        }

        public void Update()
        {
            var player = GameState.Player;

            if (Input.Pressed(Buttons.A)) player.Attack();
            if (Input.Pressed(Buttons.X)) player.ThrowBoomerang();
            if (Input.Pressed(Buttons.Y)) player.ShootArrow();
            if (Input.Pressed(Buttons.B)) player.UseBItem();

            if (GameStateManager.CurrentState is GamePlayState)
            {
                if (Input.Pressed(Buttons.Start)) GameStateManager.SetState(new PauseState(game));
                else if (Input.Pressed(Buttons.RightShoulder) || Input.Pressed(Buttons.Back)) GameStateManager.SetState(new Inventory(game));
                else if (Input.Pressed(Buttons.LeftShoulder) && GameState.currentRoomID == GameState.ShopRoomId) GameStateManager.SetState(new ShopState(game));
            }
        }
    }
}
