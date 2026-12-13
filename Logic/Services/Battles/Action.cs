public class Action
{
    public IAttack Attack { get; } = new Attack();
    public IDefend Defend { get; } = new Defend();
    public IUseItem UseItem { get; } = new UseItem();
    public ISkill Skill { get; } = new Skill();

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