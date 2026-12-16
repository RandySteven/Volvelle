public class Skill : ISkill
{
    private readonly Character _executor;
    private readonly Character _target;

    public Skill(Character executor, Character target)
    {
        _executor = executor;
        _target = target;
    }

    public void Use()
    {
        //TODO: implement skill use

        //TODO: validate skill use

        //TODO: apply skill effects
    }
}