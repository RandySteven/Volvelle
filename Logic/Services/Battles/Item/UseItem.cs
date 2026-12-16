public class UseItem : IUseItem
{
    private readonly Character _executor;
    private readonly Character _target;

    public UseItem(Character executor, Character target)
    {
        _executor = executor;
        _target = target;
    }

    public void Use()
    {
        throw new System.NotImplementedException();
    }
}