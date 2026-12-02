using System;
using System.Collections.Generic;
using FiveGuysFixed.Common;
using FiveGuysFixed.Controls;
using FiveGuysFixed.HUD;
using FiveGuysFixed.LinkPlayer;
using FiveGuysFixed.Weapons___Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FiveGuysFixed.GameStates
{
    // The shop in the starting room. Keyboard: arrows, Enter to buy, X or Esc to leave.
    // Gamepad: D-pad, A to buy, B or LB to leave.
    public class ShopState : IGameState
    {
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
            if (Input.MenuUp || Input.MenuLeft) selectedIndex = (selectedIndex - 1 + shopItems.Count) % shopItems.Count;
            if (Input.MenuDown || Input.MenuRight) selectedIndex = (selectedIndex + 1) % shopItems.Count;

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
            if (Owned(GameState.PlayerState, item.Name)) statusMessage = "You already have it!";
            else statusMessage = TryBuy(GameState.PlayerState, item) ? "Item bought!" : $"Not enough {item.Currency.ToLower()} rupees";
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

        public void Draw(SpriteBatch sb)
        {
            var ps = GameState.PlayerState;
            Ui.Rect(sb, new Rectangle(0, 0, Game1.VirtualWidth, Game1.VirtualHeight), Ui.Bg);

            Ui.Text(sb, "SHOP", new Vector2(80, 80), 5, Ui.Gold, Ui.GoldDark);
            Ui.BodyText(sb, "Green rupees buy supplies. Red rupees buy gear.", new Vector2(80, 140), Ui.Muted);

            var wallet = new Rectangle(880, 72, 320, 84);
            Ui.Panel(sb, wallet);
            Ui.DrawIcon(sb, Ui.Icon.GreenRupee, new Vector2(wallet.X + 40, wallet.Center.Y), 2);
            Ui.Text(sb, "x" + ps.greenRupees.ToString("00"), new Vector2(wallet.X + 60, wallet.Center.Y - 8), 2, Ui.Cream);
            Ui.DrawIcon(sb, Ui.Icon.RedRupee, new Vector2(wallet.X + 190, wallet.Center.Y), 2);
            Ui.Text(sb, "x" + ps.redRupees.ToString("00"), new Vector2(wallet.X + 210, wallet.Center.Y - 8), 2, Ui.Cream);

            const int cardW = 200, gap = 30, cardH = 300, top = 240;
            for (int i = 0; i < shopItems.Count; i++)
            {
                var item = shopItems[i];
                bool on = i == selectedIndex;
                int lift = on ? 10 + (int)(6 * Ui.Wave(1.0)) : 0;
                var card = new Rectangle(80 + i * (cardW + gap), top - lift, cardW, cardH);
                if (on) Ui.Rect(sb, new Rectangle(card.X, card.Y + 10, card.Width, card.Height), Ui.GoldDark);
                Ui.Rect(sb, card, on ? new Color(0x26, 0x2B, 0x3E) : Ui.Slot);
                Ui.Outline(sb, card, 3, on ? Ui.Gold : Ui.SlotEdge);

                Ui.DrawIcon(sb, IconFor(item.Name), new Vector2(card.Center.X, card.Y + 100), 6);
                Ui.TextCentered(sb, item.Name.ToUpper(), card.Center.X, card.Y + 200, 2, on ? Ui.Gold : Ui.Cream);

                if (Owned(ps, item.Name)) Ui.TextCentered(sb, "OWNED", card.Center.X, card.Y + 250, 2, Ui.Green);
                else
                {
                    bool red = item.Currency == "Red";
                    bool afford = (red ? ps.redRupees : ps.greenRupees) >= item.Price;
                    Ui.DrawIcon(sb, red ? Ui.Icon.RedRupee : Ui.Icon.GreenRupee, new Vector2(card.Center.X - 20, card.Y + 256), 2);
                    Ui.Text(sb, item.Price.ToString(), new Vector2(card.Center.X, card.Y + 248), 2, afford ? Ui.Cream : Ui.Dim);
                }
            }

            var selected = shopItems[selectedIndex];
            var info = new Rectangle(80, 600, 1120, 150);
            Ui.Panel(sb, info);
            Ui.Text(sb, selected.Name.ToUpper(), new Vector2(info.X + 32, info.Y + 32), 2, Ui.Gold);
            Ui.BodyText(sb, Describe(ps, selected.Name), new Vector2(info.X + 32, info.Y + 70), Ui.Cream);

            if (messageTimer > 0 && !string.IsNullOrEmpty(statusMessage))
            {
                bool good = statusMessage == "Item bought!";
                string msg = statusMessage.ToUpper().TrimEnd('!');
                int w = Ui.TextWidth(msg, 2) + 56;
                var box = new Rectangle(640 - w / 2, 800, w, 64);
                Ui.Panel(sb, box, good ? Ui.Green : Ui.Red);
                Ui.TextCentered(sb, msg, 640, box.Y + 24, 2, Ui.Cream * (float)Math.Min(messageTimer / 0.25, 1));
            }

            Ui.HintCentered(sb, "[<] [>] browse     [ENTER] / [A] buy     [X] / [ESC] / [B] leave", 1080);
        }

        private static Ui.Icon IconFor(string name) => name switch
        {
            "Bomb" => Ui.Icon.Bomb,
            "Food" => Ui.Icon.Food,
            "Wood Sword" => Ui.Icon.WoodSword,
            "White Sword" => Ui.Icon.WhiteSword,
            _ => Ui.Icon.Bow,
        };

        // swords count as owned once you hold that sword or a better one
        private static bool Owned(PlayerState ps, string name) => name switch
        {
            "Wood Sword" => ps.heldWeapon is WeaponType.WOODSWORD or WeaponType.WHITESWORD,
            "White Sword" => ps.heldWeapon == WeaponType.WHITESWORD,
            "Bow" => ps.hasBow,
            _ => false,
        };

        private static string Describe(PlayerState ps, string name) => name switch
        {
            "Bomb" => $"Equip it in the inventory, drop it with B. It blows up after a moment. You have {ps.bombCount}.",
            "Food" => $"Equip it in the inventory, eat it with B to heal half a heart. You have {ps.foodCount}.",
            "Wood Sword" => "Swing with SPACE. At full health it also fires a sword beam.",
            "White Sword" => "A sharper blade. Same controls as the wooden one.",
            _ => "Shoot with L (or Y). Each arrow costs 1 green rupee.",
        };
    }
}
