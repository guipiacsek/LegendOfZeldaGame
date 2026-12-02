using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using FiveGuysFixed.Blocks;
using FiveGuysFixed.Common;
using FiveGuysFixed.GameStates;
using Microsoft.Xna.Framework;

namespace FiveGuysFixed.Config
{
    // One save slot. Written when Link enters a room and on "Save & Quit"; read by "Continue".
    public static class SaveGame
    {
        // %LOCALAPPDATA% on Windows, ~/Library/Application Support on macOS
        public static string FilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FiveGuysZelda", "save.json");

        public static bool Exists => File.Exists(FilePath);

        public class Data
        {
            public int Version { get; set; } = 1;
            public string Difficulty { get; set; }
            public int Room { get; set; }
            public float X { get; set; }
            public float Y { get; set; }
            public int Health { get; set; }
            public int GreenRupees { get; set; }
            public int RedRupees { get; set; }
            public int Bombs { get; set; }
            public int Food { get; set; }
            public int Keys { get; set; }
            public string Weapon { get; set; }
            public bool HasBow { get; set; }
            public string EquippedB { get; set; }
            public List<int> Visited { get; set; } = new();
            // per room: positions in the level file of enemies beaten / items picked up
            public Dictionary<int, List<int>> GoneEnemies { get; set; } = new();
            public Dictionary<int, List<int>> GoneItems { get; set; } = new();
            public List<string> UnlockedDoors { get; set; } = new(); // "room:SIDE"
            public double PlayTime { get; set; }
            public int Kills { get; set; }
            public int Deaths { get; set; }
            public int RupeesCollected { get; set; }
        }

        public static void Save()
        {
            var ps = GameState.PlayerState;
            var data = new Data
            {
                Difficulty = DifficultyManager.Instance.CurrentDifficulty.ToString(),
                Room = GameState.currentRoomID,
                X = ps.position.X,
                Y = ps.position.Y,
                Health = ps.health,
                GreenRupees = ps.greenRupees,
                RedRupees = ps.redRupees,
                Bombs = ps.bombCount,
                Food = ps.foodCount,
                Keys = ps.keyCount,
                Weapon = ps.heldWeapon.ToString(),
                HasBow = ps.hasBow,
                EquippedB = GameState.EquippedB?.Name,
                Visited = GameState.VisitedRooms.OrderBy(r => r).ToList(),
                PlayTime = GameState.Stats.PlayTime,
                Kills = GameState.Stats.Kills,
                Deaths = GameState.Stats.Deaths,
                RupeesCollected = GameState.Stats.RupeesCollected,
            };

            foreach (var (id, room) in GameState.roomManager.rooms)
            {
                var enemiesLeft = room.Enemies.Where(room.SpawnIndex.ContainsKey).Select(e => room.SpawnIndex[e]).ToHashSet();
                var itemsLeft = room.Items.Where(room.SpawnIndex.ContainsKey).Select(i => room.SpawnIndex[i]).ToHashSet();
                var goneEnemies = room.EnemySpawns.Where(i => !enemiesLeft.Contains(i)).ToList();
                var goneItems = room.ItemSpawns.Where(i => !itemsLeft.Contains(i)).ToList();
                if (goneEnemies.Count > 0) data.GoneEnemies[id] = goneEnemies;
                if (goneItems.Count > 0) data.GoneItems[id] = goneItems;
                foreach (var door in room.Blocks.OfType<Door>().Where(d => d.StartedLocked && d.State == DoorState.Open))
                    data.UnlockedDoors.Add($"{id}:{door.Side}");
            }

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                // write a temp file first, then swap it in, so a crash mid-write can't leave a broken save
                string temp = FilePath + ".tmp";
                File.WriteAllText(temp, JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
                File.Move(temp, FilePath, overwrite: true);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                System.Diagnostics.Debug.WriteLine("Could not save: " + e.Message); // the game keeps running without a save
            }
        }

        // restores the saved run; returns false (and changes nothing) if there is no readable save
        public static bool Load()
        {
            Data data = Peek();
            if (data == null || !GameState.roomManager.rooms.ContainsKey(data.Room)) return false;

            if (Enum.TryParse(data.Difficulty, out GameDifficulty difficulty))
                DifficultyManager.Instance.SetDifficulty(difficulty);

            GameState.Player.Reset(); // fresh rooms and player, then apply the save on top

            foreach (var (id, gone) in data.GoneEnemies)
                if (GameState.roomManager.rooms.TryGetValue(id, out var room))
                    room.Enemies.RemoveAll(e => room.SpawnIndex.TryGetValue(e, out int i) && gone.Contains(i));
            foreach (var (id, gone) in data.GoneItems)
                if (GameState.roomManager.rooms.TryGetValue(id, out var room))
                    room.Items.RemoveAll(it => room.SpawnIndex.TryGetValue(it, out int i) && gone.Contains(i));
            foreach (var door in data.UnlockedDoors)
            {
                var parts = door.Split(':');
                if (parts.Length == 2 && int.TryParse(parts[0], out int roomId) && Enum.TryParse(parts[1], out Dir side))
                    GameState.roomManager.UnlockDoor(roomId, side);
            }

            var ps = GameState.PlayerState;
            ps.health = Math.Clamp(data.Health, 1, 6);
            ps.greenRupees = data.GreenRupees;
            ps.redRupees = data.RedRupees;
            ps.bombCount = data.Bombs;
            ps.foodCount = data.Food;
            ps.keyCount = data.Keys;
            ps.hasBow = data.HasBow;
            if (Enum.TryParse(data.Weapon, out WeaponType weapon)) ps.heldWeapon = weapon;
            GameState.EquippedB = data.EquippedB switch
            {
                "Bomb" => new EquippedItemSlot("Bomb", () => ps.bombCount, c => ps.bombCount = c),
                "Food" => new EquippedItemSlot("Food", () => ps.foodCount, c => ps.foodCount = c),
                _ => null,
            };

            GameState.Stats = new RunStats { PlayTime = data.PlayTime, Kills = data.Kills, Deaths = data.Deaths, RupeesCollected = data.RupeesCollected };

            GameState.roomManager.SwitchRoom(data.Room);
            GameState.VisitedRooms.UnionWith(data.Visited);
            ps.position = ps.previousPosition = new Vector2(data.X, data.Y);
            return true;
        }

        // reads the save without applying it (title screen summary); null if there is none or it can't be read
        public static Data Peek()
        {
            try
            {
                return Exists ? JsonSerializer.Deserialize<Data>(File.ReadAllText(FilePath)) : null;
            }
            catch (Exception e) when (e is IOException || e is JsonException || e is UnauthorizedAccessException)
            {
                return null;
            }
        }

        public static void Delete()
        {
            try { if (Exists) File.Delete(FilePath); }
            catch (IOException) { }
        }
    }
}
