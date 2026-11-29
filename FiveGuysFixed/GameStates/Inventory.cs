using System.Collections.Generic;
using FiveGuysFixed.Controls;
using FiveGuysFixed.GUI;
using FiveGuysFixed.HUD;
using FiveGuysFixed.Weapons___Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FiveGuysFixed.GameStates
{
    // Pick which item goes in the B slot. Keyboard: arrows/WASD, N or Enter to equip, C or Esc to close.
    // Gamepad: D-pad, A to equip, B / Back / RB to close.
    public class Inventory : IGameState
    {
        private const int Columns = 2, SlotWidth = 250, SlotHeight = 150, StartX = 100, StartY = 200;

        private readonly Game1 game;
        private readonly Hearts hearts = new Hearts();
        private readonly RupeeCount rupees = new RupeeCount();
        private readonly Vector2 playerPos;
        private readonly int roomId;
        private MiniMap miniMap;
        private Bomb bombIcon;
        private Food foodIcon;
        private List<(string name, int count)> items; // built when the inventory opens, not every frame
        private int selected;

        public Inventory(Game1 game)
        {
            this.game = game;
            playerPos = GameState.PlayerState.position;
            roomId = GameState.currentRoomID;

            var ps = GameState.PlayerState;
            items = new List<(string, int)>();
            if (ps.bombCount > 0) items.Add(("Bomb", ps.bombCount));
            if (ps.foodCount > 0) items.Add(("Food", ps.foodCount));
        }

        public void LoadContent(ContentManager content)
        {
            var loader = GameState.contentLoader;
            bombIcon = new Bomb(loader.bombTexture, 0, 0);
            foodIcon = new Food(loader.foodTexture, 0, 0);
            miniMap = new MiniMap(game.GraphicsDevice, new Vector2(GameState.WindowWidth - 480, (GameState.WindowHeight - 440) / 2), 440, 440);
            miniMap.LoadContent(loader.miniMapTexture);
        }

        public void Update(GameTime gameTime)
        {
            if (Input.Pressed(Keys.C) || Input.Back || Input.Pressed(Buttons.RightShoulder) || Input.Pressed(Buttons.Back))
            {
                GameStateManager.SetState(new GamePlayState(game));
                return;
            }
            if (items.Count == 0) return;

            if (Input.Pressed(Keys.N) || Input.Confirm)
            {
                Equip(items[selected].name);
                GameStateManager.SetState(new GamePlayState(game));
                return;
            }

            if (Input.MenuUp) selected -= Columns;
            if (Input.MenuDown) selected += Columns;
            if (Input.MenuLeft) selected--;
            if (Input.MenuRight) selected++;
            selected = ((selected % items.Count) + items.Count) % items.Count; // wrap around
        }

        private static void Equip(string name)
        {
            var ps = GameState.PlayerState;
            GameState.EquippedB = name == "Bomb"
                ? new EquippedItemSlot("Bomb", () => ps.bombCount, c => ps.bombCount = c)
                : new EquippedItemSlot("Food", () => ps.foodCount, c => ps.foodCount = c);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            var loader = GameState.contentLoader;
            var font = loader.DefaultFont;
            var pixel = loader.Pixel;

            spriteBatch.Draw(pixel, new Rectangle(0, 0, GameState.WindowWidth, GameState.WindowHeight), Color.Black);
            spriteBatch.DrawString(font, "Inventory", new Vector2(50, 50), Color.White);

            // HUD strip
            spriteBatch.Draw(pixel, new Rectangle(0, 880, 1280, 280), Color.Black);
            spriteBatch.Draw(loader.HudTexture, new Rectangle(0, 880, 1280, 280), new Rectangle(258, 11, 256, 55), Color.White);
            hearts.Draw(spriteBatch);
            rupees.Draw(spriteBatch);

            if (items.Count == 0)
            {
                spriteBatch.DrawString(font, "No Items", new Vector2(StartX, StartY), Color.White);
            }
            for (int i = 0; i < items.Count; i++)
            {
                var (name, count) = items[i];
                int x = StartX + (i % Columns) * SlotWidth;
                int y = StartY + (i / Columns) * SlotHeight;
                var slot = new Rectangle(x, y, SlotWidth - 10, SlotHeight - 10);
                var iconPos = new Vector2(slot.Right - 200, slot.Top - 40);

                spriteBatch.Draw(pixel, slot, Color.Gray);
                if (i == selected) DrawBorder(spriteBatch, slot, 2, Color.Red);
                spriteBatch.DrawString(font, name, new Vector2(x + 10, y + 5), Color.White);
                spriteBatch.DrawString(font, $"x {count}", new Vector2(x + 10, y + 30), Color.Yellow);
                if (name == "Bomb") bombIcon.Draw(spriteBatch, iconPos);
                else foodIcon.Draw(spriteBatch, iconPos);
            }

            spriteBatch.DrawString(font, "[Arrows/WASD] Move | [N/Enter or A] Equip to B | [C/Esc or B] Back", new Vector2(50, GameState.WindowHeight - 40), Color.White);

            miniMap.Draw(spriteBatch, playerPos, roomId);
        }

        private static void DrawBorder(SpriteBatch spriteBatch, Rectangle r, int t, Color color)
        {
            var pixel = GameState.contentLoader.Pixel;
            spriteBatch.Draw(pixel, new Rectangle(r.X, r.Y, r.Width, t), color);
            spriteBatch.Draw(pixel, new Rectangle(r.X, r.Bottom - t, r.Width, t), color);
            spriteBatch.Draw(pixel, new Rectangle(r.X, r.Y, t, r.Height), color);
            spriteBatch.Draw(pixel, new Rectangle(r.Right - t, r.Y, t, r.Height), color);
        }
    }
}
