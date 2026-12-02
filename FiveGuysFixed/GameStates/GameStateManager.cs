using FiveGuysFixed.HUD;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace FiveGuysFixed.GameStates
{
    public static class GameStateManager
    {
        private const double FadeSeconds = 0.25;

        private static IGameState currentState;
        private static ContentManager content;
        private static double fadeStart = -10;

        public static IGameState CurrentState => currentState;

        public static void Initialize(ContentManager contentManager)
        {
            content = contentManager;
        }

        public static void SetState(IGameState state)
        {
            // every new screen fades in from black, except going straight back to the game from a menu over it
            bool resume = state is GamePlayState && currentState is PauseState or Inventory or ShopState;
            if (!resume) fadeStart = Ui.Time;
            if (state is GamePlayState && currentState is not GamePlayState && !resume) GameState.HUD.Snap();

            currentState = state;
            currentState.LoadContent(content);
        }

        public static void Update(GameTime gameTime)
        {
            currentState?.Update(gameTime);
        }

        public static void Draw(SpriteBatch spriteBatch)
        {
            currentState?.Draw(spriteBatch);

            double t = (Ui.Time - fadeStart) / FadeSeconds;
            if (t < 1) Ui.Rect(spriteBatch, new Rectangle(0, 0, Game1.VirtualWidth, Game1.VirtualHeight), Color.Black * (float)(1 - t));
        }
    }
}
