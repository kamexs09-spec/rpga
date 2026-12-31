using System;
using System.Linq;

static class SquadTests
{
    static Hero[] Party() { return Enumerable.Range(0,3).Select(n=>new Hero(n)).ToArray(); }
    static void Check(bool condition,string what) { if(!condition) throw new Exception(what); }
    static void Guard(Battle b) { while(b.Turn!=4 && !b.Lost && !b.Won) b.Act(b.Options.Count-1); }
    static void Main()
    {
        foreach(var invalid in new[]{new int[0],new[]{4},new[]{3,1},new[]{3,9},new[]{3,4,5,6}}) {
            try { new Battle(Party(),3,pack:invalid); throw new Exception("invalid pack"); }
            catch(ArgumentException) {}
        }
        var battle=new Battle(Party(),3,pack:new[]{3,4,5});
        Check(!battle.SelectEnemy(-1) && !battle.SelectEnemy(3) && battle.SelectEnemy(1),"select");
        battle.EnemyHp=1;
        var hit=battle.Act(0);
        Check(hit.Foe==1 && hit.Amount==1 && battle.HpAt(1)==0 && !battle.Won &&
              battle.SelectedEnemy==0 && !battle.SelectEnemy(1),"kill and retarget");
        Guard(battle);
        Check(!battle.SelectEnemy(2) && battle.Act(0).Foe==0 && battle.Turn==4 &&
              battle.Act(0).Foe==2 && battle.Round==2,"living actors only");
        battle.EnemyHp=1;
        battle.Act(0);
        Check(battle.SelectedEnemy==2,"last survivor");
        battle.EnemyHp=1;
        Check(battle.Act(0).Foe==2 && battle.Won && !battle.SelectEnemy(2),"win");

        var team=Party();
        foreach(var hero in team) {
            hero.Change("mage"); hero.Train(Jobs.Threshold);
            hero.Change("thief"); hero.Train(Jobs.Threshold);
            hero.Change("illusionist"); hero.Recover();
        }
        battle=new Battle(team,6,pack:new[]{6,7,8});
        battle.SelectEnemy(2);
        battle.EnemyHp=1;
        var area=battle.Act(battle.Options.FindIndex(skill=>skill.Kind=="all"));
        Check(area.Hits.Length==3 && area.Hits.All(n=>n>0) && area.Amount==area.Hits.Sum() &&
              area.Foe==2 && area.Hits[2]==1 && !battle.Won,"area hit accounting");
        var second=battle.Act(battle.Options.FindIndex(skill=>skill.Kind=="all"));
        Check(second.Hits[2]==0,"no hit on defeated enemy");

        team=Party();
        team[0].GrantRare(0); team[0].Equip(0,Hero.RareKey);
        team[0].GrantRare(3); team[0].Equip(3,Hero.RareKey);
        team[0].Hp=1;
        battle=new Battle(team,3,pack:new[]{3,3});
        var attack=battle.Act(0);
        Check(attack.Amount==(int)Math.Round(team[0].Stats.Atk*1.25f)-5 &&
              team[0].Hp==1+attack.Amount/10,"elemental advantage and lifesteal");
        battle.SelectEnemy(1);
        battle.Act(1);
        Guard(battle);
        Check(battle.Act(0).Amount>0 && battle.Act(0).Amount==0,"delay affects one enemy");

        team=Party();
        team[0].TradeGear(1,false); team[0].Equip(1,Hero.MarketKey);
        battle=new Battle(team,3);
        battle.Act(0); Guard(battle);
        Check(battle.Act(0).Amount==(int)Math.Round((25-team[0].Stats.Def)*.8f),"ward");
        Console.WriteLine("PASS squad targeting, action queue, area magic, element, ward, lifesteal, delay");
    }
}
