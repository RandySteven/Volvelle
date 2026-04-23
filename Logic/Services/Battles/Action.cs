public class Action
{
    public IAttack Attack { get; } = new Attack();
    public IDefend Defend { get; } = new Defend();

    public Action Execute(ActionCommand command)
    {
        switch (command)
        {
            case ActionCommand.ATTACK:
                Attack.Attack();
                break;
            case ActionCommand.DEFEND:
                Defend.Defend();
                break;
        }
        return this;
    }
}