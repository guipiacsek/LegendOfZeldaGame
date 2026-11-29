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
        private static readonly Dir[] directions = { Dir.UP, Dir.DOWN, Dir.LEFT, Dir.RIGHT };

        private Game1 game;

        public KeyboardController(Game1 game)
        {
            this.game = game;
        }

        public void Update()
        {
            var player = GameState.Player;

            // movement for keyboard and gamepad: follow what is held now, not press/release events
            foreach (var dir in directions)
            {
                bool held = Input.Held(dir);
                if (held != MovementCommandManager.Has(dir)) new MovementCommand(game, dir, held).Execute();
            }

            if (Input.Pressed(Keys.Space) || Input.Pressed(Keys.J) || Input.Pressed(Keys.OemComma)) player.Attack();
            if (Input.Pressed(Keys.K) || Input.Pressed(Keys.OemPeriod)) player.ThrowBoomerang();
            if (Input.Pressed(Keys.L)) player.ShootArrow();
            if (Input.Pressed(Keys.B)) player.UseBItem();

            if (Input.Pressed(Keys.Q)) game.Exit();
            if (Input.Pressed(Keys.R)) player.Reset(keepStats: true);
            if (Input.Pressed(Keys.F2)) GameState.darkMode = !GameState.darkMode;
            if (Input.Pressed(Keys.M))
            {
                game.isMuted = !game.isMuted;
                game.ApplyVolume();
                if (!game.isMuted && MediaPlayer.State != MediaState.Playing)
                    MediaPlayer.Play(game.backgroundMusic);
            }

            if (GameStateManager.CurrentState is GamePlayState)
            {
                if (Input.Pressed(Keys.Enter) || Input.Pressed(Keys.Escape)) GameStateManager.SetState(new PauseState(game));
                else if (Input.Pressed(Keys.C)) GameStateManager.SetState(new Inventory(game));
                else if (Input.Pressed(Keys.X) && GameState.currentRoomID == GameState.ShopRoomId) GameStateManager.SetState(new ShopState(game));
            }
        }
    }
}
