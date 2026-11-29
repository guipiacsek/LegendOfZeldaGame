using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FiveGuysFixed.Blocks;
using FiveGuysFixed.Collisions;
using FiveGuysFixed.Common;
using FiveGuysFixed.Enemies;
using FiveGuysFixed.GameStates;
using FiveGuysFixed.Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using FiveGuysFixed.DarkMode;
using FiveGuysFixed.Projectiles;


namespace FiveGuysFixed.RoomHandling
{
    public class RoomRenderer
    {
        private static PlayerBlockCollisionResolver playerBlockCollisionResolver = new PlayerBlockCollisionResolver();
        private static ProjectileCollisionResolver projectileCollisionResolver = new ProjectileCollisionResolver();
        private static PlayerEnemyCollisionResolver playerEnemyCollisionResolver = new PlayerEnemyCollisionResolver();
        private static EnemyBlockCollisionResolver enemyBlockCollisionResolver = new EnemyBlockCollisionResolver();
        private static PlayerItemCollisionResolver playerItemCollisionResolver = new PlayerItemCollisionResolver();

        private static DarkMode.DarkMode darkMode = new DarkMode.DarkMode();

        public static void Draw(SpriteBatch spriteBatch)
        {
            int screenWidth = GameState.WindowWidth;
            int screenHeight = GameState.WindowHeight;

            if (!GameState.IsTransitioning)
            {
                DrawRoomContents(spriteBatch, GameState.roomManager.getCurrentRoom(), Vector2.Zero);

                if (GameState.darkMode)
                {
                    darkMode.draw(spriteBatch);
                }

                return;
            }

            float x = GameState.transitionX;
            int dx = (int)(x * screenWidth);
            int dy = (int)(x * screenHeight);

            Vector2 prevPos = Vector2.Zero;
            Vector2 currPos = Vector2.Zero;

            switch (GameState.transitionDir)
            {
                case Dir.LEFT:
                    prevPos = new Vector2(dx, 0);
                    currPos = new Vector2(dx - screenWidth, 0);
                    break;

                case Dir.RIGHT:
                    prevPos = new Vector2(-dx, 0);
                    currPos = new Vector2(screenWidth - dx, 0);
                    break;

                case Dir.UP:
                    prevPos = new Vector2(0, dy);
                    currPos = new Vector2(0, dy - screenHeight);
                    break;

                case Dir.DOWN:
                    prevPos = new Vector2(0, -dy);
                    currPos = new Vector2(0, screenHeight - dy);
                    break;
            }

            DrawRoomContents(spriteBatch, GameState.previousRoomContents, prevPos);
            DrawRoomContents(spriteBatch, GameState.roomManager.getCurrentRoom(), currPos);

            GameState.PlayerState.transitionOffset = TransitionManager.PlayerOffset(GameState.transitionDir, GameState.transitionX);

            GameState.Player.Draw(spriteBatch);

        }



        private static void DrawRoomContents(SpriteBatch spriteBatch, RoomContents contents, Vector2 offset)
        {
            foreach (var block in contents.Blocks)
                block.Draw(spriteBatch, offset);

            foreach (var enemy in contents.Enemies)
                enemy.Draw(spriteBatch, offset);

            foreach (var item in contents.Items)
                item.Draw(spriteBatch, offset);
        }


        public static void Update(GameTime gameTime)
        {
            var room = GameState.roomManager.getCurrentRoom();
            room.UpdateShutters(GameState.Player.GetBoundingBox(70, 70));

            //Update Blocks
            foreach (var block in room.Blocks)
            {
                block.Update(gameTime);
                playerBlockCollisionResolver.Resolve(GameState.Player, block);
            }

            // collisions only; Game1.UpdateProjectiles moves projectiles once per frame.
            // Loops run backwards because a hit removes the enemy (and the projectile) from its list.
            var projectiles = room.Projectiles;
            var enemies = room.Enemies;
            for (int i = projectiles.Count - 1; i >= 0; i--)
            {
                var projectile = projectiles[i];
                projectileCollisionResolver.ResolvePlayerHit(GameState.Player, projectile);

                for (int j = enemies.Count - 1; j >= 0 && i < projectiles.Count && projectiles[i] == projectile; j--)
                {
                    projectileCollisionResolver.ResolveEnemyHit(projectile, enemies[j]);
                }
            }

            // Update Enemies
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                IEnemy enemy = enemies[i];
                if (enemy is Enemy e) e.PreviousPosition = e.Position;
                enemy.Update(gameTime);
                playerEnemyCollisionResolver.Resolve(GameState.Player, enemy);

                foreach (var block in room.Blocks)
                {
                    enemyBlockCollisionResolver.Resolve(enemy, block);
                }
            }

            //Update Items
            for (int i = room.Items.Count - 1; i >= 0; i--)
            {
                IItem item = room.Items[i];
                item.Update(gameTime);
                playerItemCollisionResolver.Resolve(GameState.Player, item);
            }

            // Remove collected items **AFTER** checking all items
            foreach (var item in GameState.itemsToRemove)
            {
                room.Items.Remove(item);
            }
            GameState.itemsToRemove.Clear();
        }
    }
}