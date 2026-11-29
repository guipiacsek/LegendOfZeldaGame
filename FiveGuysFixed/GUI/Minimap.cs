using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using FiveGuysFixed.GameStates;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace FiveGuysFixed.GUI
{
    public class MiniMap
    {
        private Texture2D mapTexture;        // minimap background
        private Texture2D linkDotTexture;    // red dot for Link's position
        private Vector2 mapPosition;         // position of the minimap on screen
        private int mapWidth, mapHeight;     // minimap dimensions
        private GraphicsDevice graphicsDevice;

        private const int DOT_SIZE = 8;      // size of Link's position indicator
        private Vector2 mapOffset;           // offset for fine-tuning

        private float roomWidth = 720;
        private float roomHeight = 528;

        private float ROOM_WID;
        private float ROOM_HEI;

        private Dictionary<int, Vector2> roomPositions;

        private Dictionary<int, Vector2> roomWorldPositions;

        private const int TriforceRoom = 5;  // marked with a gold dot once visited
        private readonly float scale;

        public MiniMap(GraphicsDevice graphicsDevice, Vector2 mapPosition, int mapWidth, int mapHeight)
        {
            this.graphicsDevice = graphicsDevice;
            this.mapPosition = mapPosition;
            this.mapWidth = mapWidth;
            this.mapHeight = mapHeight;

            scale = mapWidth / 220f;
            // calculate room size on minimap (6 rooms across)
            ROOM_WID = mapWidth / 6;
            ROOM_HEI = mapHeight / 6;

            linkDotTexture = new Texture2D(graphicsDevice, 1, 1);
            linkDotTexture.SetData(new[] { Color.Red });

            // add a small offset for fine-tuning positioning
            mapOffset = new Vector2(8f * scale, 8f * scale);

            InitializeRoomPositions();
        }

        public void LoadContent(ContentManager content)
        {
            mapTexture = content.Load<Texture2D>("Minimap1");
        }

        public void LoadContent(Texture2D texture)
        {
            mapTexture = texture;
        }

        private void InitializeRoomPositions()
        {
            roomPositions = new Dictionary<int, Vector2>
            {
                { 1, new Vector2(22, 3) * scale },
                { 2, new Vector2(60, 3) * scale },
                { 3, new Vector2(60, 40) * scale },
                { 4, new Vector2(132, 40) * scale },
                { 5, new Vector2(169, 40) * scale },
                { 6, new Vector2(0, 75) * scale },
                { 7, new Vector2(22, 75) * scale },
                { 8, new Vector2(60, 75) * scale },
                { 9, new Vector2(95, 75) * scale },
                { 10, new Vector2(132, 75) * scale },
                { 11, new Vector2(22, 115) * scale },
                { 12, new Vector2(60, 115) * scale },
                { 13, new Vector2(95, 115) * scale },
                { 14, new Vector2(60, 150) * scale },
                { 15, new Vector2(22, 185) * scale },
                { 16, new Vector2(60, 185) * scale },
                { 17, new Vector2(75, 185) * scale }
            };

            // room world positions
            roomWorldPositions = new Dictionary<int, Vector2>
            {
                { 1, new Vector2(1 * ROOM_WID, 0 * ROOM_HEI) },
                { 2, new Vector2(2 * ROOM_WID, 0 * ROOM_HEI) },
                { 3, new Vector2(2 * ROOM_WID, 1 * ROOM_HEI) },
                { 4, new Vector2(4 * ROOM_WID, 1 * ROOM_HEI) },
                { 5, new Vector2(5 * ROOM_WID, 1 * ROOM_HEI) },
                { 6, new Vector2(0 * ROOM_WID, 2 * ROOM_HEI) },
                { 7, new Vector2(1 * ROOM_WID, 2 * ROOM_HEI) },
                { 8, new Vector2(2 * ROOM_WID, 2 * ROOM_HEI) },
                { 9, new Vector2(3 * ROOM_WID, 2 * ROOM_HEI) },
                { 10, new Vector2(4 * ROOM_WID, 2 * ROOM_HEI) },
                { 11, new Vector2(1 * ROOM_WID, 3 * ROOM_HEI) },
                { 12, new Vector2(2 * ROOM_WID, 3 * ROOM_HEI) },
                { 13, new Vector2(3 * ROOM_WID, 3 * ROOM_HEI) },
                { 14, new Vector2(2 * ROOM_WID, 4 * ROOM_HEI) },
                { 15, new Vector2(1 * ROOM_WID, 5 * ROOM_HEI) },
                { 16, new Vector2(2 * ROOM_WID, 5 * ROOM_HEI) },
                { 17, new Vector2(3 * ROOM_WID, 5 * ROOM_HEI) }
            };
        }

        public void Update(GameTime gameTime)
        {

        }

        public void Draw(SpriteBatch spriteBatch)
        {
            Draw(spriteBatch, GameState.PlayerState.position, GameState.currentRoomID);
        }
        public void Draw(SpriteBatch spriteBatch, Vector2 playerPosition, int roomID)
        {
            if (mapTexture != null)
            {
                spriteBatch.Draw(mapTexture, new Rectangle(
                    (int)mapPosition.X,
                    (int)mapPosition.Y,
                    mapWidth,
                    mapHeight),
                    Color.White);
            }

            // fog: rooms Link hasn't been to are covered with the map's white background
            var pixel = GameState.contentLoader.Pixel;
            foreach (var (id, cell) in roomWorldPositions)
            {
                var cellRect = new Rectangle((int)(mapPosition.X + cell.X), (int)(mapPosition.Y + cell.Y), (int)Math.Ceiling(ROOM_WID), (int)Math.Ceiling(ROOM_HEI));
                if (!GameState.VisitedRooms.Contains(id))
                    spriteBatch.Draw(pixel, cellRect, Color.White);
                else if (id == TriforceRoom)
                    spriteBatch.Draw(pixel, new Rectangle(cellRect.Center.X - DOT_SIZE / 2, cellRect.Center.Y - DOT_SIZE / 2, DOT_SIZE, DOT_SIZE), Color.Gold);
            }

            if (roomPositions.TryGetValue(roomID, out Vector2 roomMinimapPosition))
            {
                float relativeX = (playerPosition.X - 96) / 528;
                float relativeY = (playerPosition.Y - 336) / 288;

                relativeX = MathHelper.Clamp(relativeX, 0f, 1f);
                relativeY = MathHelper.Clamp(relativeY, 0f, 1f);

                //Debug.WriteLine($"Player Position: X={playerPosition.X}, Y={playerPosition.Y}");
                //Debug.WriteLine($"Relative Position: X={relativeX}, Y={relativeY}");

                Vector2 dotPosition = mapPosition + roomMinimapPosition + mapOffset + new Vector2(
                    relativeX * (ROOM_WID - 12f * scale),
                    relativeY * (ROOM_HEI - 12f * scale)
                );

                //Debug.WriteLine($"Dot Position: X={dotPosition.X}, Y={dotPosition.Y}");

                spriteBatch.Draw(linkDotTexture, new Rectangle(
                    (int)dotPosition.X - DOT_SIZE / 2,
                    (int)dotPosition.Y - DOT_SIZE / 2,
                    DOT_SIZE,
                    DOT_SIZE),
                    Color.Red);
            }
            else
            {
                //Debug.WriteLine($"Room {roomID} not found in position dictionaries");
            }

            int borderThickness = 2;
            spriteBatch.Draw(linkDotTexture, new Rectangle(
                (int)mapPosition.X,
                (int)mapPosition.Y,
                mapWidth,
                borderThickness),
                Color.Black);

            spriteBatch.Draw(linkDotTexture, new Rectangle(
                (int)mapPosition.X,
                (int)mapPosition.Y + mapHeight - borderThickness,
                mapWidth,
                borderThickness),
                Color.Black);

            spriteBatch.Draw(linkDotTexture, new Rectangle(
                (int)mapPosition.X,
                (int)mapPosition.Y,
                borderThickness,
                mapHeight),
                Color.Black);

            spriteBatch.Draw(linkDotTexture, new Rectangle(
                (int)mapPosition.X + mapWidth - borderThickness,
                (int)mapPosition.Y,
                borderThickness,
                mapHeight),
                Color.Black);
        }

        public void Dispose()
        {
            linkDotTexture?.Dispose();
        }
    }
}