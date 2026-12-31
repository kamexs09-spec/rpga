using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

public sealed partial class Chronicle {
    sealed class Board : ArtCanvas {
        public override void Text(string s,float x,float y,float w,float h,int size,string color,int align,bool bold,bool serif) {}
        public override void Rect(float x,float y,float w,float h,string color) {}
        public override void Line(float x,float y,float x2,float y2,float width,string color) {}
        public override void Image(string name,float x,float y,float w,float h) {}
    }
    void Verify(bool condition,string why) { if(!condition) throw new Exception(why); }
    void VerifyRegion() {
        var screen=new Board();
        StartNew(); AdvanceStory();
        var old=File.ReadAllLines(path).Take(16).ToArray();
        old[0]="MIREN-5"; old[15]="5,11"; File.WriteAllLines(path,old);
        Load();
        Verify(view==View.Harbor && respawn[TimerIndex(1)]==11 && cast[0].Level==1,"v5");
        Reset(); Go(11);
        var timers=new HashSet<int>();
        var species=new HashSet<int>();
        for(int p=0;p<5;p++)
        for(int e=0;e<5;e++) {
            port=p; era=e; Switch(View.Visit); Draw(screen); Click(870,104);
            Verify(view==View.Harbor && room==Coast,"visit");
            for(int s=0;s<3;s++) {
                Verify(timers.Add(TimerIndex(s)),"timer");
                var ids=Encounter(s);
                Verify(ids.Length==ids.Distinct().Count(),"duplicate");
                foreach(var id in ids) species.Add(id);
            }
            Load(); Verify(view==View.Harbor && room==Coast && port==p && era==e,"field reload");
            Key("back"); Verify(view==(p==0?View.Harbor:View.Visit),"leave");
        }
        Verify(species.Count==6 && timers.Count==75,"roster");
        OpenField(); Draw(screen); Click(1100,350); Tick(8); Verify(view==View.Fight && battle.EnemyCount==3,"marker travel"); Load(); Draw(screen);
        Click(2260-Pan,460); Tick(1);
        Verify(battle.EnemyCount==3,"field group");
        Draw(screen); Key("tab"); Verify(battle.SelectedEnemy==1,"tab");
        Click(EnemyX(2),EnemyY(2)-40); Verify(battle.SelectedEnemy==2,"click");
        int money=gold;
        int xp=0;
        for(int i=0;i<3;i++) { int id=battle.IdAt(i); money+=Coins[id-3]; xp+=20+(id-3)*3; }
        for(int i=0;i<3;i++) {battle.EnemyHp=1; Act(0); Tick(1);}
        Verify(view==View.Won && cast[0].Experience==xp && gold==money && cast[0].Level>1 && cast[5].Experience==0,"reward");
        RareReward(0); Verify(cast[0].Equip(0,Hero.RareKey),"rare weapon");
        Save(); Load();
        Verify(view==View.Harbor && gold==money && cast[0].Experience==xp && cast[0].GearAt(0)==Hero.RareKey && respawn[TimerIndex(2)]>0,"saved gear");
        var corrupt=File.ReadAllLines(path); corrupt[16]="-1,0,0,0,0,0,0,0"; File.WriteAllLines(path,corrupt);
        Load(); Verify(view==View.Title,"reject malformed growth");
        Console.WriteLine("PASS 25 region/era pairs, 75 encounters, UI targeting, XP, rare gear, migration");
    }
    static void Main() {
        string file=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".sav");
        try {new Chronicle(file,s=>{}).VerifyRegion();}
        finally {if(File.Exists(file)) File.Delete(file);}
    }
}
