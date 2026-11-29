using FiveGuysFixed.GameStates;
using Microsoft.Xna.Framework.Graphics;

namespace FiveGuysFixed.Weapons___Items
{
    // dropped by enemies; heals one full heart
    internal class Heart : Item
    {
        public Heart(Texture2D hudTexture, int x, int y) : base(hudTexture, 645, 117, x, y, 8, 8, 4f) { }

        public override void Use()
        {
            GameState.Player.Heal(2);
        }
    }
}
