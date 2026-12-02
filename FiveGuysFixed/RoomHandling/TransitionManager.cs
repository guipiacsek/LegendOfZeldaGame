using FiveGuysFixed.GameStates;
using FiveGuysFixed.Common;
using Microsoft.Xna.Framework;
using FiveGuysFixed.Config;

namespace FiveGuysFixed.RoomHandling
{
    public class TransitionManager
    {
        private const float TRANSITION_DURATION = 0.7f; // seconds
        private const int EntryInset = 20; // Link lands this far inside the new room, clear of the 5 px exit zone
        private float timer = 0f;
        private bool active = false;
        private int destinationRoomId;
        private Dir direction;

        public void Start(int destinationRoomId, Dir dir)
        {
            this.destinationRoomId = destinationRoomId;
            this.direction = dir;
            timer = 0f;
            active = true;
            GameState.IsTransitioning = true;
            GameState.transitionX = 0f;
            GameState.transitionDir = dir;

            // copy current room contents into "previous"
            GameState.previousRoomContents.Clear();
            GameState.previousRoomContents.Blocks.AddRange(GameState.roomManager.getCurrentRoom().Blocks);
            GameState.previousRoomContents.Enemies.AddRange(GameState.roomManager.getCurrentRoom().Enemies);
            GameState.previousRoomContents.Items.AddRange(GameState.roomManager.getCurrentRoom().Items);

            GameState.roomManager.SwitchRoom(destinationRoomId);
        }

        public void Update(GameTime gameTime)
        {
            if (!active) return;

            timer += (float)gameTime.ElapsedGameTime.TotalSeconds;
            float t = MathHelper.Clamp(timer / TRANSITION_DURATION, 0f, 1f);
            GameState.transitionX = MathHelper.SmoothStep(0f, 1f, t); // eases in and out instead of a constant slide

            if (t >= 1f)
            {
                EndTransition();
            }
        }

        // how far Link has slid with the screen at this point of the transition (0..1)
        public static Vector2 PlayerOffset(Dir dir, float progress)
        {
            float w = GameState.WindowWidth - EntryInset, h = GameState.WindowHeight - EntryInset;
            return dir switch
            {
                Dir.LEFT => new Vector2(progress * w, 0),
                Dir.RIGHT => new Vector2(-progress * w, 0),
                Dir.UP => new Vector2(0, progress * h),
                _ => new Vector2(0, -progress * h),
            };
        }

        private void EndTransition()
        {
            GameState.IsTransitioning = false;
            GameState.transitionX = 0f;
            active = false;

            GameState.currentRoomID = destinationRoomId;
            GameState.PlayerState.position += PlayerOffset(direction, 1f);
            GameState.PlayerState.transitionOffset = Vector2.Zero;

            SaveGame.Save(); // checkpoint: every room you walk into
            GameState.HUD.ShowBanner(destinationRoomId == GameState.ShopRoomId ? "THE SHOP" : $"ROOM {destinationRoomId}");
        }

    }
}