using System;
using System.Collections.Generic;
using FiveGuysFixed.Controls;
using FiveGuysFixed.GameStates;
using FiveGuysFixed.LinkPlayer;
using FiveGuysFixed.Weapons___Items;
using FiveGuysFixed.RoomHandling;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;

namespace FiveGuysFixed
{
    // main game class that sets up and runs the game loop.
    public class Game1 : Game
    {
        public const float MusicVolume = 0.3f;
        // the game is laid out for this size and scaled to fit whatever window it gets
        public const int VirtualWidth = 1280, VirtualHeight = 1160;
        private Texture2D whitePixel;

        private KeyboardController keyboardController;
        private GamepadController gamepadController;

        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        public Vector2 centreScreen;

        public Player Player { get; set; }
        public Song backgroundMusic;
        public bool isMuted = false; // if true, no background music

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            Window.AllowUserResizing = true;
        }

        // called once at game start and sets up states, controllers, etc
        protected override void Initialize()
        {
            // open at up to 90% of the monitor, keeping the game's shape
            var display = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
            float fit = Math.Min(1f, 0.9f * Math.Min((float)display.Width / VirtualWidth, (float)display.Height / VirtualHeight));
            _graphics.PreferredBackBufferWidth = (int)(VirtualWidth * fit);
            _graphics.PreferredBackBufferHeight = (int)(VirtualHeight * fit);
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
            GameStateManager.Initialize(Content);
            GameStateManager.SetState(new TitleScreenState(this));

            _spriteBatch = new SpriteBatch(GraphicsDevice);

            GameState.Player.LoadContent(Content);
            GameState.contentLoader.LoadContent(Content);

            GameState.roomManager.LoadRooms();
            GameState.roomManager.SwitchRoom(GameState.currentRoomID);

            LoadBackgroundMusic();
        }

        private void LoadBackgroundMusic()
        {
            backgroundMusic = Content.Load<Song>("Zelda_Bgm");
            MediaPlayer.IsRepeating = true;
            MediaPlayer.Volume = MusicVolume;
            MediaPlayer.Play(backgroundMusic);
        }

        // called every frame by MonoGame and updates game logic or handles transitions
        protected override void Update(GameTime gameTime)
        {
            if (GameState.IsTransitioning)
            {
                GameState.transitionManager.Update(gameTime);
                base.Update(gameTime);
                return;
            }

            // let current GameState handle updates
            GameStateManager.Update(gameTime);

            base.Update(gameTime);
        }

        // custom game logic per frame, called by the active GamePlayState
        public void GameUpdateLogic(GameTime gameTime)
        {
            if (GameState.PendingBomb)
            {
                GameState.roomManager.getCurrentRoom().Items.Add(new BombPlaced(GameState.contentLoader.bombTexture, GameState.PendingPos));
                GameState.PendingBomb = false;
            }

            // items are updated in RoomRenderer.Update; here we only drop bombs that finished exploding
            GameState.roomManager.getCurrentRoom().Items.RemoveAll(it => it is BombPlaced bp && bp.IsFinished);

            keyboardController.Update();
            gamepadController.Update();

            GameState.Player.Update(gameTime);

            // if there's a transition, handle that first
            if (GameState.IsTransitioning)
            {
                GameState.transitionManager.Update(gameTime);
                return;
            }

            CheckTransition.CheckRoomExit();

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
            // scale the 1280x1160 game to the window, centered, with black bars on the sides that don't fit
            var vp = GraphicsDevice.Viewport;
            float scale = Math.Min((float)vp.Width / VirtualWidth, (float)vp.Height / VirtualHeight);
            var fitToWindow = Matrix.CreateScale(scale) *
                Matrix.CreateTranslation((vp.Width - VirtualWidth * scale) / 2, (vp.Height - VirtualHeight * scale) / 2, 0);

            if (whitePixel == null)
            {
                whitePixel = new Texture2D(GraphicsDevice, 1, 1);
                whitePixel.SetData(new[] { Color.White });
            }

            GraphicsDevice.Clear(Color.Black);

            _spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: fitToWindow);
            _spriteBatch.Draw(whitePixel, new Rectangle(0, 0, VirtualWidth, VirtualHeight), Color.LightGoldenrodYellow);
            GameStateManager.Draw(_spriteBatch);
            _spriteBatch.End();

            base.Draw(gameTime);
        }

        // called by GamePlayState to render the scene like player, room, HUD
        public void GameDrawLogic(SpriteBatch spriteBatch)
        {
            RoomRenderer.Draw(spriteBatch);

            GameState.Player.Draw(spriteBatch);

            GameState.HUD.Draw(spriteBatch);

            foreach (var projectile in GameState.roomManager.getCurrentRoom().Projectiles)
            {
                projectile.Draw(spriteBatch);
            }
        }
    }
}
