using System;
using System.Linq;
using FiveGuysFixed.Common;
using FiveGuysFixed.Config;
using FiveGuysFixed.Enemies;
using FiveGuysFixed.GameStates;
using FiveGuysFixed.GUI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FiveGuysFixed.HUD
{
    // The bar under the room (map, wallet, item slots, hearts) plus what floats over the room:
    // boss health, the room-name banner, pickup toasts and the shop hint.
    public class HUD
    {
        private const int Top = 880; // the room is 880 tall; the HUD fills the 280 below it

        // rolling counters: green, red, keys
        private readonly int[] shown = new int[3];
        private double lastRoll;

        private int lastHealth = 6;
        private double hitAt = -10;

        private float bossLag = 1f;
        private double lastBossDraw;

        private string toast, banner;
        private double toastUntil, bannerAt = -10;

        public void ShowToast(string text) { toast = text; toastUntil = Ui.Time + 1.4; }
        public void ShowBanner(string text) { banner = text; bannerAt = Ui.Time; }

        // snap counters and hearts to the current run (new game, continue) so nothing rolls from old values
        public void Snap()
        {
            var ps = GameState.PlayerState;
            shown[0] = ps.greenRupees; shown[1] = ps.redRupees; shown[2] = ps.keyCount;
            lastHealth = ps.health;
            hitAt = -10;
            bossLag = 1f;
            toast = null;
        }

        public void Draw(SpriteBatch sb)
        {
            Ui.Rect(sb, new Rectangle(0, Top, 1280, 280), Ui.Bg);
            Ui.Rect(sb, new Rectangle(0, Top, 1280, 4), Ui.Gold);
            int y = Top + 24, h = 232;

            // map
            var map = new Rectangle(24, y, 300, h);
            Ui.Panel(sb, map);
            Ui.Text(sb, "LEVEL-1", new Vector2(map.X + 22, map.Y + 22), 2, Ui.Muted);
            MiniMap.Draw(sb, new Rectangle(map.X + 22, map.Y + 52, 256, 158));

            DrawWallet(sb, new Rectangle(340, y, 210, h));
            DrawSlots(sb, new Rectangle(566, y, 414, h));
            DrawLife(sb, new Rectangle(996, y, 260, h));
        }

        private void DrawWallet(SpriteBatch sb, Rectangle r)
        {
            var ps = GameState.PlayerState;
            int[] actual = { ps.greenRupees, ps.redRupees, ps.keyCount };
            // each counter moves one step every 40 ms toward the real value
            while (Ui.Time - lastRoll >= 0.04)
            {
                lastRoll += 0.04;
                for (int i = 0; i < 3; i++) shown[i] += Math.Sign(actual[i] - shown[i]);
                if (Ui.Time - lastRoll > 1) lastRoll = Ui.Time; // was paused for a while: don't replay the backlog
            }

            Ui.Panel(sb, r);
            var icons = new[] { Ui.Icon.GreenRupee, Ui.Icon.RedRupee, Ui.Icon.Key };
            for (int i = 0; i < 3; i++)
            {
                int rowY = r.Y + 44 + i * 72;
                Ui.DrawIcon(sb, icons[i], new Vector2(r.X + 44, rowY), i == 2 ? 2 : 3);
                Ui.Text(sb, "x" + shown[i].ToString("00"), new Vector2(r.X + 80, rowY - 12), 3, shown[i] != actual[i] ? Ui.GoldLight : Ui.Cream);
            }
        }

        private static void DrawSlots(SpriteBatch sb, Rectangle r)
        {
            var ps = GameState.PlayerState;
            Ui.Panel(sb, r);
            int x = r.X + 22;
            var slotY = r.Y + 22;

            // B: the equipped item and how many are left
            var b = GameState.EquippedB;
            Slot(sb, ref x, slotY, 88, "B", true, c =>
            {
                if (b == null) return;
                Ui.DrawIcon(sb, b.Name == "Bomb" ? Ui.Icon.Bomb : Ui.Icon.Food, c - new Vector2(0, 14), 4);
                Ui.TextCentered(sb, "x" + b.GetCount(), c.X, c.Y + 36, 2, Ui.Cream);
            });

            // A: the sword, if bought
            bool sword = ps.heldWeapon is WeaponType.WOODSWORD or WeaponType.WHITESWORD;
            Slot(sb, ref x, slotY, 88, "SPACE", true, c =>
            {
                if (sword) Ui.DrawIcon(sb, ps.heldWeapon == WeaponType.WHITESWORD ? Ui.Icon.WhiteSword : Ui.Icon.WoodSword, c, 4);
            });

            Slot(sb, ref x, slotY, 76, "K", false, c => Ui.DrawIcon(sb, Ui.Icon.Boomerang, c, 5));
            Slot(sb, ref x, slotY, 76, "L", false, c =>
            {
                if (!ps.hasBow) return;
                Ui.DrawIcon(sb, Ui.Icon.Bow, c - new Vector2(0, 14), 4);
                Ui.DrawIcon(sb, Ui.Icon.GreenRupee, c + new Vector2(-10, 44), 1);
                Ui.Text(sb, "1", new Vector2(c.X + 2, c.Y + 38), 2, Ui.Muted);
            });
        }

        private static void Slot(SpriteBatch sb, ref int x, int y, int w, string key, bool main, Action<Vector2> content)
        {
            var box = new Rectangle(x, y, w, 140);
            Ui.Rect(sb, box, Ui.Slot);
            Ui.Outline(sb, box, 3, main ? Ui.Gold : Ui.SlotEdge);
            content(box.Center.ToVector2());
            int capW = Math.Max(28, Ui.TextWidth(key, 2) + 14);
            Ui.KeyCap(sb, key, new Vector2(box.Center.X - capW / 2, box.Bottom + 18));
            x += w + 18;
        }

        private void DrawLife(SpriteBatch sb, Rectangle r)
        {
            Ui.Panel(sb, r);
            Ui.TextCentered(sb, "-LIFE-", r.Center.X, r.Y + 30, 2, Ui.Red);

            int health = GameState.PlayerState.health;
            if (health < lastHealth) hitAt = Ui.Time;
            lastHealth = health;

            double sinceHit = Ui.Time - hitAt;
            int shake = sinceHit < 0.4 ? (int)(4 * Math.Sin(sinceHit * 70) * (1 - sinceHit / 0.4)) : 0;
            Color tint = sinceHit < 0.15 ? Color.Lerp(Color.White, Ui.Cream, 0.5f) * 0.6f : Color.White;
            int lastFilled = (health - 1) / 2; // the heart that pulses when you're low

            for (int i = 0; i < 3; i++)
            {
                int hp = health - 2 * i;
                var icon = hp >= 2 ? Ui.Icon.HeartFull : hp == 1 ? Ui.Icon.HeartHalf : Ui.Icon.HeartEmpty;
                int scale = health <= 2 && i == lastFilled && Ui.Wave(0.8) > 0.5f ? 7 : 6;
                Ui.DrawIcon(sb, icon, new Vector2(r.Center.X + (i - 1) * 62 + shake, r.Y + 106), scale, tint);
            }

            var d = DifficultyManager.Instance.CurrentDifficulty;
            string label = d.ToString().ToUpper();
            int w = Ui.TextWidth(label, 2) + 24;
            var chip = new Rectangle(r.Center.X - w / 2, r.Y + 168, w, 34);
            Ui.Outline(sb, chip, 2, Ui.DifficultyColor(d));
            Ui.Text(sb, label, new Vector2(chip.X + 12, chip.Y + 9), 2, Ui.DifficultyColor(d));
        }

        // things drawn over the room: boss bar, room banner, shop hint, pickup toast
        public void DrawOverlay(SpriteBatch sb)
        {
            if (GameState.IsTransitioning) return;
            bool boss = DrawBossBar(sb);

            // banner slides down for 0.25 s, stays, then slides back up
            double t = Ui.Time - bannerAt;
            if (banner != null && t < 2.0)
            {
                float slide = (float)Math.Min(Math.Min(t, 2.0 - t) / 0.25, 1);
                int w = Ui.TextWidth(banner, 3) + 64;
                int y = (int)MathHelper.Lerp(-70, boss ? 130 : 24, MathHelper.SmoothStep(0, 1, slide));
                Ui.Panel(sb, new Rectangle(640 - w / 2, y, w, 64));
                Ui.TextCentered(sb, banner, 640, y + 20, 3, Ui.Cream);
            }

            bool shop = GameState.currentRoomID == GameState.ShopRoomId;
            if (shop)
            {
                const string hint = "[X] / [LB] open the shop";
                int w = Ui.Hint(sb, hint, Vector2.Zero, Ui.Cream, draw: false) + 48;
                var p = new Rectangle(640 - w / 2, Top - 96, w, 60);
                Ui.Panel(sb, p);
                Ui.Hint(sb, hint, new Vector2(p.X + 24, p.Y + 16), Ui.Cream);
            }

            if (toast != null && Ui.Time < toastUntil)
            {
                float a = (float)Math.Min((toastUntil - Ui.Time) / 0.25, 1);
                int w = Ui.TextWidth(toast, 2) + 56;
                var p = new Rectangle(640 - w / 2, Top - (shop ? 170 : 96), w, 60);
                Ui.Panel(sb, p);
                Ui.TextCentered(sb, toast, 640, p.Y + 22, 2, Ui.Cream * a);
            }
        }

        // health bar across the top of the room while any Aquamentus is alive; returns whether it was drawn
        private bool DrawBossBar(SpriteBatch sb)
        {
            var bosses = GameState.roomManager.getCurrentRoom().Enemies.OfType<Aquamentus>().ToList();
            if (bosses.Count == 0) { bossLag = 1f; return false; }

            int hp = bosses.Sum(b => b.health), max = bosses.Count * Aquamentus.MaxHealth;
            float fill = hp / (float)max;
            // the pale part trails the red one, so a hit reads as a chunk falling off
            float dt = (float)(Ui.Time - lastBossDraw);
            lastBossDraw = Ui.Time;
            bossLag = bossLag < fill ? fill : Math.Max(fill, bossLag - dt * 0.6f);

            var p = new Rectangle(380, 24, 520, 96);
            Ui.Panel(sb, p);
            Ui.Text(sb, bosses.Count > 1 ? $"AQUAMENTUS x{bosses.Count}" : "AQUAMENTUS", new Vector2(p.X + 24, p.Y + 22), 2, Ui.Cream);
            string count = $"{hp} / {max}";
            Ui.BodyText(sb, count, new Vector2(p.Right - 24 - Ui.BodyWidth(count), p.Y + 14), Ui.Muted);

            var bar = new Rectangle(p.X + 24, p.Y + 52, p.Width - 48, 22);
            Ui.Rect(sb, new Rectangle(bar.X - 2, bar.Y - 2, bar.Width + 4, bar.Height + 4), Ui.Bg);
            Ui.Rect(sb, bar, Ui.RedDark);
            Ui.Rect(sb, new Rectangle(bar.X, bar.Y, (int)(bar.Width * bossLag), bar.Height), new Color(0xF3, 0xC9, 0xB8));
            Ui.Rect(sb, new Rectangle(bar.X, bar.Y, (int)(bar.Width * fill), bar.Height), Ui.Red);
            Ui.Rect(sb, new Rectangle(bar.X, bar.Bottom - 6, (int)(bar.Width * fill), 6), new Color(0xA9, 0x2B, 0x31));
            return true;
        }
    }
}
