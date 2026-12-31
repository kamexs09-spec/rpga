using System;
using System.Linq;

public sealed partial class Chronicle
{
    sealed class Screen : ArtCanvas
    {
        public override void Text(string s,float x,float y,float w,float h,int size,string color,int align,bool bold,bool serif) {}
        public override void Rect(float x,float y,float w,float h,string color) {}
        public override void Line(float x,float y,float x2,float y2,float width,string color) {}
        public override void Image(string name,float x,float y,float w,float h) {}
    }
    static void Require(bool ok,string issue) { if(!ok) throw new Exception(issue); }
    readonly Screen screen=new Screen();
    void Input(string key) { Draw(screen); Key(key); }
    void Verify() {
        Key("debug-battle");
        int first=battle.Turn;
        Input("6");
        Require(beat==null && battle.Turn==first && !battle.CanEscape,"mandatory escape");
        Input("2"); Draw(screen);
        Require(numberedCommands==5 && menu==CommandMenu.Techniques,"talent, physical and three links");
        Input("back"); Input("3"); Draw(screen);
        Require(numberedCommands==0 && menu==CommandMenu.Magic,"no novice spells");
        Input("back"); Input("4"); Draw(screen);
        Require(numberedCommands==0 && menu==CommandMenu.Items,"empty inventory");
        Input("back"); Input("5");
        Require(beat.Effect=="guard","guard");
        Tick(1); Input("1"); Require(beat.Actor!=first && beat.Effect=="slash","attack");
        Tick(1);
        Key("debug-magic"); Input("1");
        Require(beat.Amount>0 && beat.Text.Contains("낙뢰"),"spell cast");
        for(int id=0;id<8;id++) {
            var h=new Hero(id);
            h.Change("mage"); h.Train(2); h.Change("knight");
            Require(!Jobs.Skills(h.JobId,h.Mastered).Any(Jobs.IsMagic),"unlearned");
            h.Change("mage"); h.Train(1); h.Change("healer"); h.Train(3); h.Change("knight");
            Require(Jobs.Skills(h.JobId,h.Mastered).Count(Jobs.IsMagic)==2,"permanent spells");
            h.Change("mage");
            Require(Jobs.Skills(h.JobId,h.Mastered).Count(Jobs.IsMagic)==2,"no duplicates");
        }
        Switch(View.Atlas); StartBattle(0,true);
        Require(battle.CanEscape,"training");
        int rolls=0;
        battle=new Battle(battle.Party,0,false,()=>++rolls==1?.5:.499);
        Input("6"); Require(beat!=null && !battle.Escaped && !battle.CanEscape,"failed escape");
        Tick(1);
        int next=battle.Turn;
        Input("6"); Require(beat==null && rolls==1 && battle.Turn==next && next!=first,"party lock");
        while(battle.Turn!=4) battle.Act(0);
        Require(battle.TryEscape()==null,"enemy turn");
        battle.Act(0);
        Require(battle.Round==2 && battle.CanEscape,"unlock");
        int chapterBefore=chapter;
        Input("6"); Tick(1);
        Require(view==View.Atlas && chapterBefore==chapter && battle.Escaped && !battle.Won &&
            rolls==2 && battle.Act(0)==null && !battle.CanEscape,"exit without rewards");
        Console.WriteLine("PASS six commands, permanent magic, escape boundary and party lock");
    }
    static void Main() { new Chronicle(null,s=>{}).Verify(); }
}
