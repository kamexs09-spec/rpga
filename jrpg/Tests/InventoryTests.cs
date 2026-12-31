using System;

static class InventoryTests
{
    static void Check(bool condition,string issue)
    {
        if(!condition) throw new Exception(issue);
    }

    static void Main()
    {
        var bag=new Inventory();
        Check(!bag.Add(-1,1) && !bag.Add(3,1) && !bag.Add(0,-1),"invalid additions");
        Check(bag.Add(0,99) && !bag.Add(0,int.MaxValue) && bag.Count(0)==99,"stack cap");
        bag.Reset();
        Check(bag.Data=="0,0,0","reset");
        bag.Load("2,2,1");
        foreach(string data in new[]{"2,3","2,2,1,1","1,1,-1","4,a,0","7,0,100",null}) {
            try { bag.Load(data); throw new Exception("invalid save"); }
            catch(FormatException) { Check(bag.Data=="2,2,1","atomic load"); }
        }
        var team=new[]{new Hero(0),new Hero(1),new Hero(2),new Hero(3)};
        var fight=new Battle(team,0);
        int first=fight.Turn;
        team[3].Hp=0;
        Check(fight.UseItem(bag,0,0)==null && fight.UseItem(bag,1,1)==null,"full allies");
        Check(fight.UseItem(bag,0,3)==null && fight.UseItem(bag,1,3)==null,"fallen ally");
        Check(fight.UseItem(bag,2,1)==null && fight.UseItem(bag,0,-1)==null &&
              fight.UseItem(bag,2,4)==null && fight.UseItem(bag,99,0)==null,"invalid use");
        Check(fight.Turn==first && bag.Data=="2,2,1","invalid action must be free");
        team[0].Hp-=60;
        var heal=fight.UseItem(bag,0,0);
        Check(heal.Actor==first && heal.Target==0 && heal.Amount==-40 &&
              fight.Turn!=first && team[0].Hp==team[0].Stats.Hp-20,"heal and advance");
        team[2].Mp-=5;
        Check(fight.UseItem(bag,1,2).Amount==-5 && team[2].Mp==team[2].Stats.Mp,"mana cap");
        Check(fight.UseItem(bag,2,3).Amount==-team[3].Stats.Hp*3/10 &&
              team[3].Hp==team[3].Stats.Hp*3/10 && fight.Turn==3,"revive before ally turn");
        Check(bag.Data=="1,1,0" && fight.UseItem(bag,2,3)==null,"consumption");
        Check(fight.UseItem(bag,0,0).Amount==-20 && fight.Turn==4,"hp cap");
        team[1].Mp=0;
        Check(fight.UseItem(bag,1,1)==null && bag.Count(1)==1,"enemy turn");
        fight.Act(0);
        Check(fight.UseItem(bag,1,1).Amount==-12 && team[1].Mp==12 && bag.Data=="0,0,0","mana recovery");
        Check(fight.UseItem(bag,1,1)==null && team[1].Mp==12,"no stock");
        Console.WriteLine("PASS inventory quantities, serialization, target checks, turn cost, revive and recovery caps");
    }
}
