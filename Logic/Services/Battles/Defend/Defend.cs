public class Defend : IDefend
{
    private readonly Character _defender;

    public Defend(Character defender)
    {
        _defender = defender;
    }

    IDefend IDefend.Defend()
    {
        //TODO: calculate defender armor value
        int armorValue = CalculateArmorValue();

        //apply any effects
        //TODO: add any effects here
        _defender.PhysicalStats.END += armorValue;

        return this;
    }

    private int CalculateArmorValue()
    {
        return 0; // TODO: implement this
    }
}