using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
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

            if (DifficultyManager.Instance.CurrentDifficulty == GameDifficulty.Hell)
                ApplyHellMode(rooms[newRoomID]);
        }

        // Hell mode: every enemy becomes Aquamentus. Bosses already there are kept, so they keep their damage.
        public static void ApplyHellMode(RoomContents room)
        {
            for (int i = 0; i < room.Enemies.Count; i++)
            {
                if (room.Enemies[i] is not Aquamentus)
                    room.Enemies[i] = RoomContents.NewAquamentus(room.Enemies[i].Position, room.Projectiles);
            }
        }

        // returns -1 when there is no room in that direction
        public int TryGetNeighborRoomID(Dir dir)
        {
            return rooms[GameState.currentRoomID].Neighbors.TryGetValue(dir, out int id) ? id : -1;
        }
    }
}
