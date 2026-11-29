using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using FiveGuysFixed.Config;
using FiveGuysFixed.GameStates;
using FiveGuysFixed.Projectiles;

namespace FiveGuysFixed.Enemies
{
    // walks like other enemies and now and then throws a boomerang at Link
    public class Goriya : Enemy
    {
        private readonly List<IProjectile> projectiles;
        private readonly Texture2D boomerangTexture;
        private readonly int attackCooldownMax;
        private int attackCooldown;

        public Goriya(Vector2 position, Texture2D enemyTexture, Texture2D boomerangTexture, List<IProjectile> projectiles)
            : base(position, null)
        {
            SetFacingSprites(enemyTexture, 48, downX: 16, upX: 112, rightX: 48, leftX: 80);
            this.boomerangTexture = boomerangTexture;
            this.projectiles = projectiles;
            attackCooldownMax = DifficultyManager.Instance.CurrentDifficulty switch
            {
                GameDifficulty.Easy => 200,
                GameDifficulty.Hard => 100,
                GameDifficulty.Hell => 60,
                _ => 120,
            };
            attackCooldown = attackCooldownMax;
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            if (attackCooldown > 0) attackCooldown--;
            int attackChance = DifficultyManager.Instance.CurrentDifficulty switch
            {
                GameDifficulty.Hard => 2,
                GameDifficulty.Hell => 4,
                _ => 1, // % per step once the cooldown is over
            };
            if (attackCooldown <= 0 && rnd.Next(100) < attackChance)
            {
                Attack();
                attackCooldown = attackCooldownMax;
            }
        }

        private void Attack()
        {
            if (projectiles == null || boomerangTexture == null) return;

            Vector2 direction = GameState.PlayerState.position - Position;
            direction = direction == Vector2.Zero ? new Vector2(1, 0) : Vector2.Normalize(direction);

            float speed = DifficultyManager.Instance.CurrentDifficulty switch
            {
                GameDifficulty.Hard => 8f,
                GameDifficulty.Hell => 10f,
                _ => 6f,
            };
            projectiles.Add(new Boomerang(boomerangTexture, Position.X, Position.Y, direction * speed, this));
        }
    }
}
