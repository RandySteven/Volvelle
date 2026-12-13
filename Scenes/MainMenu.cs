using Microsoft.Xna.Framework;
using MonoGameLibrary;
using MonoGameLibrary.Scenes;
using Volvelle.UI.MainMenu;

namespace Volvelle.Scenes;

public class MainMenu : Scene
{
    private MainMenuUi _ui;

    public override void Initialize()
    {
        Core.ExitOnEscape = false;
        base.Initialize();

        _ui = new MainMenuUi();
        _ui.NewGameRequested += HandleNewGame;
        _ui.LoadGameRequested += HandleLoadGame;
        _ui.ExitRequested += HandleExit;
        _ui.Show();
    }

    public override void Update(GameTime gameTime)
    {
        if (Core.Input.Keyboard.WasKeyJustPressed(Microsoft.Xna.Framework.Input.Keys.Escape))
        {
            if (!_ui.HandleEscape())
            {
                Core.Instance.Exit();
            }
        }

        if (Core.Input.Keyboard.WasKeyJustPressed(Microsoft.Xna.Framework.Input.Keys.Up) ||
            Core.Input.Keyboard.WasKeyJustPressed(Microsoft.Xna.Framework.Input.Keys.Down))
        {
            // TODO: Handle up/down key presses
        }

        if (Core.Input.Keyboard.WasKeyJustPressed(Microsoft.Xna.Framework.Input.Keys.Enter) ||
            Core.Input.Keyboard.WasKeyJustPressed(Microsoft.Xna.Framework.Input.Keys.Space))
        {
            // invoke the selected item
        }

        base.Update(gameTime);
    }

    public override void Draw(GameTime gameTime)
    {
        Core.GraphicsDevice.Clear(MainMenuUi.ClearColor);
        base.Draw(gameTime);
    }

    private static void HandleNewGame()
    {
        Core.ChangeScene(new OpenWorld());
    }

    private static void HandleLoadGame()
    {
    }

    private static void HandleExit()
    {
        Core.Instance.Exit();
    }
}
