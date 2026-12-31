using System;

// Stable field enemy IDs. IDs 0-2 are reserved for story encounters.
public static class Monsters
{
    static readonly string[] Names={"파도게","안개해파리","잿불송곳니","뇌광 정령","물결 갑주병","소각 기병"};
    static readonly int[] Health={116,138,104,110,146,150};
    static readonly int[] Elements={2,3,1,3,2,1};
    static int Index(int id)
    {
        if(id<3 || id>8) throw new ArgumentOutOfRangeException(nameof(id));
        return id-3;
    }
    public static string Name(int id) { return Names[Index(id)]; }
    public static int Hp(int id) { return Health[Index(id)]; }
    public static int Element(int id) { return Elements[Index(id)]; }
}
