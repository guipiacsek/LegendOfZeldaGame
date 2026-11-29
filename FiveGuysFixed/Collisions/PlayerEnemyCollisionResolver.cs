using Microsoft.Xna.Framework;
using FiveGuysFixed.LinkPlayer;
using FiveGuysFixed.Enemies;
using FiveGuysFixed.GameStates;
using FiveGuysFixed.Collisions;
using FiveGuysFixed.Common;

public class PlayerEnemyCollisionResolver
{
    private readonly CollisionDetector collisionDetector;

    public PlayerEnemyCollisionResolver()
    {
        collisionDetector = new CollisionDetector();
    }

    public void Resolve(IPlayer player, IEnemy enemy)
    {
        if (player.IsInvincible) return;

        Rectangle playerRect = player.GetBoundingBox(64, 64);
        Rectangle enemyRect = enemy.BoundingBox;

        if (collisionDetector.IsColliding(playerRect, enemyRect))
        {
            player.TakeDamage(1);
            player.SetInvincibility(2.5f);

            // pushed straight away from the enemy (it used to be "backwards from where Link faces", which could push him into it)
            const int knockback = 35;
            Vector2 away = GameState.PlayerState.position - enemyRect.Center.ToVector2();
            if (away == Vector2.Zero) away = new Vector2(0, 1);
            GameState.PlayerState.position += Vector2.Normalize(away) * knockback;
        }
    }
}
