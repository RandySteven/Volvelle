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
    public override void Initialize()
    {
        Core.ExitOnEscape = false;
        base.Initialize();

        var title = new TextRuntime();
        title.Text = "New Game";
        title.Font = "Arial";
        title.FontSize = 36;
        title.Red = 255;
        title.Green = 255;
        title.Blue = 255;
        title.Anchor(Anchor.Center);
        title.Y = -24;
        title.AddToRoot();

        var hint = new TextRuntime();
        hint.Text = "Press Esc to return to the main menu";
        hint.Font = "Arial";
        hint.FontSize = 18;
        hint.Red = 255;
        hint.Green = 255;
        hint.Blue = 255;
        hint.Anchor(Anchor.Center);
        hint.Y = 24;
        hint.AddToRoot();

        var backButton = new Button();
        backButton.Text = "Back";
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
