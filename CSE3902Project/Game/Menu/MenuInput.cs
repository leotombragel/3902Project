using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace CSE3902Project.Game.Menu;

/// Remembers last frame's keyboard and mouse so every menu can tell when something was just pressed.
/// Game1 calls Update() once per frame, so it doesn't matter which menu is on top.
public static class MenuInput
{
    private static KeyboardState _keys;
    private static KeyboardState _oldKeys;
    private static MouseState _mouse;
    private static MouseState _oldMouse;

    public static Point MousePosition => _mouse.Position;

    public static bool MouseMoved => _mouse.Position != _oldMouse.Position;

    public static bool LeftClicked =>
        _mouse.LeftButton == ButtonState.Pressed && _oldMouse.LeftButton == ButtonState.Released;

    public static void Update()
    {
        _oldKeys = _keys;
        _oldMouse = _mouse;
        _keys = Keyboard.GetState();
        _mouse = Mouse.GetState();
    }

    //true only on the frame the key went down
    public static bool WasPressed(Keys key)
    {
        return _keys.IsKeyDown(key) && _oldKeys.IsKeyUp(key);
    }
}
