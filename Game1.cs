using MonoGameLibrary;
using Volvelle.Scenes;

namespace Volvelle;

public class Game1 : Core
{
    public Game1() : base("Volvelle", 1280, 720, false)
    {
    }

    protected override void Initialize()
    {
        base.Initialize();
        ChangeScene(new MainMenu());
    }
}
