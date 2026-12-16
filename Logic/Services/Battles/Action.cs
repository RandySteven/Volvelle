public class Action
{
    private readonly Character _executor;
    private readonly Character _target;

    public IAttack Attack => new Attack(_executor, _target);
    public IDefend Defend => new Defend(_target);
    public IUseItem UseItem => new UseItem(_executor, _target);
    public ISkill Skill => new Skill(_executor, _target);

    public Action(Character executor, Character target)
    {
        _executor = executor;
        _target = target;
    }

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
            case ActionCommand.USE_ITEM:
                UseItem.Use();
                break;
            case ActionCommand.SKILL:
                Skill.Use();
                break;
        }
        return this;
    }
}