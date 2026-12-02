using System.Collections.Generic;
using System.Linq;
using FiveGuysFixed.Common;
using FiveGuysFixed.Controls;
using FiveGuysFixed.GUI;
using FiveGuysFixed.HUD;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FiveGuysFixed.GameStates
{
    // Pick which item goes in the B slot, and see the map. Keyboard: arrows/WASD, N or Enter to equip, C or Esc to close.
    // Gamepad: D-pad, A to equip, B / Back / RB to close.
    public class Inventory : IGameState
    {
        private readonly Game1 game;
        private readonly List<(string name, int count)> items = new(); // built when the inventory opens, not every frame
        private int selected;

        public Inventory(Game1 game)
        {
            this.game = game;
            var ps = GameState.PlayerState;
            if (ps.bombCount > 0) items.Add(("Bomb", ps.bombCount));
            if (ps.foodCount > 0) items.Add(("Food", ps.foodCount));
            int equipped = items.FindIndex(it => it.name == GameState.EquippedB?.Name);
            if (equipped >= 0) selected = equipped;
        }

        public void LoadContent(ContentManager content) { }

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

            if (Input.MenuLeft || Input.MenuUp) selected--;
            if (Input.MenuRight || Input.MenuDown) selected++;
            selected = ((selected % items.Count) + items.Count) % items.Count; // wrap around
        }

        private static void Equip(string name)
        {
            var ps = GameState.PlayerState;
            GameState.EquippedB = name == "Bomb"
                ? new EquippedItemSlot("Bomb", () => ps.bombCount, c => ps.bombCount = c)
                : new EquippedItemSlot("Food", () => ps.foodCount, c => ps.foodCount = c);
        }

        public void Draw(SpriteBatch sb)
        {
            var ps = GameState.PlayerState;
            Ui.Rect(sb, new Rectangle(0, 0, Game1.VirtualWidth, Game1.VirtualHeight), Ui.Bg);
            Ui.Text(sb, "INVENTORY", new Vector2(80, 72), 4, Ui.Gold, Ui.GoldDark);

            // B items
            var bPanel = new Rectangle(80, 150, 540, 280);
            Ui.Panel(sb, bPanel);
            Ui.Text(sb, "B ITEMS - PICK ONE", new Vector2(bPanel.X + 28, bPanel.Y + 28), 2, Ui.Dim);
            for (int i = 0; i < 3; i++)
            {
                var slot = new Rectangle(bPanel.X + 28 + i * 140, bPanel.Y + 64, 120, 120);
                Ui.Rect(sb, slot, Ui.Slot);
                bool on = i == selected && i < items.Count;
                if (on)
                {
                    int ring = (int)(6 * Ui.Wave(1.2));
                    Ui.Outline(sb, new Rectangle(slot.X - ring, slot.Y - ring, slot.Width + ring * 2, slot.Height + ring * 2), 2, Ui.Gold * 0.4f);
                }
                Ui.Outline(sb, slot, 3, on ? Ui.Gold : Ui.SlotEdge);
                if (i >= items.Count) continue;
                var (name, count) = items[i];
                Ui.DrawIcon(sb, name == "Bomb" ? Ui.Icon.Bomb : Ui.Icon.Food, slot.Center.ToVector2() - new Vector2(0, 14), 4);
                Ui.TextCentered(sb, "x" + count, slot.Center.X, slot.Bottom - 30, 2, Ui.Cream);
            }
            string about = items.Count == 0 ? "Nothing yet - the shop sells bombs and food."
                : items[selected].name == GameState.EquippedB?.Name ? $"{items[selected].name} is in the B slot."
                : $"ENTER puts the {items[selected].name.ToLower()} in B.";
            Ui.BodyText(sb, about, new Vector2(bPanel.X + 28, bPanel.Y + 210), Ui.Muted);

            // gear
            var gear = new Rectangle(80, 450, 540, 220);
            Ui.Panel(sb, gear);
            Ui.Text(sb, "GEAR", new Vector2(gear.X + 28, gear.Y + 28), 2, Ui.Dim);
            var owned = new List<Ui.Icon>();
            if (ps.heldWeapon == WeaponType.WHITESWORD) owned.Add(Ui.Icon.WhiteSword);
            else if (ps.heldWeapon == WeaponType.WOODSWORD) owned.Add(Ui.Icon.WoodSword);
            owned.Add(Ui.Icon.Boomerang);
            if (ps.hasBow) owned.Add(Ui.Icon.Bow);
            for (int i = 0; i < 3; i++)
            {
                var slot = new Rectangle(gear.X + 28 + i * 140, gear.Y + 64, 120, 120);
                Ui.Rect(sb, slot, Ui.Slot);
                Ui.Outline(sb, slot, 3, Ui.SlotEdge);
                if (i < owned.Count) Ui.DrawIcon(sb, owned[i], slot.Center.ToVector2(), owned[i] == Ui.Icon.Boomerang ? 6 : 4);
            }

            // hearts + wallet
            var life = new Rectangle(80, 690, 540, 110);
            Ui.Panel(sb, life);
            for (int i = 0; i < 3; i++)
            {
                int hp = ps.health - 2 * i;
                Ui.DrawIcon(sb, hp >= 2 ? Ui.Icon.HeartFull : hp == 1 ? Ui.Icon.HeartHalf : Ui.Icon.HeartEmpty, new Vector2(life.X + 56 + i * 52, life.Center.Y), 5);
            }
            var wallet = new[] { (Ui.Icon.GreenRupee, ps.greenRupees), (Ui.Icon.RedRupee, ps.redRupees), (Ui.Icon.Key, ps.keyCount) };
            for (int i = 0; i < wallet.Length; i++)
            {
                int x = life.X + 230 + i * 100;
                Ui.DrawIcon(sb, wallet[i].Item1, new Vector2(x, life.Center.Y), wallet[i].Item1 == Ui.Icon.Key ? 2 : 2);
                Ui.Text(sb, "x" + wallet[i].Item2, new Vector2(x + 18, life.Center.Y - 8), 2, Ui.Cream);
            }

            // map
            var mapPanel = new Rectangle(652, 150, 548, 650);
            Ui.Panel(sb, mapPanel);
            Ui.Text(sb, "MAP - LEVEL 1", new Vector2(mapPanel.X + 28, mapPanel.Y + 28), 2, Ui.Dim);
            string rooms = $"{GameState.VisitedRooms.Count} / {MiniMap.RoomCount} rooms";
            Ui.BodyText(sb, rooms, new Vector2(mapPanel.Right - 28 - Ui.BodyWidth(rooms), mapPanel.Y + 20), Ui.Muted);
            MiniMap.Draw(sb, new Rectangle(mapPanel.X + 28, mapPanel.Y + 80, 492, 480));
            int ly = mapPanel.Bottom - 56;
            Ui.Rect(sb, new Rectangle(mapPanel.X + 28, ly + 6, 20, 14), Ui.Gold);
            Ui.BodyText(sb, "you", new Vector2(mapPanel.X + 56, ly), Ui.Muted);
            Ui.Rect(sb, new Rectangle(mapPanel.X + 128, ly + 6, 20, 14), Ui.Visited);
            Ui.BodyText(sb, "visited", new Vector2(mapPanel.X + 156, ly), Ui.Muted);
            Ui.Outline(sb, new Rectangle(mapPanel.X + 268, ly + 6, 20, 14), 2, Ui.SlotEdge);
            Ui.BodyText(sb, "not yet", new Vector2(mapPanel.X + 296, ly), Ui.Muted);

            Ui.HintCentered(sb, "[<] [>] choose     [ENTER] / [A] equip to B     [C] / [ESC] close", 1080);
        }
    }
}
