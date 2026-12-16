public class Attack : IAttack
{
    private readonly Character _attacker;
    private readonly Character _defender;

    public Attack(Character attacker, Character defender)
    {
        _attacker = attacker;
        _defender = defender;
    }

    IAttack IAttack.Attack()
    {
        //damage calculation
        int damage = CalculateDamage();

        //apply damage to defender
        _defender.PhysicalStats.END -= damage;

        //apply any other effects
        if (_defender.PhysicalStats.END <= 0)
        {
            _defender.PhysicalStats.END = 0;
        }

        return this;
    }

    private int CalculateDamage()
    {
        return _attacker.PhysicalStats.STR - _defender.PhysicalStats.END;
    }
}