using FiveGuysFixed.Common;
using FiveGuysFixed.RoomHandling;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FiveGuysFixed.Blocks
{
    internal enum DoorState { Open, Wall, Locked }

    // One door on one side of a room. Replaces the 8 near-identical Top/Bottom/Left/RightDoorOpen/Close classes.
    // An open door in a shutter room is drawn shut and blocks while the room still has enemies.
    internal class Door : IBlock
    {
        private const int WallX = 815, OpenX = 848, LockedX = 881, ShutX = 914; // columns in BlockSprite.png
        private const int Size = 32, Scale = 5;

        public Dir Side { get; }
        public DoorState State { get; private set; }
        public bool StartedLocked { get; }

        private readonly Texture2D texture;
        private readonly int x, y; // center of the door, in room pixels
        private readonly RoomContents room;

        public Door(Texture2D texture, int x, int y, Dir side, DoorState state, RoomContents room)
        {
            this.texture = texture;
            this.x = x;
            this.y = y;
            Side = side;
            State = state;
            StartedLocked = state == DoorState.Locked;
            this.room = room;
        }

        public bool Blocking => State != DoorState.Open || room.ShuttersClosed;

        public void Unlock() => State = DoorState.Open;

        private Rectangle Source
        {
            get
            {
                int sourceX = State == DoorState.Wall ? WallX : State == DoorState.Locked ? LockedX : room.ShuttersClosed ? ShutX : OpenX;
                int sourceY = Side switch { Dir.UP => 11, Dir.LEFT => 44, Dir.RIGHT => 77, _ => 110 };
                return new Rectangle(sourceX, sourceY, Size, Size);
            }
        }

        public void Draw(SpriteBatch spriteBatch) => Draw(spriteBatch, Vector2.Zero);

        public void Draw(SpriteBatch spriteBatch, Vector2 offset)
        {
            spriteBatch.Draw(texture, new Vector2(x, y) + offset, Source, Color.White, 0f, new Vector2(Size / 2, Size / 2), Scale, SpriteEffects.None, 0f);
        }

        public void Update(GameTime gameTime) { }

        // the door's full drawn square, whether or not it blocks right now
        public Rectangle Area => new Rectangle(x - Size * Scale / 2, y - Size * Scale / 2, Size * Scale, Size * Scale);

        public Rectangle BoundingBox => Blocking ? Area : Rectangle.Empty;

        public static Dir Opposite(Dir side) => side switch { Dir.UP => Dir.DOWN, Dir.DOWN => Dir.UP, Dir.LEFT => Dir.RIGHT, _ => Dir.LEFT };
    }
}
