public class Attack : IAttack
{
    public Attack()
    {
    }

    IAttack IAttack.Attack()
    {
        return this;
    }
}