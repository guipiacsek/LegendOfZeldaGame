using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using FiveGuysFixed.Blocks;
using FiveGuysFixed.GameStates;
using FiveGuysFixed.Enemies;
using FiveGuysFixed.Common;
using FiveGuysFixed.Config;

namespace FiveGuysFixed.RoomHandling
{
    public class RoomManager
    {
        public Dictionary<int, RoomContents> rooms = new();

        public RoomContents getCurrentRoom() { return rooms[GameState.currentRoomID]; }

        // (re)loads every room from the XML, so enemies and items come back
        public void LoadRooms()
        {
            rooms.Clear();
            LoadRoomsFromXML(Path.Combine(AppContext.BaseDirectory, "Content", "RoomDirectory.xml"));
        }

        public void LoadRoomsFromXML(string filePath)
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(filePath);
            XmlNodeList roomNodes = xmlDoc.SelectNodes("//Room");

            foreach (XmlNode roomNode in roomNodes)
            {
                int roomId = int.Parse(roomNode.Attributes["id"].Value);
                Dictionary<Dir, int> Neighbors = new();

                XmlNodeList neighborNodes = roomNode.SelectNodes("Neighbor");
                foreach (XmlNode neighbor in neighborNodes)
                {
                    string dirStr = neighbor.Attributes["direction"].Value;
                    int neighborId = int.Parse(neighbor.Attributes["id"].Value);

                    if (Enum.TryParse(dirStr, true, out Dir dir))
                    {
                        Neighbors[dir] = neighborId;
                    }
                }
                rooms[roomId] = new RoomContents(roomNode, Neighbors);
            }
        }

        public void SwitchRoom(int newRoomID)
        {
            if (!rooms.ContainsKey(newRoomID)) return;
            rooms[GameState.currentRoomID].Projectiles.Clear();
            GameState.currentRoomID = newRoomID;
            GameState.VisitedRooms.Add(newRoomID);
            rooms[newRoomID].OnEnter();

            if (DifficultyManager.Instance.CurrentDifficulty == GameDifficulty.Hell)
                ApplyHellMode(rooms[newRoomID]);
        }

        // Hell mode: every enemy becomes Aquamentus. Bosses already there are kept, so they keep their damage.
        public static void ApplyHellMode(RoomContents room)
        {
            for (int i = 0; i < room.Enemies.Count; i++)
            {
                var old = room.Enemies[i];
                if (old is Aquamentus) continue;
                var boss = RoomContents.NewAquamentus(old.Position, room.Projectiles);
                if (room.SpawnIndex.TryGetValue(old, out int index)) room.SpawnIndex[boss] = index;
                room.Enemies[i] = boss;
            }
        }

        // opens a locked door and the matching door on the other side of the wall
        public void UnlockDoor(int roomId, Dir side)
        {
            if (!rooms.TryGetValue(roomId, out var room)) return;
            foreach (var door in room.Blocks.OfType<Door>().Where(d => d.Side == side)) door.Unlock();
            if (room.Neighbors.TryGetValue(side, out int otherId) && rooms.TryGetValue(otherId, out var other))
            {
                foreach (var door in other.Blocks.OfType<Door>().Where(d => d.Side == Door.Opposite(side))) door.Unlock();
            }
        }

        // returns -1 when there is no room in that direction
        public int TryGetNeighborRoomID(Dir dir)
        {
            return rooms[GameState.currentRoomID].Neighbors.TryGetValue(dir, out int id) ? id : -1;
        }
    }
}
