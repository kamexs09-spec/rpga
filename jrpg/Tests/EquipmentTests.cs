using System;
using System.IO;
using System.Linq;

public sealed partial class Chronicle
{
    sealed class GearCanvas : ArtCanvas
    {
        public override void Text(string t,float x,float y,float w,float h,int size,string color,int align,bool bold,bool serif) {}
        public override void Rect(float x,float y,float w,float h,string color) {}
        public override void Line(float x,float y,float xx,float yy,float width,string color) {}
        public override void Image(string name,float x,float y,float w,float h) {}
    }

    static void Require(bool valid, string message)
    {
        if (!valid) throw new Exception(message);
    }

    static void Main()
    {
        string file=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".sav");
        try {
            var game=new Chronicle(file,_=>{});
            foreach (var hero in game.cast) {
                var stats=hero.Stats;
                Require(!hero.Equip(0,3) && !hero.Equip(5,0),"invalid gear");
                for(int i=0;i<5;i++) Require(hero.Equip(i,i==4?2:1),"equip "+i);
                Require(hero.Stats.Hp==stats.Hp+7 && hero.Stats.Atk==stats.Atk+3 &&
                    hero.Stats.Def==stats.Def+3 && hero.Stats.Spd==stats.Spd+2,"combined bonuses");
                hero.Equip(3,2);
                Require(hero.GearAt(3)==2 && hero.GearAt(4)==1,"swap accessories");
                hero.Equipped=true;
                Require(hero.OwnsRelic && hero.Equipped && !hero.Equip(2,3),"relic type");
                hero.Recover();
                if(hero.Id%2==0) {
                    hero.Equipped=false;
                    Require(hero.OwnsRelic && !hero.Equipped && hero.Hp==hero.Stats.Hp && hero.Mp==hero.Stats.Mp,"remove and clamp");
                }
            }
            game.Save();
            var loaded=new Chronicle(file,_=>{});
            loaded.Load();
            Require(loaded.view==View.Story,"load");
            foreach(var hero in loaded.cast)
                Require(hero.OwnsRelic && hero.GearData==game.cast[hero.Id].GearData,"round trip "+hero.Id);
            loaded.Search();
            Require(!loaded.cast[0].Equipped,"no repeated discovery");

            var rows=File.ReadAllLines(file);
            for(int i=3;i<11;i++) rows[i]=string.Join(";",rows[i].Split(';').Take(3));
            foreach(string version in new[]{"MIREN-2","MIREN-1"}) {
                rows[0]=version;
                if(version=="MIREN-1") rows[1]="0,3,1,0";
                File.WriteAllLines(file,rows);
                loaded.Load();
                Require(loaded.view==View.Story && loaded.cast.All(h=>h.Equipped),"legacy "+version);
            }
            rows[3]+=";0,0,0,1,1";
            File.WriteAllLines(file,rows);
            loaded.Load();
            Require(loaded.view==View.Title,"reject duplicate accessory");

            game.CrewMenu();
            var canvas=new GearCanvas();
            game.Draw(canvas); game.Click(700,65);
            Require(game.showGear,"open equipment");
            game.Draw(canvas); game.Click(800,280);
            game.Draw(canvas); game.Click(800,550);
            Require(game.cast[0].GearAt(2)==2,"change helmet");
            loaded.Load();
            Require(loaded.cast[0].GearAt(2)==2,"equipment autosave");
            Console.WriteLine("PASS five slots, stats, eight relics, UI, save and legacy migration");
        }
        finally { File.Delete(file); }
    }
}
