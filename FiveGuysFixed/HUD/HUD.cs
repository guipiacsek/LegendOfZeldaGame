using System.Linq;
using FiveGuysFixed.Enemies;
using FiveGuysFixed.GameStates;
using FiveGuysFixed.GUI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using FiveGuysFixed.Weapons___Items;

namespace FiveGuysFixed.HUD
{
    public class HUD
    {
        private static readonly Rectangle BowIcon = new Rectangle(633, 137, 8, 16); // in HUDClean.png

        private Hearts hearts;
        private RupeeCount rupees;
        private MiniMap miniMap;
        private HeldItems heldItems;
        private Bomb bombIcon;
        private Food foodIcon;

        public HUD()
        {
            hearts = new Hearts();
            rupees = new RupeeCount();
            heldItems = new HeldItems();
        }

        public void Update(GameTime gameTime)
        {
            hearts.Update(gameTime);
            rupees.Update(gameTime);
            miniMap?.Update(gameTime);
        }

        public void Draw(SpriteBatch spritebatch)
        {
            var loader = GameState.contentLoader;
            spritebatch.Draw(loader.Pixel, new Rectangle(0, GameState.WindowHeight, 1280, 280), Color.Black);
            spritebatch.Draw(loader.HudTexture, new Rectangle(0, GameState.WindowHeight, 1280, 280), new Rectangle(258, 11, 256, 55), Color.White);

            hearts.Draw(spritebatch);
            rupees.Draw(spritebatch);
            heldItems.Draw(spritebatch);

            Vector2 slotPos = new Vector2(560, GameState.WindowHeight + 95);

            if (GameState.EquippedB != null)
            {
                string name = GameState.EquippedB.Name;
                int count = GameState.EquippedB.GetCount();
                Vector2 textPos = new Vector2(slotPos.X + 85, slotPos.Y + 83);
                Vector2 drawPos = slotPos + new Vector2(-37, -65);

                // made once: these used to be new objects every frame
                bombIcon ??= new Bomb(loader.bombTexture, 0, 0);
                foodIcon ??= new Food(loader.foodTexture, 0, 0);
                if (name == "Bomb") bombIcon.Draw(spritebatch, drawPos);
                else if (name == "Food") foodIcon.Draw(spritebatch, drawPos);

                spritebatch.DrawString(loader.DefaultFont, $"x{count}", textPos, Color.White);
            }

            if (miniMap == null)
            {
                miniMap = new MiniMap(
                    spritebatch.GraphicsDevice,
                    new Vector2(110, GameState.WindowHeight + 33), // position in bottom-left
                    220, // width
                    220  // height
                );
                miniMap.LoadContent(loader.miniMapTexture);
            }

            Vector2 boomerangPos = slotPos + new Vector2(200, 44);
            Rectangle boomerangFrame = new Rectangle(80, 48, 6, 8);
            spritebatch.Draw(loader.weaponTexture, boomerangPos, boomerangFrame, Color.White, 0f, Vector2.Zero, 6f, SpriteEffects.None, 0f);

            if (GameState.PlayerState.hasBow)
                spritebatch.Draw(loader.HudTexture, slotPos + new Vector2(250, 30), BowIcon, Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 0f);

            miniMap.Draw(spritebatch);
        }

        // health bar across the top of the room while any Aquamentus is alive
        public void DrawBossBar(SpriteBatch spriteBatch)
        {
            if (GameState.IsTransitioning) return;
            var bosses = GameState.roomManager.getCurrentRoom().Enemies.OfType<Aquamentus>().ToList();
            if (bosses.Count == 0) return;

            float fill = bosses.Sum(b => b.health) / (float)(bosses.Count * Aquamentus.MaxHealth);
            var bar = new Rectangle(440, 40, 400, 20);
            var pixel = GameState.contentLoader.Pixel;

            spriteBatch.DrawString(GameState.contentLoader.DefaultFont, bosses.Count > 1 ? $"AQUAMENTUS x{bosses.Count}" : "AQUAMENTUS", new Vector2(bar.X, bar.Y - 32), Color.White);
            spriteBatch.Draw(pixel, new Rectangle(bar.X - 3, bar.Y - 3, bar.Width + 6, bar.Height + 6), Color.White);
            spriteBatch.Draw(pixel, bar, Color.DarkRed);
            spriteBatch.Draw(pixel, new Rectangle(bar.X, bar.Y, (int)(bar.Width * fill), bar.Height), Color.Red);
        }
    }
}
