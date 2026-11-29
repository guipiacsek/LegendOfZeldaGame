using FiveGuysFixed.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace FiveGuysFixed.Controls
{
    // Keyboard + gamepad state, read once per game step, so every screen sees the same "just pressed" edges.
    public static class Input
    {
        private static KeyboardState keysNow, keysBefore;
        private static GamePadState padNow, padBefore;
        internal static System.Func<KeyboardState> ReadKeys = Keyboard.GetState; // scripted play-tests swap this

        public static void Update()
        {
            keysBefore = keysNow;
            keysNow = ReadKeys();
            padBefore = padNow;
            padNow = GamePad.GetState(PlayerIndex.One);
        }

        public static bool Down(Keys k) => keysNow.IsKeyDown(k);
        public static bool Down(Buttons b) => padNow.IsButtonDown(b);
        public static bool Pressed(Keys k) => keysNow.IsKeyDown(k) && !keysBefore.IsKeyDown(k);
        public static bool Pressed(Buttons b) => padNow.IsButtonDown(b) && !padBefore.IsButtonDown(b);
        public static bool Released(Keys k) => !keysNow.IsKeyDown(k) && keysBefore.IsKeyDown(k);
        public static bool Released(Buttons b) => !padNow.IsButtonDown(b) && padBefore.IsButtonDown(b);

        // a movement direction held on the keyboard (WASD / arrows) or gamepad (D-pad / left stick)
        public static bool Held(Dir d) => d switch
        {
            Dir.UP => Down(Keys.W) || Down(Keys.Up) || Down(Buttons.DPadUp) || Down(Buttons.LeftThumbstickUp),
            Dir.DOWN => Down(Keys.S) || Down(Keys.Down) || Down(Buttons.DPadDown) || Down(Buttons.LeftThumbstickDown),
            Dir.LEFT => Down(Keys.A) || Down(Keys.Left) || Down(Buttons.DPadLeft) || Down(Buttons.LeftThumbstickLeft),
            _ => Down(Keys.D) || Down(Keys.Right) || Down(Buttons.DPadRight) || Down(Buttons.LeftThumbstickRight),
        };

        // menu navigation: arrows / WASD / D-pad / left stick
        public static bool MenuUp => Pressed(Keys.Up) || Pressed(Keys.W) || Pressed(Buttons.DPadUp) || Pressed(Buttons.LeftThumbstickUp);
        public static bool MenuDown => Pressed(Keys.Down) || Pressed(Keys.S) || Pressed(Buttons.DPadDown) || Pressed(Buttons.LeftThumbstickDown);
        public static bool MenuLeft => Pressed(Keys.Left) || Pressed(Keys.A) || Pressed(Buttons.DPadLeft) || Pressed(Buttons.LeftThumbstickLeft);
        public static bool MenuRight => Pressed(Keys.Right) || Pressed(Keys.D) || Pressed(Buttons.DPadRight) || Pressed(Buttons.LeftThumbstickRight);
        public static bool Confirm => Pressed(Keys.Enter) || Pressed(Buttons.A);
        public static bool Back => Pressed(Keys.Escape) || Pressed(Buttons.B);
    }
}
