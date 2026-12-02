using System;
using FiveGuysFixed.GameStates;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FiveGuysFixed.HUD
{
    // Shared look for every screen: colours, pixel text, framed panels, key-caps and the menu cursor.
    public static class Ui
    {
        public static readonly Color Bg = new(0x0B, 0x0C, 0x10), Ink = new(0x14, 0x17, 0x22), Row = new(0x1F, 0x24, 0x36),
            Slot = new(0x1D, 0x21, 0x30), SlotEdge = new(0x3C, 0x44, 0x5C), Visited = new(0x5C, 0x66, 0x84),
            Gold = new(0xE8, 0xB6, 0x4C), GoldDark = new(0x5E, 0x4A, 0x1E), GoldLight = new(0xFF, 0xE3, 0x9A),
            Cream = new(0xF3, 0xEA, 0xD3), Muted = new(0xB9, 0xBF, 0xD0), Dim = new(0x8C, 0x9B, 0xBA),
            Red = new(0xE5, 0x48, 0x4D), RedDark = new(0x3A, 0x0E, 0x12), Green = new(0x3F, 0xCF, 0x73), Orange = new(0xF5, 0xA5, 0x24);

        public static double Time; // real seconds since start, ticks in menus too (Game1.Step)

        private static SpriteFont Pixel => GameState.contentLoader.PixelFont; // 8 px (6 pt), drawn at whole-number scales so it stays crisp
        private static SpriteFont Body => GameState.contentLoader.BodyFont;

        public static void Rect(SpriteBatch sb, Rectangle r, Color c) => sb.Draw(GameState.contentLoader.Pixel, r, c);

        public static void Outline(SpriteBatch sb, Rectangle r, int t, Color c)
        {
            Rect(sb, new Rectangle(r.X, r.Y, r.Width, t), c);
            Rect(sb, new Rectangle(r.X, r.Bottom - t, r.Width, t), c);
            Rect(sb, new Rectangle(r.X, r.Y, t, r.Height), c);
            Rect(sb, new Rectangle(r.Right - t, r.Y, t, r.Height), c);
        }

        // ink box, gold frame, thin dark inner line
        public static void Panel(SpriteBatch sb, Rectangle r, Color? frame = null)
        {
            Rect(sb, r, Ink);
            Outline(sb, r, 4, frame ?? Gold);
            Outline(sb, new Rectangle(r.X + 7, r.Y + 7, r.Width - 14, r.Height - 14), 2, frame == null ? GoldDark : (Color)frame * 0.35f);
        }

        public static int TextWidth(string s, int scale) => (int)Pixel.MeasureString(s).X * scale;
        public static int BodyWidth(string s) => (int)Body.MeasureString(s).X;

        // pixel-font text; scale 2 = 16 px, 3 = 24 px ...
        public static int Text(SpriteBatch sb, string s, Vector2 pos, int scale, Color c, Color? shadow = null)
        {
            if (shadow is Color sh) sb.DrawString(Pixel, s, pos + new Vector2(scale, scale), sh, 0, Vector2.Zero, scale, SpriteEffects.None, 0);
            sb.DrawString(Pixel, s, pos, c, 0, Vector2.Zero, scale, SpriteEffects.None, 0);
            return TextWidth(s, scale);
        }

        public static void TextCentered(SpriteBatch sb, string s, float centerX, float y, int scale, Color c, Color? shadow = null)
            => Text(sb, s, new Vector2((int)(centerX - TextWidth(s, scale) / 2f), y), scale, c, shadow);

        public static int BodyText(SpriteBatch sb, string s, Vector2 pos, Color c)
        {
            sb.DrawString(Body, s, pos, c);
            return BodyWidth(s);
        }

        // a cream key-cap with the label in pixel text; returns its width
        public static int KeyCap(SpriteBatch sb, string label, Vector2 pos)
        {
            int w = Math.Max(28, TextWidth(label, 2) + 14);
            var r = new Rectangle((int)pos.X, (int)pos.Y, w, 28);
            Rect(sb, new Rectangle(r.X, r.Y + 4, r.Width, r.Height), new Color(0x9A, 0x8F, 0x72));
            Rect(sb, r, Cream);
            Text(sb, label, new Vector2(r.X + (w - TextWidth(label, 2)) / 2, r.Y + 6), 2, Ink);
            return w;
        }

        // "[ENTER] / [A] buy": bracketed words become key-caps, the rest body text. Returns the width.
        public static int Hint(SpriteBatch sb, string spec, Vector2 pos, Color c, bool draw = true)
        {
            float x = pos.X;
            foreach (var part in spec.Split('['))
            {
                string text = part;
                int close = part.IndexOf(']');
                if (close >= 0)
                {
                    string cap = part[..close];
                    x += (draw ? KeyCap(sb, cap, new Vector2(x, pos.Y)) : Math.Max(28, TextWidth(cap, 2) + 14)) + 6;
                    text = part[(close + 1)..];
                }
                if (text.Length == 0) continue;
                if (draw) sb.DrawString(Body, text, new Vector2(x, pos.Y + 1), c);
                x += BodyWidth(text);
            }
            return (int)(x - pos.X);
        }

        public static void HintCentered(SpriteBatch sb, string spec, float y, Color? c = null)
        {
            int w = Hint(sb, spec, Vector2.Zero, Muted, draw: false);
            Hint(sb, spec, new Vector2((GameState.WindowWidth - w) / 2, y), c ?? Muted);
        }

        // little gold arrow that bobs sideways
        public static void Cursor(SpriteBatch sb, Vector2 pos)
        {
            int x = (int)(pos.X + 3 * Math.Sin(Time * 10)), y = (int)pos.Y;
            for (int i = 0; i < 4; i++) Rect(sb, new Rectangle(x + i * 4, y + i * 4, 4, 32 - i * 8), Gold);
        }

        // three stepped gold triangles; unit = size of one pixel step, the whole thing is 32 units wide
        public static void Triforce(SpriteBatch sb, Vector2 topCenter, int unit)
        {
            void Tri(int cx, int top)
            {
                for (int i = 0; i < 8; i++)
                {
                    int half = (i + 1) * unit;
                    Rect(sb, new Rectangle(cx - half, top + i * 2 * unit, half * 2, 2 * unit), i == 7 ? GoldDark : Gold);
                }
            }
            int x = (int)topCenter.X, y = (int)topCenter.Y;
            Tri(x, y);
            Tri(x - 8 * unit, y + 16 * unit);
            Tri(x + 8 * unit, y + 16 * unit);
        }

        // 0..1..0 every period seconds
        public static float Wave(double period) => (float)(0.5 - 0.5 * Math.Cos(Time * Math.PI * 2 / period));

        // exponential ease toward a target at a frame-rate-independent speed
        public static float Approach(float value, float target, float speed, float dt) => MathHelper.Lerp(target, value, (float)Math.Exp(-speed * dt));

        public enum Icon { GreenRupee, RedRupee, Key, Bomb, Food, WoodSword, WhiteSword, Bow, Boomerang, HeartFull, HeartHalf, HeartEmpty }

        // game sprites used as UI icons, drawn at a whole-number scale, centred on center
        public static void DrawIcon(SpriteBatch sb, Icon icon, Vector2 center, int scale, Color? tint = null)
        {
            var l = GameState.contentLoader;
            (Texture2D tex, Rectangle src) = icon switch
            {
                Icon.GreenRupee => (l.rupeeTexture, new Rectangle(35, 2, 14, 26)),
                Icon.RedRupee => (l.rupeeTexture, new Rectangle(35, 58, 14, 26)),
                Icon.Key => (l.HudTexture, new Rectangle(579, 156, 8, 16)),
                Icon.Bomb => (l.bombTexture, new Rectangle(129, 185, 8, 16)),
                Icon.Food => (l.bombTexture, new Rectangle(299, 185, 8, 16)),
                Icon.WoodSword => (l.bombTexture, new Rectangle(1, 154, 8, 16)),
                Icon.WhiteSword => (l.bombTexture, new Rectangle(36, 154, 8, 16)),
                Icon.Bow => (l.HudTexture, new Rectangle(633, 137, 8, 16)),
                Icon.Boomerang => (l.weaponTexture, new Rectangle(80, 48, 6, 8)),
                Icon.HeartFull => (l.HudTexture, new Rectangle(645, 117, 8, 8)),
                Icon.HeartHalf => (l.HudTexture, new Rectangle(636, 117, 8, 8)),
                _ => (l.HudTexture, new Rectangle(645, 117, 8, 8)), // empty heart: the full one, darkened below
            };
            if (icon == Icon.HeartEmpty) tint ??= new Color(0x4A, 0x2A, 0x34);
            float s = icon is Icon.GreenRupee or Icon.RedRupee ? scale / 2f : scale; // the rupee sheet is drawn at twice the size
            var pos = new Vector2((int)(center.X - src.Width * s / 2), (int)(center.Y - src.Height * s / 2));
            sb.Draw(tex, pos, src, tint ?? Color.White, 0, Vector2.Zero, s, SpriteEffects.None, 0);
        }

        public static Color DifficultyColor(Config.GameDifficulty d) => d switch
        {
            Config.GameDifficulty.Hard => Orange,
            Config.GameDifficulty.Hell => Red,
            _ => Green,
        };
    }

    // A vertical list of options in a framed panel, with a highlight bar that glides to the chosen row.
    public class MenuList
    {
        public int Selected;
        private float barY = -1;
        private double lastDraw;
        private const int RowHeight = 64, PadX = 28, PadY = 24;

        public string Current(string[] items) => items[Selected];

        // arrows / D-pad move; returns true when the selection changed
        public bool Navigate(int count)
        {
            int before = Selected;
            if (Controls.Input.MenuUp) Selected = (Selected + count - 1) % count;
            if (Controls.Input.MenuDown) Selected = (Selected + 1) % count;
            return before != Selected;
        }

        public static int Height(int rows) => rows * RowHeight + PadY * 2;

        // value(i): text drawn on the right of row i (e.g. "ON"), sub(i): a second line under the label
        public void Draw(SpriteBatch sb, Rectangle panel, string[] items, Func<int, string> value = null, Func<int, string> sub = null,
            Func<int, Color> labelColor = null, Action<SpriteBatch, int, Rectangle> custom = null)
        {
            Ui.Panel(sb, panel);
            int top = panel.Y + PadY;
            float target = top + Selected * RowHeight;
            barY = barY < 0 ? target : Ui.Approach(barY, target, 18f, (float)(Ui.Time - lastDraw));
            lastDraw = Ui.Time;
            Ui.Rect(sb, new Rectangle(panel.X + 16, (int)barY + 4, panel.Width - 32, RowHeight - 8), Ui.Row);
            Ui.Cursor(sb, new Vector2(panel.X + 24, barY + 16));

            for (int i = 0; i < items.Length; i++)
            {
                int y = top + i * RowHeight;
                bool on = i == Selected;
                string s = sub?.Invoke(i);
                int nudge = on ? 8 : 0;
                Color c = on ? Ui.Gold : labelColor?.Invoke(i) ?? Ui.Cream;
                Ui.Text(sb, items[i], new Vector2(panel.X + 64 + nudge, y + (s == null ? 24 : 12)), 2, c);
                if (s != null) Ui.BodyText(sb, s, new Vector2(panel.X + 64 + nudge, y + 32), Ui.Muted);

                var row = new Rectangle(panel.X + PadX, y, panel.Width - PadX * 2, RowHeight);
                string v = value?.Invoke(i);
                if (v != null) Ui.Text(sb, v, new Vector2(row.Right - Ui.TextWidth(v, 2), y + 24), 2, on ? Ui.Gold : Ui.Dim);
                custom?.Invoke(sb, i, row);
            }
        }
    }
}
