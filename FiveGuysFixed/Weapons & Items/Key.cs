using FiveGuysFixed.GameStates;
using Microsoft.Xna.Framework.Graphics;

namespace FiveGuysFixed.Weapons___Items
{
    // opens one locked door
    internal class Key : Item
    {
        public Key(Texture2D hudTexture, int x, int y) : base(hudTexture, 579, 156, x, y, 8, 16, 3.5f) { }

        public override void Use()
        {
            GameState.PlayerState.keyCount++;
        }
    }
}
