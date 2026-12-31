using System;
using System.Globalization;

// Save order is stable even when the display names change.
public sealed class Inventory
{
    public const int Health=0, Mana=1, Revive=2, Capacity=99;
    public static readonly string[] Names={"회복약","마나약","부활약"};
    public static readonly string[] Descriptions={
        "살아 있는 동료 한 명의 HP를 40 회복합니다.",
        "살아 있는 동료 한 명의 MP를 12 회복합니다.",
        "쓰러진 동료 한 명을 최대 HP의 30%로 살립니다."
    };
    readonly int[] amounts=new int[Names.Length];
    public string Data { get { return string.Join(",",amounts); } }
    public void Reset() { Array.Clear(amounts,0,amounts.Length); }
    public int Count(int id) { return (uint)id<amounts.Length ? amounts[id] : 0; }
    public bool RemoveOne(int id)
    {
        if(Count(id)==0) return false;
        amounts[id]--;
        return true;
    }
    public bool Add(int id,int amount)
    {
        if((uint)id>=amounts.Length || amount<=0 || amount>Capacity-amounts[id]) return false;
        amounts[id]+=amount;
        return true;
    }

    public void Load(string data)
    {
        if(data==null) throw new FormatException();
        var parts=data.Split(',');
        if(parts.Length!=amounts.Length) throw new FormatException();
        var values=new int[amounts.Length];
        for(int i=0;i<values.Length;i++)
            if(!int.TryParse(parts[i],NumberStyles.None,CultureInfo.InvariantCulture,out values[i]) ||
               values[i]>Capacity) throw new FormatException();
        values.CopyTo(amounts,0);
    }

    public int Recovery(int id,Hero hero)
    {
        if(Count(id)==0 || hero==null) return 0;
        var stats=hero.Stats;
        if(id==Revive) return hero.Hp<=0 ? Math.Max(1,stats.Hp*3/10) : 0;
        if(hero.Hp<=0) return 0;
        return id==Mana ? Math.Max(0,Math.Min(12,stats.Mp-hero.Mp))
                        : Math.Max(0,Math.Min(40,stats.Hp-hero.Hp));
    }

    public int Use(int id,Hero hero)
    {
        int amount=Recovery(id,hero);
        if(amount==0) return 0;
        if(id==Mana) hero.Mp+=amount;
        else if(id==Revive) hero.Hp=amount;
        else hero.Hp+=amount;
        amounts[id]--;
        return amount;
    }
}
