using System;
using System.Linq;

static class GrowthTests
{
    static void Check(bool pass,string reason)
    {
        if(!pass) throw new Exception(reason);
    }
    static void Invalid(Action action)
    {
        try { action(); }
        catch(FormatException) { return; }
        throw new Exception("Invalid save accepted");
    }
    static void Main()
    {
        for(int id=0;id<8;id++)
        {
            var h=new Hero(id);
            var baseline=h.Stats;
            Check(h.Level==1 && h.Experience==0 && h.NextExperience==40,"initial state");
            h.GainExperience(-1);
            h.GainExperience(39);
            Check(h.Level==1 && h.Experience==39,"threshold");
            h.GainExperience(1);
            Check(h.Level==2 && h.Stats.Hp==baseline.Hp+4 && h.Stats.Mp==baseline.Mp+1,"level bonus");
            h.GainExperience(360);
            Check(h.Level==6 && h.Experience==400 && h.Stats.Spd==baseline.Spd+1,"multiple levels");
            h.Change("mage"); h.Change("novice");
            Check(h.Level==6 && h.Stats.Atk==baseline.Atk+5 && h.Stats.Mag==baseline.Mag+5,"job switch");
            Check(h.WeaponElement==0 && h.WardElement==0 && h.LifeSteal==0,"initial gear");
            Check(h.Equip(0,2) && h.WeaponElement==1,"fire");
            Check(h.TradeGear(1,false) && h.Equip(1,Hero.MarketKey) && h.WardElement==2,"water");
            for(int i=0;i<4;i++)
            {
                Check(!h.Equip(i,Hero.RareKey),"unowned item");
                Check(h.GrantRare(i) && !h.GrantRare(i),"personal ownership");
                Check(h.Equip(i,Hero.RareKey),"equip");
            }
            Check(h.WardElement==3 && h.WeaponElement==3 && h.LifeSteal==10,"rare attributes");
            Check(h.Equip(4,Hero.RareKey) && h.GearAt(3)==0 && !h.GrantRare(4),"shared accessory");
            var loaded=new Hero(id);
            var slots=h.GearData.Split(',').Select(int.Parse).ToArray();
            Invalid(()=>loaded.RestoreGear(false,slots));
            loaded.RestoreGrowth(h.Experience,h.RareMask);
            loaded.RestoreGear(false,slots);
            Check(loaded.Level==h.Level && loaded.Stats.Equals(h.Stats) && loaded.LifeSteal==10,"restore");
            Check(loaded.Equip(4,0) && loaded.LifeSteal==0,"remove");
            Invalid(()=>loaded.RestoreGrowth(-1,1));
            Invalid(()=>loaded.RestoreGrowth(100,16));
            Invalid(()=>loaded.RestoreGrowth(int.MaxValue,0));
            Check(loaded.Level==6 && loaded.RareMask==15,"atomic restore");
            loaded.GainExperience(int.MaxValue);
            loaded.GainExperience(100);
            Check(loaded.Level==Hero.MaxLevel && loaded.NextExperience==loaded.Experience,"cap");
        }
        Console.WriteLine("PASS XP thresholds, level cap, all eight heroes, gear grades, elements, rare ownership and restore");
    }
}
