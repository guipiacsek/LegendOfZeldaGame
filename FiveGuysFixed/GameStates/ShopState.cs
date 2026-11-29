using System.Collections.Generic;
using FiveGuysFixed.Common;
using FiveGuysFixed.Controls;
using FiveGuysFixed.LinkPlayer;
using FiveGuysFixed.Weapons___Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FiveGuysFixed.GameStates
{
    // The shop in the starting room. Keyboard: Up/Down, Enter to buy, X or Esc to leave.
    // Gamepad: D-pad, A to buy, B or LB to leave.
    public class ShopState : IGameState
    {
        private static readonly Rectangle BowIcon = new Rectangle(633, 137, 8, 16); // HUDClean.png

        private readonly Game1 game;
        private readonly List<ShopItem> shopItems;
        private int selectedIndex;
        private string statusMessage = "";
        private double messageTimer = 0;

        public ShopState(Game1 game)
        {
            this.game = game;
            var loader = GameState.contentLoader;
            shopItems = new List<ShopItem>
            {
                new ShopItem("Bomb", 2, "Green", loader.bombTexture),
                new ShopItem("Food", 1, "Green", loader.foodTexture),
                new ShopItem("Wood Sword", 6, "Red", loader.weaponTexture),
                new ShopItem("White Sword", 9, "Red", loader.weaponTexture),
                new ShopItem("Bow", 5, "Red", loader.HudTexture),
            };
        }

        public void LoadContent(ContentManager content) { }

        public void Update(GameTime gameTime)
        {
            if (Input.MenuUp) selectedIndex = (selectedIndex - 1 + shopItems.Count) % shopItems.Count;
            if (Input.MenuDown) selectedIndex = (selectedIndex + 1) % shopItems.Count;

            if (messageTimer > 0)
            {
                messageTimer -= gameTime.ElapsedGameTime.TotalSeconds;
            }

            if (Input.Confirm)
            {
                BuyItem(shopItems[selectedIndex]);
            }

            if (Input.Pressed(Keys.X) || Input.Back || Input.Pressed(Buttons.LeftShoulder))
            {
                GameStateManager.SetState(new GamePlayState(game));
            }
        }

        private void BuyItem(ShopItem item)
        {
            if (item.Name == "Bow" && GameState.PlayerState.hasBow) statusMessage = "You already have the bow!";
            else statusMessage = TryBuy(GameState.PlayerState, item) ? "Item bought!" : "Insufficient Funds!";
            messageTimer = 2.0;
        }

        // charges only the wallet the item is priced in; returns false (and charges nothing) if it is short
        public static bool TryBuy(PlayerState ps, ShopItem item)
        {
            bool red = item.Currency == "Red";
            if ((red ? ps.redRupees : ps.greenRupees) < item.Price) return false;

            if (red) ps.redRupees -= item.Price;
            else ps.greenRupees -= item.Price;

            switch (item.Name)
            {
                case "Bomb": ps.bombCount++; break;
                case "Food": ps.foodCount++; break;
                case "Wood Sword": ps.heldWeapon = WeaponType.WOODSWORD; break;
                case "White Sword": ps.heldWeapon = WeaponType.WHITESWORD; break;
                case "Bow": ps.hasBow = true; break;
            }
            return true;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            var loader = GameState.contentLoader;
            var font = loader.DefaultFont;
            spriteBatch.Draw(loader.Pixel, new Rectangle(0, 0, GameState.WindowWidth, GameState.WindowHeight + 280), Color.Black);
            spriteBatch.DrawString(font, "SHOP  ([Enter] or A to buy, [X] / Esc or B to leave)", new Vector2(100, 50), Color.White);

            for (int i = 0; i < shopItems.Count; i++)
            {
                var item = shopItems[i];
                var pos = new Vector2(100, 100 + i * 60);
                spriteBatch.DrawString(font, $"{item.Name} - {item.Price} {item.Currency} Rupees", pos, i == selectedIndex ? Color.Yellow : Color.White);

                Rectangle? source = item.Name switch
                {
                    "Bomb" => new Rectangle(129, 185, 8, 16),
                    "Food" => new Rectangle(299, 185, 8, 16),
                    "Wood Sword" => new Rectangle(1, 154, 8, 16),
                    "White Sword" => new Rectangle(36, 154, 8, 16),
                    _ => null,
                };
                if (source.HasValue)
                    spriteBatch.Draw(loader.bombTexture, new Rectangle(43, 82 + i * 60, 30, 60), source.Value, Color.White);
                else
                    spriteBatch.Draw(loader.HudTexture, new Rectangle(43, 82 + i * 60, 30, 60), BowIcon, Color.White);
            }

            spriteBatch.DrawString(font, "Bow: press L (or Y) to shoot. Each arrow costs 1 green rupee.", new Vector2(100, 100 + shopItems.Count * 60 + 20), Color.LightGray);

            if (messageTimer > 0 && !string.IsNullOrEmpty(statusMessage))
            {
                Vector2 msgSize = font.MeasureString(statusMessage);
                spriteBatch.DrawString(font, statusMessage, new Vector2((GameState.WindowWidth - msgSize.X) / 2, GameState.WindowHeight - 100), Color.Yellow);
            }
        }
    }
}
