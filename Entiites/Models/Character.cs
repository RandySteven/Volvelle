using System;

public class Character
{
    public class PhysicalStat
    {
        private int _str;
        private int _spd;
        private int _end;
        private int _int;
        private int _crt;
        private int _luc;

        public int STR { get => _str; set => _str = value; }
        public int SPD { get => _spd; set => _spd = value; }
        public int END { get => _end; set => _end = value; }
        public int INT { get => _int; set => _int = value; }
        public int CRT { get => _crt; set => _crt = value; }
        public int LUC { get => _luc; set => _luc = value; }
    }

    public class AttributeStat
    {
        private int _atk;
        private int _def;
        private int _mgc;
    }

    private string _id;
    private string _name;
    private int _level;
    private string _class;
    private PhysicalStat _physicalStat;
    private AttributeStat _attributeStat;

    // Properties
    public string ID { get => _id; set => _id = value; }
    public string Name { get => _name; set => _name = value; }
    public int Level { get; set; }
    public string Class { get; set; }

    public Character.PhysicalStat PhysicalStats { get => _physicalStat; set => _physicalStat = value; }
    public AttributeStat Attributes { get; set; } = new AttributeStat();
}
