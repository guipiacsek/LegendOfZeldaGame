using FiveGuysFixed.Enemies;
using FiveGuysFixed.GameStates;
using FiveGuysFixed.LinkPlayer;
using FiveGuysFixed.RoomHandling;
using FiveGuysFixed.Weapons___Items;
using Microsoft.Xna.Framework;
using Xunit;

namespace FiveGuysFixed.Tests
{
    // One class on purpose: the game keeps its state in statics (GameState), so these tests must not run in parallel.
    public class GameRulesTests
    {
        private class TestEnemy : Enemy
        {
            public TestEnemy() : base(Vector2.Zero, null) { }
        }

        public GameRulesTests()
        {
            GameState.PlayerState = new PlayerState(Vector2.Zero);
            GameState.roomManager = new RoomManager();
            GameState.roomManager.rooms[1] = new RoomContents();
            GameState.currentRoomID = 1;
            GameState.Player = new Player(null);
            GameState.EquippedB = null;
        }

        [Fact]
        public void Shop_charges_only_the_items_own_currency()
        {
            var ps = GameState.PlayerState;
            ps.redRupees = 5;
            var bomb = new ShopItem("Bomb", 2, "Green", null);

            Assert.False(ShopState.TryBuy(ps, bomb)); // no green rupees: nothing charged, nothing given
            Assert.Equal(5, ps.redRupees);
            Assert.Equal(0, ps.bombCount);

            ps.greenRupees = 5;
            Assert.True(ShopState.TryBuy(ps, bomb));
            Assert.Equal(3, ps.greenRupees);
            Assert.Equal(5, ps.redRupees);
            Assert.Equal(1, ps.bombCount);
        }

        [Fact]
        public void Food_at_full_health_stays_at_six()
        {
            int food = 1;
            GameState.EquippedB = new EquippedItemSlot("Food", () => food, c => food = c);

            GameState.Player.UseBItem();

            Assert.Equal(6, GameState.PlayerState.health);
            Assert.Equal(0, food);
            Assert.Null(GameState.EquippedB);
        }

        [Fact]
        public void Bomb_at_one_health_ends_the_game()
        {
            GameState.PlayerState.health = 1;
            int bombs = 1;
            GameState.EquippedB = new EquippedItemSlot("Bomb", () => bombs, c => bombs = c);

            GameState.Player.UseBItem();

            Assert.Equal(0, GameState.PlayerState.health);
            Assert.IsType<GameOverState>(GameStateManager.CurrentState);
        }

        [Fact]
        public void One_hit_kills_a_one_health_enemy()
        {
            var room = GameState.roomManager.getCurrentRoom();
            var enemy = new TestEnemy();
            room.Enemies.Add(enemy);

            enemy.TakeDamage(1);

            Assert.Empty(room.Enemies);
        }

        [Fact]
        public void Hell_mode_keeps_a_damaged_boss()
        {
            var room = GameState.roomManager.getCurrentRoom();
            var boss = new Aquamentus(Vector2.Zero, null, null, room.Projectiles);
            boss.TakeDamage(3);
            room.Enemies.Add(boss);

            RoomManager.ApplyHellMode(room);

            Assert.Same(boss, Assert.Single(room.Enemies));
            Assert.Equal(7, boss.health);
        }
    }
}
