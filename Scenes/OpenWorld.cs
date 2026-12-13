using Gum.Forms.Controls;
using Gum.GueDeriving;
using Gum.Wireframe;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using MonoGameLibrary.Scenes;
using Volvelle.Scenes;

public class OpenWorld : Scene
{
    private readonly string _title;

    public OpenWorld(string playerName = null)
    {
        _title = string.IsNullOrWhiteSpace(playerName) ? "New Game" : playerName;
    }

    public override void Initialize()
    {
        Core.ExitOnEscape = false;
        base.Initialize();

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

        base.Update(gameTime);
    }

    public override void Draw(GameTime gameTime)
    {
        Core.GraphicsDevice.Clear(new Color(46, 74, 92));
        base.Draw(gameTime);
    }
}
