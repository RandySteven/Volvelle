using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using MonoGameLibrary.Graphics;
using MonoGameLibrary.Input;

namespace Volvelle;

public class PlayerHandler
{
    private const float Speed = 180f;

    private static readonly string[] IdleRegions =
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

    private static readonly string[] RunAnimations =
    {
        "run-south",
        "run-south-east",
        "run-east",
        "run-north-east",
        "run-north",
        "run-north-west",
        "run-west",
        "run-south-west"
    };

    private readonly InputManager _input;
    private readonly Animation[] _idle;
    private readonly Animation[] _run;
    private readonly AnimatedSprite _sprite;
    private int _facing;
    private int _runFrame;
    private float _runTime;

    public Vector2 Position { get; set; }

    public PlayerHandler(InputManager input, Vector2 position)
    {
        _input = input;
        Position = position;

        TextureAtlas atlas = TextureAtlas.FromFile(Core.Content, "images/mock_mc-definition.xml");
        _idle = new Animation[IdleRegions.Length];
        _run = new Animation[RunAnimations.Length];
        for (int i = 0; i < IdleRegions.Length; i++)
        {
            _idle[i] = new Animation(
                new List<TextureRegion> { atlas.GetRegion(IdleRegions[i]) },
                TimeSpan.FromMilliseconds(200));
            _run[i] = atlas.GetAnimation(RunAnimations[i]);
            _run[i].Delay = TimeSpan.FromMilliseconds(70);
        }

        // The south row repeats one standing pose and includes a back-facing cell.
        // These two stride poses are the walk.
        _run[0] = new Animation(
            new List<TextureRegion>
            {
                atlas.GetRegion("run_south_1"),
                atlas.GetRegion("run_south_0"),
                atlas.GetRegion("run_south_7"),
                atlas.GetRegion("run_south_0")
            },
            TimeSpan.FromMilliseconds(110));

        _sprite = new AnimatedSprite(_idle[0])
        {
            Scale = new Vector2(0.75f, 0.75f)
        };
        _sprite.CenterOrigin();
    }

    public void Update(GameTime gameTime)
    {
        Vector2 move = ReadMove();
        bool moving = move != Vector2.Zero;
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (moving)
        {
            _facing = FacingIndex(move.X, move.Y);
            Position += move * Speed * dt;

            Animation run = _run[_facing];
            float frameSeconds = (float)run.Delay.TotalSeconds;
            _runTime += dt;
            while (_runTime >= frameSeconds)
            {
                _runTime -= frameSeconds;
                _runFrame = (_runFrame + 1) % run.Frames.Count;
            }

            _sprite.Region = run.Frames[_runFrame];
            return;
        }

        _runTime = 0f;
        _sprite.Region = _idle[_facing].Frames[0];
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        _sprite.Draw(spriteBatch, Position);
    }

    private Vector2 ReadMove()
    {
        var keyboard = _input.Keyboard;
        float x = 0f;
        float y = 0f;

        if (keyboard.IsKeyDown(Keys.Left) || keyboard.IsKeyDown(Keys.A))
        {
            x -= 1f;
        }

        if (keyboard.IsKeyDown(Keys.Right) || keyboard.IsKeyDown(Keys.D))
        {
            x += 1f;
        }

        if (keyboard.IsKeyDown(Keys.Up) || keyboard.IsKeyDown(Keys.W))
        {
            y -= 1f;
        }

        if (keyboard.IsKeyDown(Keys.Down) || keyboard.IsKeyDown(Keys.S))
        {
            y += 1f;
        }

        if (x != 0f && y != 0f)
        {
            float diagonal = 1f / MathF.Sqrt(2f);
            x *= diagonal;
            y *= diagonal;
        }

        return new Vector2(x, y);
    }

    private static int FacingIndex(float x, float y)
    {
        int sx = Math.Sign(x);
        int sy = Math.Sign(y);
        if (sx == 0 && sy > 0)
        {
            return 0;
        }

        if (sx > 0 && sy > 0)
        {
            return 1;
        }

        if (sx > 0 && sy == 0)
        {
            return 2;
        }

        if (sx > 0 && sy < 0)
        {
            return 3;
        }

        if (sx == 0 && sy < 0)
        {
            return 4;
        }

        if (sx < 0 && sy < 0)
        {
            return 5;
        }

        if (sx < 0 && sy == 0)
        {
            return 6;
        }

        return 7;
    }
}
