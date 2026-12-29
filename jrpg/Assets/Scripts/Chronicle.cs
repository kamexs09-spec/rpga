using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

public sealed partial class Chronicle
{
    enum View { Title, Overwrite, Story, Atlas, Crew, Fight, Won, Lost, End, Visit }
    View view, parent, battleOrigin;
    readonly string path;
    readonly Action<string> sound;
    Hero[] cast;
    int[] line;
    int chapter, recruit, member, era, port, focus, turnPage;
    int difficulty=1;
    static readonly string[] Modes={"쉬움","보통","어려움"};
    bool muted, available, practice;
    float time, transition, noticeTime, motion;
    string notice;
    Battle battle;
    Beat beat;
    ArtCanvas c;
    const string Ink="#061525EF", Gold="#FFD78C", White="#FCF9ED", Mist="#BECFDA", Mint="#83E7DC";
    static readonly string[] JobList={"novice","knight","mage","healer","thief","spellblade","paladin","illusionist"};

    sealed class Hotspot
    {
        public float X,Y,W,H;
        public Action Run;
        public bool Contains(float x,float y) { return x>=X && x<X+W && y>=Y && y<Y+H; }
    }
    readonly List<Hotspot> buttons = new List<Hotspot>();

    public Chronicle(string savePath, Action<string> audio) {
        path=savePath;
        sound=audio;
        Reset();
        available=File.Exists(path);
        Music();
    }

    void Reset() {
        cast=Enumerable.Range(0,8).Select(i=>new Hero(i)).ToArray();
        line=new[]{0,1,2,3};
        recruit=3; era=3; chapter=port=member=0;
        practice=false; battle=null; beat=null; swap=-1;
    }

    void Cue(string cue) { if(!muted) sound(cue); }
    void Music() { sound(muted ? "mute" : view==View.Fight ? "battle" : "tide"); }
    void ToggleMusic() { muted=!muted; Music(); Say(muted?"소리 꺼짐":"소리 켜짐"); }
    void Say(string text) { notice=text; noticeTime=2.6f; }
    void Switch(View next) {
        view=next;
        focus=0; noticeTime=0; buttons.Clear();
    }
    void Travel() { transition=.8f; Cue("travel"); }

    // Checkpoints deliberately resume before an unfinished battle, with resources restored.
    void Save() {
        if(string.IsNullOrEmpty(path)) return;
        try {
            var rows=new List<string>{"MIREN-2", string.Join(",",chapter,recruit,era,port,difficulty),string.Join(",",line)};
            foreach(var h in cast) rows.Add(h.JobId+";"+(h.Equipped?"1":"0")+";"+string.Join(",",h.Xp));
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
            File.WriteAllLines(path+".new",rows);
            if(File.Exists(path)) File.Replace(path+".new",path,null);
            else File.Move(path+".new",path);
            available=true;
        } catch(Exception) { Say("기록을 저장하지 못했습니다. 저장 폴더를 확인하세요."); }
    }
    static int[] Numbers(string row) { return row.Split(',').Select(int.Parse).ToArray(); }
    void Load() {
        try {
            var rows=File.ReadAllLines(path);
            if(rows[0]!="MIREN-2" && rows[0]!="MIREN-1") throw new FormatException();
            var v=Numbers(rows[1]);
            Reset();
            chapter=v[0]; recruit=v[1]; era=v[2]; port=v[3]; line=Numbers(rows[2]);
            if(rows[0]=="MIREN-1") {
                era+=2;
                if(chapter>=12) chapter+=4;
            } else difficulty=v[4];
            if(chapter<0 || chapter>=Story.Length || recruit<3 || recruit>8 || era<0 || era>4 ||
                difficulty<0 || difficulty>2 ||
                port<0 || port>4 || line.Length!=4 || line.Distinct().Count()!=4 ||
                line.Any(i=>i<0 || i>=Math.Max(4,recruit))) throw new FormatException();
            foreach(var h in cast) {
                var parts=rows[h.Id+3].Split(';');
                h.Equipped=parts[1]=="1";
                h.Xp=Numbers(parts[2]);
                if(h.Xp.Length!=8 || h.Xp.Any(n=>n<0 || n>Jobs.Threshold) || !Jobs.Unlocked(parts[0],h.Mastered))
                    throw new FormatException();
                h.Change(parts[0]); h.Recover();
            }
            Switch(Story[chapter].Action=="map" ? View.Atlas : View.Story);
        } catch(Exception) { Reset(); Switch(View.Title); Say("기록을 불러오지 못했습니다."); }
    }

    void StartBattle(int id,bool training=false) {
        practice=training;
        battleOrigin=view;
        foreach(var h in cast) h.Recover();
        battle=new Battle(line.Select(i=>cast[i]).ToArray(),id) { Difficulty=difficulty };
        beat=null; motion=0; turnPage=0;
        Switch(View.Fight); Music();
    }
    static int Link(string kind) { return kind=="duo"?2:kind=="trio"?3:kind=="quartet"?4:0; }
    void Act(int index) {
        if(motion>0) return;
        beat=battle.Act(index);
        if(beat==null) { Say("MP가 부족합니다."); return; }
        focus=turnPage=0; buttons.Clear();
        motion=Duration;
        Cue(Link(beat.Effect)>0?"combo":beat.Effect);
    }
    float Duration { get { return beat!=null && Link(beat.Effect)>0?1.55f:.78f; } }
    public void Tick(float dt) {
        time+=dt; noticeTime-=dt; transition-=dt;
        if(view!=View.Fight) return;
        motion=Math.Max(0,motion-dt);
        if(motion>0) return;
        beat=null;
        if(battle.Lost || battle.Won) {
            if(battle.Won) {
                foreach(var h in battle.Party) h.Train(Jobs.Threshold);
                if(!practice) chapter++;
            }
            foreach(var h in cast) h.Recover();
            Switch(battle.Won?View.Won:View.Lost);
            Music(); Cue(battle.Won?"victory":"defeat"); Save();
        } else if(battle.Turn==4) Act(0);
    }

    public void Click(float x,float y) {
        for(int i=buttons.Count-1;i>=0;i--)
            if(buttons[i].Contains(x,y)) { Press(i); return; }
    }
    public void Hover(float x,float y) {
        for(int i=buttons.Count-1;i>=0;i--)
            if(buttons[i].Contains(x,y)) { focus=i; return; }
    }
    void Press(int i) {
        if(i<0 || i>=buttons.Count) return;
        var run=buttons[i].Run;
        buttons.Clear(); focus=0;
        Cue("select"); run();
    }
    public void Key(string key) {
        if(key=="m") { ToggleMusic(); return; }
        if(key=="d") { ChangeDifficulty(); return; }
        if(view==View.Fight && (motion>0 || battle.Turn==4)) return;
        if(key=="back") {
            if(view==View.Crew) { swap=-1; Switch(parent); }
            else if(view==View.Visit) Switch(View.Atlas);
            else if(view==View.Story || view==View.Atlas || view==View.End || view==View.Overwrite) Switch(View.Title);
            else if(view==View.Fight && turnPage>0) { turnPage=0; focus=0; buttons.Clear(); }
            return;
        }
        if(key.StartsWith("debug-",StringComparison.Ordinal)) {
            // Off-screen render harness only. Neither input host maps a key to these names.
            Reset(); recruit=8; chapter=19;
            foreach(var hero in cast) hero.Train(3);
            Switch(View.Story);
            if(key=="debug-map") Switch(View.Atlas);
            if(key=="debug-crew") Switch(View.Crew);
            if(key=="debug-battle" || key=="debug-combo" || key=="debug-boss") {
                StartBattle(key=="debug-boss"?2:0);
                if(key=="debug-combo") { Act(5); Tick(.95f); }
            }
            return;
        }
        if(buttons.Count==0) return;
        if(key=="ok") Press(focus);
        else if(key=="down" || key=="right") focus=(focus+1)%buttons.Count;
        else if(key=="up" || key=="left") focus=(focus+buttons.Count-1)%buttons.Count;
        else if(key.Length==1 && key[0]>='1' && key[0]<='9') Press(key[0]-'1');
    }

    static float Sin(float a) { return (float)Math.Sin(a); }
    static float Cos(float a) { return (float)Math.Cos(a); }
    void Panel(float x,float y,float w,float h) {
        c.Rect(x+3,y+5,w,h,"#03102260");
        c.Rect(x,y,w,h,Ink);
        c.Frame(x,y,w,h,"#9C845B");
        c.Frame(x+4,y+4,w-8,h-8,"#7FA8AF46");
        c.Rect(x,y,23,2,Gold); c.Rect(x+w-23,y+h-2,23,2,Gold);
    }
    bool Zone(float x,float y,float w,float h,Action run) {
        buttons.Add(new Hotspot{X=x,Y=y,W=w,H=h,Run=run});
        return buttons.Count-1==focus;
    }
    void Button(string label,float x,float y,float w,float h,Action run,bool lit=false,int size=18) {
        bool hot=Zone(x,y,w,h,run);
        c.Rect(x,y,w,h,hot?"#F0D398":lit?"#185569F7":"#0B2236F2");
        c.Frame(x,y,w,h,hot?White:lit?Mint:"#859AA8A6");
        c.Text(label,x+3,y,w-6,h,size,hot?"#11263B":lit?Mint:White,1,true);
    }
    void Center(string label,float x,float y,float w,float h,int size,string color,bool serif=false) {
        c.Text(label,x+2,y+2,w,h,size,"#030815CE",1,true,serif);
        c.Text(label,x,y,w,h,size,color,1,true,serif);
    }
    void CrewMenu() { parent=view; member=line[0]; swap=-1; Switch(View.Crew); }
    void ChangeDifficulty() {
        difficulty=(difficulty+1)%3;
        if(battle!=null) battle.Difficulty=difficulty;
        if(view!=View.Title && view!=View.Overwrite) Save();
        Say("전투 난이도   ·   "+Modes[difficulty]+"     /     다음 행동부터 적용");
    }
    void Tools() {
        Button("동료 · 전직",1018,24,135,42,CrewMenu);
        Button(muted?"소리 ×":"소리 ♪",1162,24,90,42,ToggleMusic,false,16);
    }

    public void Draw(ArtCanvas canvas) {
        c=canvas; buttons.Clear();
        switch(view) {
            case View.Title: case View.Overwrite: Title(); break;
            case View.Story: case View.End: Narrative(); break;
            case View.Crew: Crew(); break;
            case View.Atlas: Atlas(); break;
            case View.Visit: Visit(); break;
            default: Combat(); break;
        }
        int dx=view==View.Fight || view==View.Won || view==View.Lost ? 1031 : view==View.Crew ? 847 : 828;
        int dy=view==View.Title || view==View.Overwrite ? 25 : view==View.Crew ? 52 :
            view==View.Fight || view==View.Won || view==View.Lost ? 89 : 24;
        if(view==View.Title || view==View.Overwrite) dx=1070;
        Button("D   난이도  ·  "+Modes[difficulty],dx,dy,177,42,ChangeDifficulty,false,16);
        if(transition>0) {
            float p=1-transition/.8f;
            c.Rect(0,0,1280,720,"#B2F5FF"+((int)(155*(1-p))).ToString("X2"));
            for(int i=1;i<=4;i++) c.Ring(640,360,p*800+i*50,1,"#FFF7C690",3);
        }
        if(noticeTime>0) {
            Panel(290,80,700,53);
            Center(notice,290,80,700,53,18,Gold);
        }
    }
}
