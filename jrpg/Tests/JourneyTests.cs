using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

// Build with the platform-neutral scripts. All navigation goes through live UI hit boxes.
public sealed partial class Chronicle
{
    sealed class Recorder : ArtCanvas
    {
        public readonly HashSet<string> Images=new HashSet<string>();
        public override void Text(string v,float x,float y,float w,float h,int size,string color,int align,bool bold,bool serif) {}
        public override void Rect(float x,float y,float w,float h,string color) {}
        public override void Line(float x,float y,float x2,float y2,float width,string color) {}
        public override void Image(string name,float x,float y,float w,float h) { Images.Add(name); }
    }
    readonly Recorder screen = new Recorder();
    void Check(bool valid,string issue) {
        if(!valid) throw new Exception("Step "+chapter+" ("+view+"): "+issue);
    }
    void Input(int index) {
        Draw(screen);
        Check(index<buttons.Count,"no UI item "+index);
        var r=buttons[index];
        Click(r.X+r.W/2,r.Y+r.H/2);
        Tick(.9f);
    }
    void Fight() {
        Check(view==View.Fight && battle.Party.Length==4,"battle start");
        int before=battle.Turn;
        for(int i=0;i<3;i++) Key("d");
        Check(battle.Difficulty==difficulty && battle.Turn==before,"difficulty changes");
        for(int turn=0;turn<120 && view==View.Fight;turn++) {
            if(beat==null && battle.Turn<4) {
                var options=battle.Options;
                int pick=options.FindIndex(s=>s.Kind=="quartet");
                if(pick<0) pick=options.FindIndex(s=>s.Name=="힘껏 치기");
                if(pick>=0 && options[pick].Mp<=battle.Party[battle.Turn].Mp) {
                    Input(1);
                    Input(options.Skip(1).Take(pick-1).Count(s=>!Jobs.IsMagic(s)));
                } else Input(0);
            }
            Draw(screen);
            Tick(2);
        }
        Check(view==View.Won,"fight must end in victory");
        Input(0);
    }
    void Journey(int mode) {
        while(difficulty!=mode) Key("d");
        Input(0);
        Check(recruit==3 && chapter==0 && File.Exists(path),"first save");
        Input(0);
        Check(view==View.Harbor,"harbor entry");
        Key("left"); Key("up"); Tick(3); Release("left"); Release("up"); Tick(.1f);
        Check(footX==100 && footY==430,"walk bounds");
        Draw(screen); Click(240,382); Tick(4);
        Check(view==View.Harbor && chapter==0,"signal required");
        Draw(screen); Click(620,382); Tick(4);
        Key("ok"); Key("i");
        Check(view==View.Bag && bag.Data=="2,1,1","loot once and open bag");
        Key("back"); Key("back"); Input(0);
        Check(view==View.Harbor && footX==620 && footY==484 && supplyTaken,"dock checkpoint");
        Key("ok");
        Check(bag.Data=="2,1,1","no repeated loot after load");
        foreach(int x in new[]{1040,240}) { Draw(screen); Click(x,382); Tick(4); }
        Check(view==View.Harbor && room==6,"tower interior");
        Draw(screen); Click(1040,382); Tick(4);
        Check(view==View.Story && chapter==1 && signalFound && supplyTaken,"harbor investigation");
        for(int i=0;i<3;i++) Input(0);
        if(mode==0) {
            int actor=battle.Turn;
            Input(3); Input(0); Key("back");
            Check(selectedItem<0 && menu==CommandMenu.Items,"cancel item target");
            Input(0); Input(1);
            Check(bag.Count(0)==2 && battle.Turn==actor,"no waste at full health");
            battle.Party[1].Hp-=20;
            Input(1);
            Check(bag.Count(0)==1 && battle.Turn!=actor,"one potion and one action");
            var checkpoint=new Chronicle(path,k=>{});
            checkpoint.Input(0);
            Check(checkpoint.view==View.Story && checkpoint.chapter==3 && checkpoint.bag.Count(0)==1,
                "consumption persists at battle checkpoint");
        }
        Fight();
        Check(chapter==4,"gate choice");
        Input(0); Check(chapter==5,"ruined present");
        Input(0); Check(chapter==4,"revisit gate");
        Input(1); Check(chapter==6,"restored present");
        for(int i=0;i<4;i++) Input(0);
        Fight();
        Input(0);
        Check(chapter==11 && recruit==6,"airship");
        for(int leg=0;leg<5;leg++) {
            Check(view==View.Atlas,"map");
            Input(leg);
            Input(5+new[]{0,1,3,2,4}[leg]);
            if(leg==4) {
                Check(recruit==8,"eight heroes");
                for(int i=0;i<8;i++) {
                    Input(RelicPort[i]); Input(5+RelicEra[i]); Input(10);
                    Check(view==View.Visit,"land");
                    Input(0); Input(0);
                    Check(cast[i].Equipped,"equipment "+i);
                    Input(1);
                }
                if(leg==0) {
                    Input(8); Input(10);
                    Check(view==View.Visit,"present day Miren");
                    Input(5);
                    Check(view==View.Harbor && supplyTaken && signalFound,"revisit");
                    Key("back"); Input(1); Input(5);
                }
                Input(4); Input(9);
                Input(13); Check(view==View.Crew,"crew");
                Input(9); Input(5);
                Check(line[0]==4,"swap to Bas");
                Input(9); Input(1);
                Check(line[0]==0,"restore Ian");
                Input(11);
                Check(cast[0].JobId=="knight","change job");
                Input(0);
                Input(11); Fight();
                Check(view==View.Atlas && cast[0].Mastered.Contains("knight"),"practice victory");
                var restored=new Chronicle(path,k=>{});
                restored.Input(0);
                Check(restored.view==View.Atlas && restored.chapter==chapter && restored.era==era &&
                    restored.port==port && restored.difficulty==mode && restored.cast.All(h=>h.Equipped) &&
                    restored.cast[0].JobId=="knight" && restored.cast[0].Mastered.Contains("knight"),"save restore");
            }
            Input(12);
            Check(view==View.Story,"reach target");
            Input(0);
        }
        Input(0); Fight();
        while(view==View.Story && chapter<Story.Length) Input(0);
        Check(view==View.End && screen.Images.Count==7,"ending and backgrounds");
        Input(0); Check(view==View.Atlas && chapter==19,"postgame");
    }
    public static void Main() {
        for(int mode=0;mode<3;mode++) {
            string file=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N")+".sav");
            try {
                var game=new Chronicle(file,s=>{});
                game.Journey(mode);
                Console.WriteLine("PASS mode "+mode+" title to ending, branches, travels, all relics, jobs, save and postgame");
            } finally {if(File.Exists(file)) File.Delete(file);}
        }
    }
}
