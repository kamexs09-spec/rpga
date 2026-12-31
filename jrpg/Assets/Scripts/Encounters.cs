using System;
using System.Linq;

public sealed partial class Chronicle {
    static readonly string[] FieldNames={"해안길","외성","성벽길","바람언덕","시간 회랑"};
    static readonly string[] ElementLabel={"무","불","물","번개"};
    static readonly int[] LocalFoe={3,7,6,4,8}, EraFoe={5,6,7,3,8};
    static readonly int[] PrizeItem={0,1,0,1,0,2};
    string xpReport="";
    int fieldSpot;
    int TimerIndex(int spot) { return (port*5+(TownEra+2)%5)*3+spot; }
    int[] Encounter(int spot) {
        int local=LocalFoe[port], period=EraFoe[TownEra];
        int partner=period==local ? (local==3?4:3) : period;
        if(spot==0) return new[]{local};
        if(spot==1) return port==0 && TownEra==3?new[]{4}:new[]{period,period==local?partner:local};
        int third=3+(port*2+TownEra+1)%6;
        while(third==local || third==partner) third=3+(third-2)%6;
        return new[]{local,partner,third};
    }
    string MonsterLabel(int spot) {
        var pack=Encounter(spot);
        return Monsters.Name(pack[0])+(pack.Length>1?" 외 "+(pack.Length-1):"");
    }
    void OpenField() {
        inHarbor=true; ChangeRoom(Coast);
    }
    void FightGroup(int spot) {
        fieldSpot=spot;
        var pack=Encounter(spot);
        StartBattle(pack[0],false,pack);
    }
    void AwardExperience(int amount) {
        string levels="";
        foreach(var h in battle.Party) {
            int before=h.Level;
            h.GainExperience(amount);
            if(h.Level>before) levels+="  "+h.Name+" Lv."+h.Level;
        }
        xpReport="출전 동료  +"+amount+" EXP"+(levels==""?"":"   ·   레벨 상승"+levels);
    }
    string RareReward(int start) {
        int size=battle.Party.Length*4;
        for(int i=0;i<size;i++) {
            int n=(i+start)%size;
            Hero h=battle.Party[n/4];
            if(h.GrantRare(n%4)) return "희귀 장비   ·   "+h.Name+"  "+h.GearName(n%4,Hero.RareKey);
        }
        return "";
    }
    void CollectFieldRewards() {
        respawn[TimerIndex(fieldSpot)]=RespawnSeconds;
        int coins=0, xp=0;
        string drops="";
        for(int i=0;i<battle.EnemyCount;i++) {
            int n=battle.IdAt(i)-3;
            coins+=Coins[n]; xp+=20+n*3;
            int item=PrizeItem[n];
            if(loot.Next(100)<DropChance[n])
                drops+="   "+Inventory.Names[item]+(bag.Add(item,1)?" ×1":" (한도)");
        }
        coins=Math.Min(GoldLimit-gold,coins);
        gold+=coins;
        AwardExperience(xp);
        foreach(var h in battle.Party) h.Train(1);
        fieldReward="+"+coins+" G   ·   직업 숙련 +1"+drops;
        if(loot.Next(100)<battle.EnemyCount*8) {
            string reward=RareReward(loot.Next(battle.Party.Length*4));
            if(reward!="") fieldReward+="\n"+reward;
        }
    }
    bool DebugGroup(string key) {
        if(key=="debug-growth") {
            cast[0].GainExperience(180);
            for(int slot=0;slot<4;slot++) cast[0].GrantRare(slot);
            cast[0].Equip(3,Hero.RareKey);
            CrewMenu(); showGear=true; gearSlot=3; return true;
        }
        if(key!="debug-squad" && key!="debug-region" && key!="debug-levelup") return false;
        port=1; era=0; OpenField(); footX=2050; cameraX=CameraGoal();
        if(key=="debug-region") return true;
        FightGroup(2);
        if(key=="debug-levelup") {
            for(int i=0;i<3;i++) { battle.EnemyHp=1; Act(0); Tick(1); }
        }
        return true;
    }
}
