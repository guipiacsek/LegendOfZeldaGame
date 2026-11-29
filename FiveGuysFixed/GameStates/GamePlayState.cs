using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using FiveGuysFixed.Config;
namespace FiveGuysFixed.GameStates
{
    public class GamePlayState : IGameState
    {
        private Game1 game;

        public void LoadContent(ContentManager content)
        {
            // Load any content needed for the Game Play state here
        }
        public GamePlayState(Game1 game)
        {
            this.game = game;

            // coming back from a menu: Link stands still until a direction is pressed again
            Common.MovementCommandManager.Clear();
            GameState.PlayerState.isMoving = false;

            // covers starting a Hell game in room 1; safe to repeat because existing bosses are kept
            if (DifficultyManager.Instance.CurrentDifficulty == GameDifficulty.Hell)
            {
                RoomHandling.RoomManager.ApplyHellMode(GameState.roomManager.getCurrentRoom());
            }
        }

        public void Update(GameTime gameTime)
        {
            game.GameUpdateLogic(gameTime);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            game.GameDrawLogic(spriteBatch);
        }
    }

}
