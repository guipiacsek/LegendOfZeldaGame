using System;
using System.Collections.Generic;
using FiveGuysFixed.GameStates;
using FiveGuysFixed.HUD;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FiveGuysFixed.GUI
{
    // The dungeon map as a grid of rooms: visited rooms filled, the current one glowing gold, the rest outlined.
    public static class MiniMap
    {
        private const int TriforceRoom = 5; // gold dot once visited

        // room id -> (column, row) on a 6x6 grid
        private static readonly Dictionary<int, Point> Cells = new()
        {
            { 1, new(1, 0) }, { 2, new(2, 0) }, { 3, new(2, 1) }, { 4, new(4, 1) }, { 5, new(5, 1) },
            { 6, new(0, 2) }, { 7, new(1, 2) }, { 8, new(2, 2) }, { 9, new(3, 2) }, { 10, new(4, 2) },
            { 11, new(1, 3) }, { 12, new(2, 3) }, { 13, new(3, 3) }, { 14, new(2, 4) },
            { 15, new(1, 5) }, { 16, new(2, 5) }, { 17, new(3, 5) },
        };

        public static int RoomCount => Cells.Count;

        public static void Draw(SpriteBatch sb, Rectangle area)
        {
            int gap = Math.Max(4, area.Width / 60);
            int w = (area.Width - gap * 5) / 6, h = (area.Height - gap * 5) / 6;
            Color here = Color.Lerp(Ui.Gold, Ui.GoldLight, Ui.Wave(1.2));

            foreach (var (id, cell) in Cells)
            {
                var r = new Rectangle(area.X + cell.X * (w + gap), area.Y + cell.Y * (h + gap), w, h);
                if (id == GameState.currentRoomID) Ui.Rect(sb, r, here);
                else if (GameState.VisitedRooms.Contains(id)) Ui.Rect(sb, r, Ui.Visited);
                else Ui.Outline(sb, r, 2, Ui.SlotEdge);

                if (id == TriforceRoom && GameState.VisitedRooms.Contains(id))
                {
                    int d = Math.Max(6, w / 5);
                    Ui.Rect(sb, new Rectangle(r.Center.X - d / 2, r.Center.Y - d / 2, d, d), id == GameState.currentRoomID ? Ui.Ink : Ui.Gold);
                }
            }
        }
    }
}
