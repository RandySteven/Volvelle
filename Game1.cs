using MonoGameLibrary;
using Volvelle.Scenes;
using Volvelle.UI;

namespace Volvelle;

public class Game1 : Core
{
    public Game1() : base("Volvelle", 1280, 720, false)
    {
    }

    protected override void Initialize()
    {
        base.Initialize();
        UiTheme.RegisterFont();
        ChangeScene(new MainMenu());
    }
}
