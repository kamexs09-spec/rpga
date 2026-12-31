using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

public sealed partial class Chronicle
{
    sealed class Canvas : ArtCanvas {
        public override void Text(string s,float x,float y,float w,float h,int size,string color,int align,bool bold,bool serif) {}
        public override void Rect(float x,float y,float w,float h,string color) {}
        public override void Line(float x,float y,float x2,float y2,float width,string color) {}
        public override void Image(string name,float x,float y,float w,float h) {}
    }
    readonly Canvas screen=new Canvas();
    void Expect(bool valid,string why) {
        if(!valid) throw new Exception(why+" in "+room+" "+view);
    }
    void Hit(string key) { Draw(screen); Key(key); }
    void Reach(int x) { Draw(screen); Click(x-Pan,375); Tick(4); }
    void TestTown() {
        StartNew(); AdvanceStory();
        var legacy=File.ReadAllLines(path).Take(13).ToArray();
        legacy[0]="MIREN-3"; File.WriteAllLines(path,legacy); Load();
        Expect(view==View.Harbor && gold==150 && room==0,"legacy save");
        Hit("2"); Reach(1040); Reach(620);
        Expect(view==View.Talk && room==4,"home");
        Hit("back"); Expect(errand==0,"decline");
        Reach(620); Hit("ok"); Hit("3"); Reach(1040);
        Load();
        Expect(errand==2 && room==5 && gold==150,"fetch and reload");
        Hit("2"); Reach(1040); Reach(620); Hit("ok");
        Reach(620); Hit("ok");
        Expect(errand==3 && gold==230,"single payment");
        Hit("back"); Reach(240); Reach(1040);
        Expect(tideNote==1 && room==2,"tide note");
        Hit("4"); Reach(1040); Reach(240); Reach(240);
        Expect(tideNote==2 && room==6,"tower");
        Hit("2"); Reach(240); Reach(620); Hit("ok"); Load();
        Expect(tideNote==3 && room==2 && gold==290 && errand==3,"both quests saved");
        Reach(620); Hit("ok"); Expect(gold==290,"no repeated reward");
        Hit("2"); Reach(620); Reach(620); Hit("ok");
        Expect(view==View.Market && room==3,"merchant");
        Expect(Trade(0,false) && Trade(3,false),"buy");
        WearMarket(0); Load();
        Expect(view==View.Harbor && room==3 && gold==202 && bag.Count(0)==1 &&
            cast[0].GearAt(0)==Hero.MarketKey,"shop and gear persisted");
        Reset(); Go(11); port=0;
        var lines=new HashSet<string>();
        for(era=0;era<5;era++) {
            Switch(View.Visit); EnterHarbor(); Hit("2"); Reach(240); Reach(620);
            Expect(view==View.Talk && lines.Add(ResidentLine(2)),"era dialogue");
            Load(); Expect(view==View.Harbor && room==2,"revisit save");
            Hit("back"); Hit("back"); Hit("back");
            Expect(view==View.Visit,"exit port");
        }
        var broken=File.ReadAllLines(path); broken[14]="7,0,0"; File.WriteAllLines(path,broken); Load();
        Expect(view==View.Title,"invalid room");
        Console.WriteLine("PASS town, two quests, five eras, shop, migration and checkpoint");
    }
    static void Main() {
        string file=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".sav");
        try { new Chronicle(file,s=>{}).TestTown(); }
        finally { if(File.Exists(file)) File.Delete(file); }
    }
}
