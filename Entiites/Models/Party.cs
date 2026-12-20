namespace Volvelle.Entiites.Models;

public class Party
{
    public Character Character { get; set; }
    public bool IsSelected { get; set; }

    public Party(Character character)
    {
        Character = character;
        IsSelected = false;
    }
}
