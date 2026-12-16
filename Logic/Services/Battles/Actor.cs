namespace Volvelle.Logic.Services.Battles;

public class Actor
{
    public Character Executor { get; set; }
    public Character Target { get; set; }

    public Actor(Character executor, Character target)
    {
        Executor = executor;
        Target = target;
    }
}
