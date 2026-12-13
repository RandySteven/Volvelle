using Gum.Forms.Controls;
using Gum.GueDeriving;
using Gum.Wireframe;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using MonoGameLibrary.Scenes;
using Volvelle;
using Volvelle.Scenes;

public class OpenWorld : Scene
{
    private readonly string _title;
    private PlayerHandler _player;

    public OpenWorld(string playerName = null)
    {
        _title = string.IsNullOrWhiteSpace(playerName) ? "New Game" : playerName;
    }

    public override void Initialize()
    {
        Core.ExitOnEscape = false;
        base.Initialize();

        var viewport = Core.GraphicsDevice.Viewport;
        _player = new PlayerHandler(
            Core.Input,
            new Vector2(viewport.Width * 0.5f, viewport.Height * 0.5f));

        var title = new TextRuntime
        {
            Text = _title,
            Font = "Arial",
            FontSize = 36,
            Red = 255,
            Green = 255,
            Blue = 255
        };
        title.Anchor(Anchor.Center);
        title.Y = -24;
        title.AddToRoot();

        var hint = new TextRuntime
        {
            Text = "Press Esc to return to the main menu",
            Font = "Arial",
            FontSize = 18,
            Red = 255,
            Green = 255,
            Blue = 255
        };
        hint.Anchor(Anchor.Center);
        hint.Y = 24;
        hint.AddToRoot();

        var backButton = new Button
        {
            Text = "Back"
        };
        backButton.Anchor(Anchor.Bottom);
        backButton.Y = -24;
        backButton.Click += (_, _) => Core.ChangeScene(new MainMenu());
        backButton.AddToRoot();
        backButton.IsFocused = true;
    }

    public override void Update(GameTime gameTime)
    {
        if (Core.Input.Keyboard.WasKeyJustPressed(Keys.Escape))
        {
            Core.ChangeScene(new MainMenu());
        }

        _player.Update(gameTime);
        base.Update(gameTime);
    }

    public override void Draw(GameTime gameTime)
    {
        Core.GraphicsDevice.Clear(new Color(46, 74, 92));
        Core.SpriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _player.Draw(Core.SpriteBatch);
        Core.SpriteBatch.End();
        base.Draw(gameTime);
    }
}
