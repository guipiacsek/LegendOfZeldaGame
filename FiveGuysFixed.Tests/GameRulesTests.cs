using System;
using System.IO;
using System.Linq;
using FiveGuysFixed.Blocks;
using FiveGuysFixed.Common;
using FiveGuysFixed.Config;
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
            DifficultyManager.Instance.SetDifficulty(GameDifficulty.Easy);
            GameState.contentLoader = new ContentLoader(); // no textures needed: nothing is drawn
            GameState.PlayerState = new PlayerState(Vector2.Zero);
            GameState.roomManager = new RoomManager();
            GameState.roomManager.rooms[1] = new RoomContents();
            GameState.currentRoomID = 1;
            GameState.Player = new Player(null);
            GameState.EquippedB = null;
            GameState.Stats = new RunStats();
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
        public void Using_a_bomb_costs_the_bomb_not_health()
        {
            GameState.PlayerState.health = 1;
            int bombs = 1;
            GameState.EquippedB = new EquippedItemSlot("Bomb", () => bombs, c => bombs = c);

            GameState.Player.UseBItem();

            Assert.Equal(1, GameState.PlayerState.health);
            Assert.Equal(0, bombs);
            Assert.True(GameState.PendingBomb);
        }

        [Fact]
        public void One_hit_kills_a_one_health_enemy()
        {
            var room = GameState.roomManager.getCurrentRoom();
            var enemy = new TestEnemy();
            room.Enemies.Add(enemy);

            enemy.TakeDamage(1);

            Assert.Empty(room.Enemies);
            Assert.Equal(1, GameState.Stats.Kills);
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

        [Fact]
        public void A_key_opens_both_sides_of_a_locked_door()
        {
            GameState.Player.Reset(); // real rooms from the level file
            var rooms = GameState.roomManager.rooms;
            GameState.roomManager.SwitchRoom(4);
            Door door = rooms[4].Blocks.OfType<Door>().Single(d => d.Side == Dir.RIGHT);
            Assert.Equal(DoorState.Locked, door.State);

            GameState.PlayerState.keyCount = 1;
            GameState.PlayerState.position = door.Area.Center.ToVector2();
            new PlayerBlockCollisionResolver().Resolve(GameState.Player, door);

            Assert.Equal(0, GameState.PlayerState.keyCount);
            Assert.Equal(DoorState.Open, door.State);
            Assert.Equal(DoorState.Open, rooms[5].Blocks.OfType<Door>().Single(d => d.Side == Dir.LEFT).State);
        }

        [Fact]
        public void Save_and_continue_restores_the_run()
        {
            SaveGame.FilePath = Path.Combine(Path.GetTempPath(), $"zelda-test-{Guid.NewGuid()}.json");
            try
            {
                GameState.Player.Reset();
                var rooms = GameState.roomManager.rooms;
                rooms[2].Enemies.RemoveAt(0);         // beat one of the 4 Stalfos
                rooms[2].Items.RemoveAt(0);           // pick up one of the 3 items
                GameState.roomManager.UnlockDoor(4, Dir.RIGHT);
                GameState.roomManager.SwitchRoom(2);
                var ps = GameState.PlayerState;
                ps.position = new Vector2(300, 400);
                ps.health = 3;
                ps.greenRupees = 7;
                ps.keyCount = 1;
                ps.hasBow = true;
                GameState.Stats.Kills = 4;
                SaveGame.Save();

                GameState.Player.Reset(); // lose everything, then continue
                Assert.Equal(4, rooms[2].Enemies.Count);
                Assert.True(SaveGame.Load());

                ps = GameState.PlayerState;
                Assert.Equal(2, GameState.currentRoomID);
                Assert.Equal(new Vector2(300, 400), ps.position);
                Assert.Equal((3, 7, 1, true), (ps.health, ps.greenRupees, ps.keyCount, ps.hasBow));
                Assert.Equal(3, rooms[2].Enemies.Count);
                Assert.Equal(2, rooms[2].Items.Count);
                Assert.Equal(DoorState.Open, rooms[5].Blocks.OfType<Door>().Single(d => d.Side == Dir.LEFT).State);
                Assert.Contains(2, GameState.VisitedRooms);
                Assert.Equal(4, GameState.Stats.Kills);
            }
            finally
            {
                File.Delete(SaveGame.FilePath);
            }
        }
    }
}
