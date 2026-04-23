using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace MonoGameLibrary.Input;

public sealed class InputManager
{
    public KeyboardInput Keyboard { get; } = new KeyboardInput();
    public GamePadInput GamePad { get; } = new GamePadInput();

    public void Update(GameTime _)
    {
        Keyboard.Update();
        GamePad.Update();
    }
}
public sealed class KeyboardInput {
    private KeyboardState _previousState;
    private KeyboardState _currentState;

    public void Update()
    {
        _previousState = _currentState;
        _currentState = Keyboard.GetState();
    }

    public bool IsKeyDown(Keys key)
    {
        return _currentState.IsKeyDown(key);
    }

    public bool IsKeyUp(Keys key)
    {
        return _currentState.IsKeyUp(key);
    }

    public bool WasKeyJustPressed(Keys key)
    {
        return _currentState.IsKeyDown(key) && !_previousState.IsKeyDown(key);
    }

    public bool WasKeyJustReleased(Keys key)
    {
        return !_currentState.IsKeyDown(key) && _previousState.IsKeyDown(key);
    }
}

public sealed class GamePadInput
{
    private GamePadState _previousState;
    private GamePadState _currentState;

    public void Update()
    {
        _previousState = _currentState;
        _currentState = GamePadState.Default;
    }

    public bool WasKeyJustPressed(Buttons buttons)
    {
        return _currentState.IsButtonDown(buttons) && !_previousState.IsButtonDown(buttons);
    }
}





