using System;
using System.Linq;

static class FieldBattleTests
{
    static void Verify(bool good, string what) {
        if (!good) throw new Exception(what);
    }
    static Hero[] Crew(int count) {
        return Enumerable.Range(0,count).Select(id => new Hero(id)).ToArray();
    }
    static void Reject(int count,int enemy) {
        try { new Battle(Crew(count),enemy); }
        catch (ArgumentException) { return; }
        throw new Exception("Invalid party size or enemy accepted");
    }
    static void Main() {
        Reject(3,0); Reject(3,2); Reject(2,3); Reject(5,4); Reject(4,9);
        foreach (int n in new[] {3,4})
        foreach (int id in new[] {3,4}) {
            int rolls=0;
            var b=new Battle(Crew(n),id,escapeRoll:()=>++rolls==1?.5:.49);
            Verify(b.EnemyName==(id==3?"파도게":"안개해파리"),"name");
            Verify(b.TryEscape()!=null && !b.Escaped && !b.CanEscape && b.TryEscape()==null,"escape lock");
            for (int round=1;round<=3;round++) {
                var seen=new bool[n];
                while(b.Turn!=4) {
                    Verify(b.Turn<n && !seen[b.Turn],"party slot");
                    seen[b.Turn]=true;
                    b.Act(b.Options.Count-1);
                }
                Verify(seen.Count(x=>x)==n-(round==1?1:0),"actions");
                Verify(b.TryEscape()==null,"enemy cannot flee");
                var hit=b.Act(0);
                Verify(hit.Actor==4 && hit.Amount>0 && b.Round==round+1,"enemy phase");
                bool area=id==3 ? round==3 : round!=2;
                Verify(area ? hit.Target==5 : (uint)hit.Target<n,"telegraph pattern");
                if(id==4) Verify(hit.Effect=="magic","jellyfish spell");
            }
            Verify(b.TryEscape()!=null && b.Escaped && rolls==2,"escape reset");
            var injured=Crew(n);
            for(int i=0;i<n-1;i++) injured[i].Hp=0;
            var solo=new Battle(injured,id);
            Verify(solo.Turn==n-1 && solo.Act(0)!=null && solo.Turn==4,"skip downed");
            var casualty=solo.Act(0);
            Verify(casualty.Target==n-1 || casualty.Target==5,"retarget surviving ally");
            foreach(var h in injured) h.Hp=0;
            Verify(new Battle(injured,id).Lost,"wipe");
            for(int level=0;level<3;level++) {
                var fight=new Battle(Crew(n),id) { Difficulty=level };
                for(int step=0;step<40 && !fight.Won && !fight.Lost;step++) fight.Act(0);
                Verify(fight.Won && !fight.CanEscape && fight.Options.Count==0,"basic attack field clear");
            }
        }
        Console.WriteLine("PASS field battles, 3/4 allies, targeting, rounds, escape, all difficulties");
    }
}
