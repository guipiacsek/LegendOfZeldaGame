using System;
using FiveGuysFixed.Controls;
using FiveGuysFixed.GameStates;
using FiveGuysFixed.LinkPlayer;
using FiveGuysFixed.Weapons___Items;
using FiveGuysFixed.RoomHandling;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace FiveGuysFixed
{
    // main game class that sets up and runs the game loop.
    public class Game1 : Game
    {
        public const float MusicVolume = 0.3f;
        // the game is laid out for this size and scaled to fit whatever window it gets
        public const int VirtualWidth = 1280, VirtualHeight = 1160;
        // game logic always runs 60 steps a second; drawing runs at the screen's refresh rate and smooths between steps
        private const double StepSeconds = 1.0 / 60;

        private KeyboardController keyboardController;
        private GamepadController gamepadController;

        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private RenderTarget2D screen; // the game is drawn here at 1280x1160, then scaled to the window
        private double accumulator, totalSeconds;
        private Point windowedSize;
        public Vector2 centreScreen;

        public Player Player { get; set; }
        public Song backgroundMusic;
        public bool isMuted = false; // if true, no background music

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            _graphics.SynchronizeWithVerticalRetrace = true;
            _graphics.HardwareModeSwitch = false; // borderless full screen, no display mode change
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            IsFixedTimeStep = false;
            Window.AllowUserResizing = true;
        }

        // called once at game start and sets up states, controllers, etc
        protected override void Initialize()
        {
            // open at up to 90% of the monitor, keeping the game's shape
            var display = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
            float fit = Math.Min(1f, 0.9f * Math.Min((float)display.Width / VirtualWidth, (float)display.Height / VirtualHeight));
            windowedSize = new Point((int)(VirtualWidth * fit), (int)(VirtualHeight * fit));
            _graphics.PreferredBackBufferWidth = windowedSize.X;
            _graphics.PreferredBackBufferHeight = windowedSize.Y;
            _graphics.ApplyChanges();

            centreScreen = new Vector2(VirtualWidth / 2, VirtualHeight / 2);

            // set up shared GameState stuff
            GameState.WindowWidth = VirtualWidth;
            GameState.WindowHeight = 880;
            GameState.PlayerState = new PlayerState(new Vector2(GameState.WindowWidth / 2, GameState.WindowHeight / 2));
            GameState.roomManager = new RoomManager();
            GameState.contentLoader = new ContentLoader();
            GameState.currentRoomID = 1;
            GameState.Player = new Player(this);
            GameState.transitionManager = new TransitionManager();
            GameState.Game = this;

            keyboardController = new KeyboardController(this);
            gamepadController = new GamepadController(this);

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            screen = new RenderTarget2D(GraphicsDevice, VirtualWidth, VirtualHeight);

            GameState.Player.LoadContent(Content);
            GameState.contentLoader.LoadContent(Content);
            GameState.contentLoader.Pixel = new Texture2D(GraphicsDevice, 1, 1);
            GameState.contentLoader.Pixel.SetData(new[] { Color.White });

            GameState.roomManager.LoadRooms();
            GameState.roomManager.SwitchRoom(GameState.currentRoomID);

            GameStateManager.Initialize(Content);
            GameStateManager.SetState(new TitleScreenState(this));

            LoadBackgroundMusic();
        }

        private void LoadBackgroundMusic()
        {
            backgroundMusic = Content.Load<Song>("Zelda_Bgm");
            MediaPlayer.IsRepeating = true;
            ApplyVolume();
            MediaPlayer.Play(backgroundMusic);
        }

        // music follows mute + master volume; sound effects follow master volume
        public void ApplyVolume()
        {
            MediaPlayer.Volume = isMuted ? 0f : MusicVolume * GameState.Volume;
            SoundEffect.MasterVolume = GameState.Volume;
        }

        public void ToggleFullScreen()
        {
            if (_graphics.IsFullScreen)
            {
                _graphics.IsFullScreen = false;
                _graphics.PreferredBackBufferWidth = windowedSize.X;
                _graphics.PreferredBackBufferHeight = windowedSize.Y;
            }
            else
            {
                windowedSize = new Point(Window.ClientBounds.Width, Window.ClientBounds.Height);
                var display = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
                _graphics.PreferredBackBufferWidth = display.Width;
                _graphics.PreferredBackBufferHeight = display.Height;
                _graphics.IsFullScreen = true;
            }
            _graphics.ApplyChanges();
        }

        // runs as many fixed 60 Hz game steps as real time needs, then lets Draw smooth between the last two
        protected override void Update(GameTime gameTime)
        {
            accumulator += Math.Min(gameTime.ElapsedGameTime.TotalSeconds, 0.25);
            int steps = 0;
            while (accumulator >= StepSeconds && steps < 5)
            {
                Step();
                accumulator -= StepSeconds;
                steps++;
            }
            if (steps == 5) accumulator = 0; // way behind (e.g. window dragged): drop time instead of fast-forwarding

            // menus and pauses draw things where they are; only live gameplay is smoothed
            GameState.RenderAlpha = GameStateManager.CurrentState is GamePlayState ? (float)(accumulator / StepSeconds) : 1f;

            base.Update(gameTime);
        }

        private void Step()
        {
            totalSeconds += StepSeconds;
            var stepTime = new GameTime(TimeSpan.FromSeconds(totalSeconds), TimeSpan.FromSeconds(StepSeconds));

            Input.Update();
            bool cmd = Input.Down(Keys.LeftWindows) || Input.Down(Keys.RightWindows);
            if (Input.Pressed(Keys.F11) || (cmd && Input.Pressed(Keys.F))) ToggleFullScreen();

            GameState.PlayerState.previousPosition = GameState.PlayerState.position;

            if (GameState.IsTransitioning)
            {
                GameState.transitionManager.Update(stepTime);
                return;
            }

            GameStateManager.Update(stepTime);
        }

        // custom game logic per frame, called by the active GamePlayState
        public void GameUpdateLogic(GameTime gameTime)
        {
            GameState.Stats.PlayTime += gameTime.ElapsedGameTime.TotalSeconds;

            if (GameState.PendingBomb)
            {
                GameState.roomManager.getCurrentRoom().Items.Add(new BombPlaced(GameState.contentLoader.bombTexture, GameState.PendingPos));
                GameState.PendingBomb = false;
            }

            // items are updated in RoomRenderer.Update; here we only drop bombs that finished exploding
            GameState.roomManager.getCurrentRoom().Items.RemoveAll(it => it is BombPlaced bp && bp.IsFinished);

            keyboardController.Update();
            gamepadController.Update();
            if (GameStateManager.CurrentState is not GamePlayState) return; // a key opened a menu

            GameState.Player.Update(gameTime);

            CheckTransition.CheckRoomExit();
            if (GameState.IsTransitioning) return;

            RoomRenderer.Update(gameTime);

            UpdateProjectiles(gameTime);
        }

        // updates projectiles in the current room and removes finished ones
        private void UpdateProjectiles(GameTime gameTime)
        {
            var projectiles = GameState.roomManager.getCurrentRoom().Projectiles;
            for (int i = 0; i < projectiles.Count; i++)
            {
                projectiles[i].Update(gameTime);

                if (projectiles[i].IsFinished())
                {
                    projectiles.RemoveAt(i);
                    i--;
                }
            }
        }

        protected override void Draw(GameTime gameTime)
        {
            // 1) draw the game at its own 1280x1160 size
            GraphicsDevice.SetRenderTarget(screen);
            GraphicsDevice.Clear(Color.LightGoldenrodYellow);
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            GameStateManager.Draw(_spriteBatch);
            _spriteBatch.End();

            // 2) scale that picture to the window, centered, with black bars where the shape doesn't match.
            // Smooth (linear) scaling keeps every game pixel the same size, unlike stretching pixel art directly.
            GraphicsDevice.SetRenderTarget(null);
            GraphicsDevice.Clear(Color.Black);
            var vp = GraphicsDevice.Viewport;
            float scale = Math.Min((float)vp.Width / VirtualWidth, (float)vp.Height / VirtualHeight);
            int w = (int)(VirtualWidth * scale), h = (int)(VirtualHeight * scale);
            _spriteBatch.Begin(samplerState: SamplerState.LinearClamp);
            _spriteBatch.Draw(screen, new Rectangle((vp.Width - w) / 2, (vp.Height - h) / 2, w, h), Color.White);
            _spriteBatch.End();

            base.Draw(gameTime);
        }

        // called by GamePlayState to render the scene like player, room, HUD
        public void GameDrawLogic(SpriteBatch spriteBatch)
        {
            RoomRenderer.Draw(spriteBatch);

            GameState.Player.Draw(spriteBatch);

            if (GameState.currentRoomID == GameState.ShopRoomId && !GameState.IsTransitioning)
            {
                spriteBatch.DrawString(GameState.contentLoader.DefaultFont, "SHOP  -  press X (or LB) to buy items", new Vector2(390, 200), Color.White);
            }

            GameState.HUD.Draw(spriteBatch);
            GameState.HUD.DrawBossBar(spriteBatch);

            foreach (var projectile in GameState.roomManager.getCurrentRoom().Projectiles)
            {
                projectile.Draw(spriteBatch);
            }
        }
    }
}
