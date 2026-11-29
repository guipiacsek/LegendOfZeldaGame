using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using FiveGuysFixed.Config;

namespace FiveGuysFixed.Enemies
{
    public class Tektike : Enemy
    {
        public Tektike(Vector2 position, Texture2D enemyTexture)
            : base(position, new EnemySprite(enemyTexture, 16, 80, 16, 16, 2)) { }

        // in Hell mode, 1 in 4 jumps is a fast lunge
        protected override void ChooseDirection()
        {
            base.ChooseDirection();
            if (DifficultyManager.Instance.CurrentDifficulty == GameDifficulty.Hell && rnd.Next(100) < 25)
                velocity *= 1.8f;
        }
    }
}
