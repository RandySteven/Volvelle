using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using MonoGameLibrary.Graphics;
using MonoGameLibrary.Scenes;
using KeyboardInput = MonoGameLibrary.Input.KeyboardInput;
using Volvelle.Scenes;
using Volvelle.UI.MainMenu;

public class InputName : Scene
{
    private const float RepeatDelay = 0.32f;
    private const float RepeatRate = 0.05f;
    private static readonly string[] IdleDirections =
    {
        "idle_south",
        "idle_south_east",
        "idle_east",
        "idle_north_east",
        "idle_north",
        "idle_north_west",
        "idle_west",
        "idle_south_west"
    };

    private InputNameUi _ui;
    private AnimatedSprite _idle;
    private Keys _heldDirection = Keys.None;
    private int _heldX;
    private int _heldY;
    private float _holdTime;
    private bool _repeating;

    public override void Initialize()
    {
        Core.ExitOnEscape = false;
        base.Initialize();

        _ui = new InputNameUi();
        _ui.NameConfirmed += HandleNameConfirmed;
        _ui.Cancelled += HandleCancelled;
        _ui.Show();
        Core.SetDrawAfterUi(DrawIdle);
    }

    public override void LoadContent()
    {
        TextureAtlas atlas = TextureAtlas.FromFile(Content, "images/mock_mc-definition.xml");
        var frames = new List<TextureRegion>(IdleDirections.Length);
        foreach (string direction in IdleDirections)
        {
            frames.Add(atlas.GetRegion(direction));
        }

        _idle = new AnimatedSprite(new Animation(frames, TimeSpan.FromMilliseconds(500)))
        {
            Scale = new Vector2(0.75f, 0.75f)
        };
        _idle.CenterOrigin();
    }

    public override void Update(GameTime gameTime)
    {
        var keyboard = Core.Input.Keyboard;
        if (keyboard.WasKeyJustPressed(Keys.Escape))
        {
            _ui.Cancel();
        }
        else
        {
            if (keyboard.WasKeyJustPressed(Keys.Back))
            {
                _ui.Delete();
            }

            UpdateCursor(keyboard, (float)gameTime.ElapsedGameTime.TotalSeconds);
        }

        _ui.Update(gameTime);
        _idle.Update(gameTime);
        base.Update(gameTime);
    }

    public override void Draw(GameTime gameTime)
    {
        Core.GraphicsDevice.Clear(InputNameUi.ClearColor);
        base.Draw(gameTime);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Core.SetDrawAfterUi(null);
        }

        base.Dispose(disposing);
    }

    private void DrawIdle(GameTime gameTime)
    {
        Viewport viewport = Core.GraphicsDevice.Viewport;
        float centerY = viewport.Height * 0.5f;
        float circleTop = centerY - 304f;
        var position = new Vector2(
            viewport.Width * 0.5f,
            circleTop + 8f + _idle.Height * 0.5f);

        Core.SpriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _idle.Draw(Core.SpriteBatch, position);
        Core.SpriteBatch.End();
    }

    private void UpdateCursor(KeyboardInput keyboard, float dt)
    {
        if (TakeDirection(keyboard, Keys.Left, -1, 0) ||
            TakeDirection(keyboard, Keys.Right, 1, 0) ||
            TakeDirection(keyboard, Keys.Up, 0, -1) ||
            TakeDirection(keyboard, Keys.Down, 0, 1))
        {
            return;
        }

        if (_heldDirection != Keys.None && keyboard.IsKeyDown(_heldDirection))
        {
            _holdTime += dt;
            float wait = _repeating ? RepeatRate : RepeatDelay;
            if (_holdTime >= wait)
            {
                _holdTime = 0f;
                _repeating = true;
                _ui.Move(_heldX, _heldY);
            }

            return;
        }

        _heldDirection = Keys.None;
        _holdTime = 0f;
        _repeating = false;
    }

    private bool TakeDirection(KeyboardInput keyboard, Keys key, int x, int y)
    {
        if (!keyboard.WasKeyJustPressed(key))
        {
            return false;
        }

        _heldDirection = key;
        _heldX = x;
        _heldY = y;
        _holdTime = 0f;
        _repeating = false;
        _ui.Move(x, y);
        return true;
    }

    private static void HandleNameConfirmed(string name)
    {
        Core.ChangeScene(new OpenWorld(name));
    }

    private static void HandleCancelled()
    {
        Core.ChangeScene(new MainMenu());
    }
}
