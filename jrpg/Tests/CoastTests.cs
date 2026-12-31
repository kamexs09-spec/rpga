using System;
using System.IO;
using System.Linq;

public sealed partial class Chronicle {
    sealed class Stage : ArtCanvas {
        public override void Text(string s,float x,float y,float w,float h,int size,string color,int align,bool bold,bool serif) {}
        public override void Rect(float x,float y,float w,float h,string color) {}
        public override void Line(float x,float y,float x2,float y2,float width,string color) {}
        public override void Image(string name,float x,float y,float w,float h) {}
    }
    readonly Stage stage=new Stage();
    void Verify(bool ok,string why) { if(!ok) throw new Exception(why+" "+view+" "+room+" "+footX+"/"+footY); }
    void Input(string key) { Draw(stage); Key(key); }
    void Move(string key,int frames) {
        Key(key);
        for(int i=0;i<frames;i++) Tick(.05f);
        Release(key); Tick(.1f);
    }
    void CoastTest() {
        StartNew(); AdvanceStory();
        var legacy=File.ReadAllLines(path).Take(15).ToArray();
        legacy[0]="MIREN-4"; File.WriteAllLines(path,legacy); Load();
        Verify(view==View.Harbor && gold==150,"old checkpoint");
        Input("2"); Move("up",15); Move("left",12);
        Verify(room==1 && footY<380 && Pan<0,"behind inn");
        Move("down",12); Verify(footY==380,"wall collision");
        Load(); Verify(room==1 && footY==380,"rear checkpoint");
        Draw(stage); Click(240-Pan,350); Tick(4);
        Verify(room==2,"route to door");
        Input("5"); Verify(room==Coast,"field entrance");
        Draw(stage); Click(770,430); Tick(2);
        Verify(view==View.Fight && battle.Party.Length==3 && battle.EnemyId==3,"encounter");
        for(int i=0;i<30 && view==View.Fight;i++) { Input("1"); Tick(2); }
        Verify(view==View.Won && gold==168 && chapter==0 && cast[3].Progress("novice")==0,"first reward");
        Input("ok"); Load();
        Verify(view==View.Harbor && respawn[0]>0 && gold==168,"reward saved");
        Input("ok"); Verify(view==View.Harbor,"cooldown");
        Move("right",49); Verify(Pan>500,"camera follow");
        Draw(stage); Click(1510-Pan,480); Tick(1);
        Verify(view==View.Fight && battle.EnemyId==4,"camera hit testing");
        battle=new Battle(battle.Party,4,false,()=>0);
        Input("6"); Tick(1);
        Verify(view==View.Harbor && gold==168 && respawn[1]==0,"escape");
        Tick(21); Verify(respawn[0]==0,"respawn");
        Input("1"); battle.EnemyHp=1; Input("1"); Tick(2);
        Verify(view==View.Won && gold==194 && chapter==0,"second reward");
        Input("ok"); Load(); Verify(view==View.Harbor && room==Coast && footX>1180,"wide field save");
        Input("back"); Verify(room==0,"return");
        Console.WriteLine("PASS field camera, collision, three heroes, encounter, rewards, escape, cooldown and migration");
    }
    static void Main() {
        string file=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".sav");
        try { new Chronicle(file,s=>{}).CoastTest(); }
        finally { if(File.Exists(file)) File.Delete(file); }
    }
}
