using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FiveGuysFixed.Animation;
using FiveGuysFixed.Blocks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FiveGuysFixed.Blocks
{
    internal class BottomDoorOpen : IBlock
    {
        private Sprite blockSprite;
        private double x, y;
        private int currentTime;

        public BottomDoorOpen(Texture2D texture, int x, int y)
        {
            blockSprite = new Sprite(texture, 848, 110, 32, 32);


            this.x = x;
            this.y = y;
            currentTime = 0;
        }


        public void Draw(SpriteBatch spriteBatch)
        {
            float scale = 5;
            blockSprite.Draw(spriteBatch, new System.Numerics.Vector2((float)x, (float)y), null, scale);
        }

        public void Draw(SpriteBatch spriteBatch, Vector2 offset)
        {
            float scale = 5;
            var drawPos = new System.Numerics.Vector2((float)x, (float)y) + new System.Numerics.Vector2(offset.X, offset.Y);
            blockSprite.Draw(spriteBatch, drawPos, null, scale);
        }

        public void Update(GameTime gametime)
        {
            currentTime++;
            blockSprite.Update(gametime);
        }

        public Rectangle BoundingBox
        {
            get
            {
                return new Rectangle((int)x, (int)y, 0, 0);
            }
            set
            {
                x = value.X;
                y = value.Y;
            }
        }
    }
}