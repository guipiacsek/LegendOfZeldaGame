using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FiveGuysFixed.GameStates;
using FiveGuysFixed.LinkPlayer;
using Microsoft.Xna.Framework;

namespace FiveGuysFixed.Collisions
{
    public static class CollisionExtensions
    {
        // centered on Link, like his sprite
        public static Rectangle GetBoundingBox(this IPlayer player, int width, int height)
        {
            return new Rectangle(
                (int)GameState.PlayerState.position.X - width / 2,
                (int)GameState.PlayerState.position.Y - height / 2,
                width,
                height
            );
        }
    }
}
