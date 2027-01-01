using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
#if !UNITY_5_3_OR_NEWER
using System.Drawing;
#endif

// Built as a separate executable with the game sources, or inside an isolated Unity copy.
public sealed partial class Chronicle {
    sealed class CampaignScreen : ArtCanvas {
        public List<string> labels=new List<string>();
        public override void Text(string s,float x,float y,float w,float h,int size,string color,int align,bool bold,bool serif){labels.Add(s);}
        public override void Rect(float x,float y,float w,float h,string color){}
        public override void Line(float x,float y,float a,float b,float width,string color){}
        public override void Image(string asset,float x,float y,float w,float h){}
    }
    static Chronicle run;
    static string demoFile;
    static string Inspect(){
        var screen=new CampaignScreen();run.Draw(screen);
        string text=string.Join("\n",screen.labels);
        if(run.saveWarning!=null)throw new Exception(run.saveWarning);
        return text;
    }
    static void VerifyMain(bool good,string message){
        if(!good)throw new Exception(message+" @ "+run.scene+" "+run.cx+","+run.cy+"\n"+Inspect());
    }
    static void ExpectText(string s){VerifyMain(Inspect().Contains(s),s);}
    static void InputMain(string sequence){
        foreach(var key in sequence.Split(' ')){
            Inspect();run.Key(key);run.Release(key);
        }
    }
    static void NewHost(){
        run=new Chronicle(demoFile,s=>{});
        ExpectText("본편  ·  해솔항에서 시작 / 계속");
        run.Click(188,534);
        VerifyMain(run.campaign && run.scene=="menu","main menu");
    }
    static void ResumeMain(){
        var old=run;
        string viewBefore=Inspect();
        NewHost();InputMain("1");
        VerifyMain(old.scene==run.scene && viewBefore==Inspect(),"different resume "+viewBefore);
        VerifyMain(Math.Abs(run.cx-old.cx)<1 && Math.Abs(run.cy-old.cy)<1,"incorrect position");
    }
    static void WalkTo(int x,int y,bool window=false){
        VerifyMain(run.OnFoot,"not exploring");
        Inspect();run.Click(x,y);
        for(int n=0;n<260 && run.OnFoot;n++)run.Tick(.04f);
        VerifyMain(window ? run.scene=="window" : run.OnFoot && Math.Abs(run.cx-x)<1&&Math.Abs(run.cy-y)<1,"target "+x+","+y);
    }
    static void CaptureMain(string name){
#if !UNITY_5_3_OR_NEWER
        using(var image=new Bitmap(1280,720))
        using(var graphics=Graphics.FromImage(image))
        using(var screen=new DesktopCanvas()){
            screen.Paint(graphics,run,1,0,0);
            image.Save(demoFile+name+".png",System.Drawing.Imaging.ImageFormat.Png);
        }
#endif
    }
    static void RunMain(int route){
        bool pickup=(route&1)!=0, closed=(route&2)!=0, spend=route==1||route==2;
        demoFile=Path.Combine(Path.GetTempPath(),"main-"+Guid.NewGuid()+".sav");
        File.WriteAllText(demoFile,"demo");File.WriteAllText(demoFile+".haesol","stage");
        NewHost();
        InputMain("1 1 1 "+(closed?"1":"2")+" 1 1");
        VerifyMain(run.scene=="fight","first combat");
        if(route==1){
            InputMain("2 2 2 2");ExpectText("회복약을 쓴다");InputMain("4");
            VerifyMain(run.combatPack.Count(0)==0,"consume");
            for(int i=0;i<300&&run.scene=="fight";i++)InputMain("2");
            VerifyMain(run.scene=="lost","defeat");
            InputMain("1");VerifyMain(run.combatPack.Count(0)==1&&!run.Has("guide"),"retry");
        }
        InputMain("3 1 1 1");
        if(spend){ExpectText("회복약을 쓴다");InputMain("4");}
        for(int i=0;i<90&&run.scene=="fight";i++)InputMain("1");
        VerifyMain(run.scene=="victory","A");
        string hp=run.CampaignHeader()[4];
        VerifyMain(run.survivors[0].Mp<run.survivors[0].Stats.Mp && run.mainPack.Count(0)==(spend?0:1),"combat state");
        ResumeMain();VerifyMain(run.CampaignHeader()[4]==hp,"A vitals");
        InputMain("1 1");ExpectText("빈 솥");
        if(pickup){
            InputMain("tab");ExpectText("내 이름도");InputMain("back");
            WalkTo(170,302);InputMain("ok ok");VerifyMain(run.foundPack.Count(0)==1,"duplicate");
            InputMain("i");ExpectText("회복약 × 1");InputMain("back");
        }
        run.Key("right");for(int i=0;i<60;i++)run.Tick(.04f);run.Release("right");run.Tick(.04f);
        VerifyMain(run.cx<=476 && run.cx>450,"crossed gap");
        WalkTo(265,445);InputMain("ok 1");ResumeMain();InputMain("1 1");
        WalkTo(436,400);InputMain("ok");WalkTo(560,400);
        CaptureMain("-bridge");ResumeMain();
        run.Key("up");for(int i=0;i<20;i++)run.Tick(.04f);run.Release("up");run.Tick(.04f);
        VerifyMain(run.cy>=364&&run.cy<380,"bridge edge");
        WalkTo(880,430);InputMain("ok 1");WalkTo(1100,350);InputMain("ok 1 ok 1");
        ResumeMain();InputMain("1 1 1");
        VerifyMain(run.scene=="reply" && run.Returned,"B");
        ResumeMain();ResumeMain();
        int expected=(spend?0:1)+(pickup?1:0);
        VerifyMain(run.CampaignHeader()[4]==hp && run.foundPack.Data=="0,0,0"&&run.mainPack.Data==expected+",0,0","B inventory");
        InputMain("1 i");ExpectText("해주   HP");CaptureMain("-bag");
        InputMain("back");
        if(route==1){
            int hurt=Array.FindIndex(run.survivors,h=>h.Hp>0 && h.Hp<h.Stats.Hp);
            VerifyMain(hurt>=0,"injured party");
            int before=run.survivors[hurt].Hp;
            InputMain("i 1 1 back");ResumeMain();
            VerifyMain(run.mainPack.Count(0)==0 && run.survivors[hurt].Hp>before,"item restore");
        }
        WalkTo(750,400,true);InputMain("1 1");ResumeMain();
        WalkTo(345,400);InputMain("ok");
        if(closed){InputMain("2");ResumeMain();InputMain("1 ok");}
        InputMain("1 1");WalkTo(1080,400);InputMain("ok");
        InputMain(pickup?"2":"1");ExpectText(pickup?"반죽":"생선국");
        ResumeMain();InputMain("1 1 1 1");
        WalkTo(345,400);InputMain("ok");ExpectText(pickup?"생선 수제비":"맑은 생선국");
        InputMain("1 1");ResumeMain();WalkTo(1040,400);InputMain("ok 1");ResumeMain();
        InputMain("1");WalkTo(1040,400);ResumeMain();
        VerifyMain(run.Has("arrived") && run.Has("rudder") && run.Has("borrowed") && run.Has("closed")==closed && !run.Has("proof"),"boundary");
        VerifyMain(File.ReadAllText(demoFile)=="demo"&&File.ReadAllText(demoFile+".haesol")=="stage","legacy overwrite");
        Console.WriteLine("CAMPAIGN PASS "+route+" A="+(spend?0:1)+" B="+expected+" "+demoFile);
    }
    // Snapshot of the four generated Main-01 pier test saves. Never use a player directory.
    static readonly string[] PierFixtures={
        "HAESOL-MAIN-1|walk|1,0,0|0,0,0|107,23,87,44,98,38,112,30|1040,400,R|arrived|borrowed|bridge|count|modern|opened|rejoined|rescued|rudder|sent|signed|swallow|wings",
        "HAESOL-MAIN-1|walk|0,0,0|0,0,0|117,23,87,44,98,38,112,30|1040,400,R|arrived|borrowed|bridge|count|hold|medicine|modern|opened|rejoined|rescued|rudder|sent|signed|swallow|wings",
        "HAESOL-MAIN-1|walk|0,0,0|0,0,0|117,23,47,44,98,38,112,30|1040,400,R|arrived|borrowed|bridge|closed|count|guide|modern|opened|rejoined|rescued|rudder|sent|signed|swallow|wings",
        "HAESOL-MAIN-1|walk|2,0,0|0,0,0|107,23,87,44,98,38,112,30|1040,400,R|arrived|borrowed|bridge|closed|count|guide|hold|medicine|modern|opened|rejoined|rescued|rudder|sent|signed|swallow|wings",
    };
    static void TestPier(int route,bool old){
        if(old){
            demoFile=Path.Combine(Path.GetTempPath(),"pier-"+Guid.NewGuid()+".sav");
            File.WriteAllText(demoFile,"demo");File.WriteAllText(demoFile+".haesol","stage");
            File.WriteAllLines(demoFile+".haesol-main",PierFixtures[route].Split('|'));
            NewHost();ExpectText("이전 본편에서 이어하기");InputMain("1");
        }
        VerifyMain(run.OnFoot&&run.Has("arrived")&&!run.Has("east"),"pier");
        string bag=run.mainPack.Data, vitals=run.CampaignHeader()[4];
        var prior=run.facts.ToArray();
        InputMain("tab");ExpectText("시침 제비는 나래");InputMain("back ok");
        ExpectText(route>=2?"동판":"언덕에서");ExpectText(route%2==1?"수제비":"빈 자루");
        ResumeMain();InputMain("1 1");
        bool optional=old != (route%2==0);
        if(optional){
            WalkTo(270,305);InputMain("ok");ExpectText("양 한 마리");
            WalkTo(570,400);InputMain("ok");ExpectText("잠시만");InputMain("1");
        }
        WalkTo(1050,400);InputMain("ok 1");ExpectText("17:12");ResumeMain();
        InputMain("1 1 tab");ExpectText("시침 제비는 도윤");ExpectText("나래 손목");ExpectText("키를 멨다");
        VerifyMain(!Inspect().Contains("열일곱"),"early passenger count");InputMain("back");
        WalkTo(435,400);InputMain("ok");ExpectText("무응답");
        VerifyMain(Inspect().Contains("한 박자")==optional,"optional wait");
        InputMain("1 1 1 ok 1");ExpectText("넷이 듣는다");ExpectText("기록 · 동벽");
        VerifyMain(!Inspect().Contains("열여섯"),"record leaked call");ResumeMain();CaptureMain("-record");
        InputMain("1 1");ExpectText("해주호");InputMain("1 ok");ExpectText("소금 덩어리");
        WalkTo(785,400);InputMain("ok");
        if(optional){InputMain("3 1 1");ExpectText("내 손은 피해");InputMain("1 1");ExpectText("그림자");}
        InputMain("2 1 1");ResumeMain();
        WalkTo(1080,400);InputMain("ok");if(optional)InputMain("2");
        InputMain("1");ExpectText("열일곱 명 전원");InputMain("1 1");ResumeMain();
        InputMain("1 tab");ExpectText("열일곱 금 제비");InputMain("back");
        run.Key("left");for(int i=0;i<80&&run.OnFoot;i++)run.Tick(.04f);run.Release("left");
        ExpectText("수신");ExpectText("스피커는 잠잠하다");ResumeMain();
        InputMain("1");ExpectText("해주의 수화기");InputMain("1");
        ExpectText("열여섯인데요");ExpectText("너도 세야지");VerifyMain(!Inspect().Contains("기록 ·"),"live call marked as replay");
        ResumeMain();CaptureMain("-receiver");InputMain("1");ResumeMain();
        WalkTo(435,400);InputMain("ok");ExpectText("고요하다");
        WalkTo(150,400);InputMain("ok 1");ExpectText("번호를 누르기 전");ResumeMain();
        InputMain("1");WalkTo(435,400);InputMain("ok");ExpectText("남문 파견");ResumeMain();
        VerifyMain(prior.All(run.Has)&&bag==run.mainPack.Data&&vitals==run.CampaignHeader()[4],"old facts or vitals changed");
        VerifyMain(run.Has("eastLog")&&run.Has("eastSwap")&&run.Has("eastBack")&&run.Has("eastAnswered"),"handoff");
        VerifyMain(File.ReadAllText(demoFile)=="demo"&&File.ReadAllText(demoFile+".haesol")=="stage","other saves");
        VerifyMain(File.Exists(demoFile+".haesol-main-10"),"no main 10 save");
        if(old)VerifyMain(string.Join("|",File.ReadAllLines(demoFile+".haesol-main"))==PierFixtures[route],"main 01 overwritten");
        Console.WriteLine("EAST PASS "+(old?"pier ":"fresh ")+route+" optional="+optional);
    }
    // Main-02 generated checkpoints from the previous isolated pier-to-exchange run.
    static readonly string[] DeskFixtures={
        "HAESOL-MAIN-1|eastEnd|1,0,0|0,0,0|107,23,87,44,98,38,112,30|435,400,R|arrived|borrowed|bridge|count|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastMiss|eastOpen|eastSwap|eastTape|eastWait|modern|opened|rejoined|rescued|rudder|sent|signed|swallow|wings",
        "HAESOL-MAIN-1|eastEnd|0,0,0|0,0,0|117,23,87,44,98,38,112,30|435,400,R|arrived|borrowed|bridge|count|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastOpen|eastSwap|eastTape|hold|medicine|modern|opened|rejoined|rescued|rudder|sent|signed|swallow|wings",
        "HAESOL-MAIN-1|eastEnd|0,0,0|0,0,0|117,23,47,44,98,38,112,30|435,400,R|arrived|borrowed|bridge|closed|count|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastMiss|eastOpen|eastSwap|eastTape|eastWait|guide|modern|opened|rejoined|rescued|rudder|sent|signed|swallow|wings",
        "HAESOL-MAIN-1|eastEnd|2,0,0|0,0,0|107,23,87,44,98,38,112,30|435,400,R|arrived|borrowed|bridge|closed|count|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastOpen|eastSwap|eastTape|guide|hold|medicine|modern|opened|rejoined|rescued|rudder|sent|signed|swallow|wings",
    };
    static void SwitchboardChecks(int route,string start){
        string old02=null;
        if(start=="return"||start=="desk"){
            demoFile=Path.Combine(Path.GetTempPath(),"desk-"+Guid.NewGuid()+".sav");
            File.WriteAllText(demoFile,"demo");File.WriteAllText(demoFile+".haesol","stage");
            File.WriteAllLines(demoFile+".haesol-main",PierFixtures[route].Split('|'));
            var rows=DeskFixtures[route].Split('|');
            if(start=="return"){rows[1]="eastReturn";rows[5]="160,400,R";}
            File.WriteAllLines(demoFile+".haesol-main-02",rows);
            old02=File.ReadAllText(demoFile+".haesol-main-02");
            NewHost();ExpectText("이전 본편");InputMain("1");
            if(start=="return"){ExpectText("번호를 누르기 전");InputMain("1");WalkTo(435,400);InputMain("ok");}
        }
        string bag=run.mainPack.Data,hp=run.CampaignHeader()[4];
        var before=run.facts.ToArray();
        VerifyMain(run.Has("closed")==((route&2)!=0)&&run.Has("hold")==((route&1)!=0),"history");
        ExpectText("남문 파견");InputMain("1");ExpectText("열일곱 번째");ResumeMain();
        InputMain("1");ExpectText("큰 못 하나");ExpectText("구역 못 여덟");CaptureMain("-nails");
        InputMain("1 1");ExpectText("발신 · 1000년");ExpectText("교환원만");ResumeMain();
        InputMain("1");ExpectText("너도 세야지");ResumeMain();CaptureMain("-caller");
        InputMain("1 1");ResumeMain();WalkTo(435,400);InputMain("ok");ExpectText("받침 위");
        VerifyMain(run.Has("eastAnswered")&&run.Has("dialled")&&!Inspect().Contains("전화를 받는다"),"call repeated");
        WalkTo(1000,400);InputMain("ok 1");ResumeMain();ExpectText("문에 낀 손");
        WalkTo(530,400);InputMain("ok 1");ResumeMain();ExpectText("팔백 장");InputMain("1");
        if((route&1)!=0){InputMain("2 2");ExpectText("원본은 마른");InputMain("1");ExpectText("손수건");}
        InputMain("1 1");ResumeMain();
        if(route<2){
            WalkTo(745,302);InputMain("ok");ExpectText("아버지");ResumeMain();
            InputMain(route==0?"1":"2");ExpectText(route==0?"엎어":"지한이");InputMain("1");ResumeMain();
            InputMain("ok");ExpectText("도시락 자리");
        }
        WalkTo(530,400);InputMain("ok 1");ExpectText("마지막 줄이 없다");
        InputMain("1");WalkTo(965,400);InputMain("ok");ExpectText("전신 · 500년");ExpectText("외상");
        InputMain("1");ExpectText((route&2)!=0?"동판":"언덕");
        if(route<2)VerifyMain(!Inspect().Contains("동판"),"false witness");
        InputMain("1 1");ResumeMain();ExpectText("송화구 가림");ExpectText("시계국장 재하");
        VerifyMain(!Inspect().Contains("전신 · 소을"),"overheard");CaptureMain("-private");
        InputMain("1");ResumeMain();ExpectText("전신 · 소을");ExpectText("글도 없는");CaptureMain("-wire");
        InputMain("1");ResumeMain();ExpectText("한 칸을 남긴다");InputMain("1 tab");
        ExpectText("시침 제비는 도윤");ExpectText("나래 손목");ExpectText("열일곱 금 제비");
        InputMain("back ok");GloveChecks(route);
        VerifyMain(run.Has("wireDone")&&run.Has("vest")&&run.Has("compared")&&before.All(run.Has)
            &&run.survivors.Length==4&&run.mainPack.Data==bag&&run.CampaignHeader()[4]==hp,"state");
        VerifyMain(File.ReadAllText(demoFile)=="demo"&&File.ReadAllText(demoFile+".haesol")=="stage","demo");
        if(start!="fresh")VerifyMain(File.ReadAllLines(demoFile+".haesol-main").SequenceEqual(PierFixtures[route].Split('|')),"old 01");
        if(old02!=null)VerifyMain(old02==File.ReadAllText(demoFile+".haesol-main-02"),"old 02");
        PlanChecks(route,start);
        Console.WriteLine("DESK PASS "+start+" "+route);
    }
    static void GloveChecks(int route){
        ExpectText("지금 정정");ResumeMain();
        var before=run.facts.ToArray();
        string hp=run.CampaignHeader()[4],bag=run.mainPack.Data;
        InputMain("1");ExpectText("건너가지 못했다");ResumeMain();
        InputMain("1");ExpectText("검지");ResumeMain();
        InputMain("1 1");ExpectText("다섯 번째 줄");ResumeMain();
        VerifyMain(!run.Has("gunwoo")&&run.Has("draft")&&run.Has("powerOff"),"early join");
        InputMain("1");ResumeMain();ExpectText("건우 합류");
        InputMain("1");ExpectText("열두 줄");ResumeMain();
        InputMain("1 i");ExpectText("대기   건우");InputMain("back");
        if(route%2==0){
            WalkTo(530,400);InputMain("ok");ExpectText("반 뼘");InputMain("1");
        }
        WalkTo(1080,400);InputMain("ok");ExpectText("고정핀");ResumeMain();
        InputMain("1");ExpectText("손바닥");ResumeMain();InputMain("1 tab");ExpectText("다혜");InputMain("back");
        VerifyMain(run.Has("gunwoo")&&run.Has("handGap")==((route&1)==0)&&before.All(run.Has)
            &&run.survivors.Length==4&&hp==run.CampaignHeader()[4]&&bag==run.mainPack.Data,"roster");
    }
    // Archived isolated 03 checkpoints. Reconstruct the two adjacent dialogue saves by changing only the scene.
    static readonly string[] WireFixtures={
        "HAESOL-MAIN-1|walk|1,0,0|0,0,0|107,23,87,44,98,38,112,30|965,400,R|archive|arrived|borrowed|bridge|compared|count|dialled|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastMiss|eastOpen|eastSwap|eastTape|eastWait|handFree|modern|opened|rejoined|rescued|rudder|sent|signed|swallow|valve|vest|wings|wireDone",
        "HAESOL-MAIN-1|walk|0,0,0|0,0,0|117,23,87,44,98,38,112,30|965,400,R|archive|arrived|borrowed|bridge|compared|count|dialled|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastOpen|eastSwap|eastTape|handFree|hold|medicine|modern|opened|rejoined|rescued|rudder|sent|signed|spill|swallow|valve|vent|vest|wings|wireDone",
        "HAESOL-MAIN-1|walk|0,0,0|0,0,0|117,23,47,44,98,38,112,30|965,400,R|archive|arrived|borrowed|bridge|closed|compared|count|dialled|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastMiss|eastOpen|eastSwap|eastTape|eastWait|guide|handFree|modern|opened|rejoined|rescued|rudder|sent|signed|swallow|valve|vest|wings|wireDone",
        "HAESOL-MAIN-1|walk|2,0,0|0,0,0|107,23,87,44,98,38,112,30|965,400,R|archive|arrived|borrowed|bridge|closed|compared|count|dialled|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastOpen|eastSwap|eastTape|guide|handFree|hold|medicine|modern|opened|rejoined|rescued|rudder|sent|signed|spill|swallow|valve|vent|vest|wings|wireDone"
    };
    static void ResumeWire(int route,string start){
        demoFile=Path.Combine(Path.GetTempPath(),"glove-"+Guid.NewGuid()+".sav");
        var rows=WireFixtures[route].Split('|');rows[1]=start;
        string old=demoFile+".haesol-main-03";
        File.WriteAllLines(old,rows);
        var bytes=File.ReadAllBytes(old);
        NewHost();ExpectText("이전 본편");InputMain("1");
        if(start=="wireCut")InputMain("1");
        if(start!="archiveLimit"){
            WalkTo(530,400);InputMain("ok");ExpectText("빈 서류함");
            WalkTo(965,400);InputMain("ok");
        }
        VerifyMain(run.Has("compared")&&!run.Has("lunch")&&run.Has("closed")==((route&2)!=0)&&run.Has("hold")==((route&1)!=0),"03 history");
        GloveChecks(route);PlanChecks(route,"03-"+start);
        VerifyMain(File.ReadAllBytes(old).SequenceEqual(bytes),"overwrote 03");
        Console.WriteLine("GLOVE PASS "+start+" "+route);
    }
    static readonly string[] RailFixtures={
        "HAESOL-MAIN-1|walk|1,0,0|0,0,0|107,23,87,44,98,38,112,30|1080,400,R|archive|arrived|borrowed|bridge|compared|count|dialled|draft|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastMiss|eastOpen|eastSwap|eastTape|eastWait|gunwoo|handFree|handGap|lunch|modern|opened|powerOff|railEnd|rejoined|rescued|rudder|sent|signed|swallow|turnedNote|valve|vest|wings|wireDone",
        "HAESOL-MAIN-1|walk|0,0,0|0,0,0|117,23,87,44,98,38,112,30|1080,400,R|archive|arrived|borrowed|bridge|compared|count|dialled|draft|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastOpen|eastSwap|eastTape|gunwoo|handFree|hold|lunch|medicine|modern|opened|powerOff|railEnd|rejoined|rescued|rudder|sent|signed|spill|swallow|valve|vent|vest|wings|wireDone",
        "HAESOL-MAIN-1|walk|0,0,0|0,0,0|117,23,47,44,98,38,112,30|1080,400,R|archive|arrived|borrowed|bridge|closed|compared|count|dialled|draft|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastMiss|eastOpen|eastSwap|eastTape|eastWait|guide|gunwoo|handFree|handGap|modern|opened|powerOff|railEnd|rejoined|rescued|rudder|sent|signed|swallow|valve|vest|wings|wireDone",
        "HAESOL-MAIN-1|walk|2,0,0|0,0,0|107,23,87,44,98,38,112,30|1080,400,R|archive|arrived|borrowed|bridge|closed|compared|count|dialled|draft|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastOpen|eastSwap|eastTape|guide|gunwoo|handFree|hold|medicine|modern|opened|powerOff|railEnd|rejoined|rescued|rudder|sent|signed|spill|swallow|valve|vent|vest|wings|wireDone"
    };
    static void RailChecks(int route,bool reply){
        demoFile=Path.Combine(Path.GetTempPath(),"plan-"+Guid.NewGuid()+".sav");
        var rows=RailFixtures[route].Split('|');
        if(reply)rows[1]="pattern";
        string old=demoFile+".haesol-main-04";
        File.WriteAllLines(old,rows);
        var snapshot=File.ReadAllBytes(old);
        NewHost();ExpectText("이전 본편");InputMain("1");
        if(reply){ExpectText("세 번이나");InputMain("2");}
        PlanChecks(route,reply?"04-reply":"04-walk");
        VerifyMain(File.ReadAllBytes(old).SequenceEqual(snapshot),"changed 04");
    }
    static void PlanChecks(int route,string origin){
        var before=run.facts.ToArray();
        string stats=run.CampaignHeader()[4],pack=run.mainPack.Data;
        if(run.OnFoot){WalkTo(965,400);InputMain("ok");}
        ExpectText("해솔에도");VerifyMain(!Inspect().Contains("세 번이나"),"repeat");
        InputMain("1");ExpectText("네 군데");ResumeMain();if(origin=="fresh")CaptureMain("-holes");InputMain("1");
        if(route==1){WalkTo(655,400);InputMain("ok 1");}
        WalkTo(250,400);InputMain("ok 1");ExpectText("절벽");InputMain("1 1 tab");
        ExpectText("본의 네 구멍");ExpectText("시침 제비는 도윤");ExpectText("나래 손목");ExpectText("열일곱 금");InputMain("back");
        WalkTo(220,400);InputMain("ok "+(route+1));ResumeMain();
        VerifyMain(run.reserve.Id==4-route&&run.survivors.Length==4,"watch");
        InputMain("1");WalkTo(800,400);InputMain("ok "+(1+route%3)+" 1 1");
        ExpectText((route&1)==0?"생선국":"수제비");InputMain("1 ok");
        if(route==1)InputMain("2 1 1");
        InputMain("1 1");WalkTo(520,400);InputMain("ok 1");
        if(route==0){InputMain("1");ExpectText("혼자 고쳤");InputMain("1");}
        else{InputMain("2");VerifyMain(!Inspect().Contains("혼자 고쳤"),"private");}
        InputMain("1 1");ExpectText("여섯 개");InputMain("1");ResumeMain();
        if(route==3){WalkTo(460,400);InputMain("ok 1");}
        WalkTo(1020,400);InputMain("ok 1 1");ExpectText("정회전");ResumeMain();
        if(route==0){
            InputMain("1 1");ExpectText("발부터");ResumeMain();InputMain("1 5 1");
            VerifyMain(run.reserve.Id==0&&!run.Has("firstLock"),"retry");
        }
        InputMain("1");ExpectText("역회전");ResumeMain();if(origin=="fresh")CaptureMain("-locks");InputMain("2 1");ExpectText("방패");
        InputMain("1");if(route==2)InputMain("2 1");
        InputMain("1");ExpectText("1,840");InputMain("1");ExpectText("끊겼어요");ResumeMain();
        InputMain("1 1 1");ExpectText("이쪽이 집");InputMain("1 1 1");ResumeMain();
        WalkTo(880,400);InputMain("ok");ExpectText("1,800");ResumeMain();if(origin=="fresh")CaptureMain("-yard");
        VerifyMain(before.All(run.Has)&&run.Has("yard")&&run.Has("ticket")&&run.Has("released")&&run.reserve.Id==(route==0?0:4-route)
            &&run.ByCrewId().Select(h=>h.Id).SequenceEqual(Enumerable.Range(0,5))
            &&run.CampaignHeader()[4].StartsWith(stats+",")&&run.mainPack.Data==pack,"plan continuity");
        YardChecks(route,origin);
        Console.WriteLine("PLAN PASS "+origin+" "+route);
    }
    static readonly string[] YardFixtures={
        "HAESOL-MAIN-1|yardLimit|1,0,0|0,0,0|107,23,87,44,98,38,112,30,137,23|880,400,R|archive|arrived|borrowed|bridge|cloth|compared|count|dialled|draft|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastMiss|eastOpen|eastSwap|eastTape|eastWait|fed|firstLock|freight|gunwoo|handFree|handGap|lunch|modern|noteReturned|opened|paperPlan|planSeen|portBack|powerOff|railEnd|rejoined|released|rescued|rudder|sent|signed|swallow|ticket|trace|turnedNote|valve|vest|watch0|wings|wireDone|yard",
        "HAESOL-MAIN-1|yardLimit|0,0,0|0,0,0|117,23,87,44,98,38,112,30,137,23|880,400,R|archive|arrived|borrowed|bridge|compared|count|dialled|draft|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastOpen|eastSwap|eastTape|fed|firstLock|freight|gunwoo|handFree|hold|lunch|margin|medicine|modern|opened|paperPlan|planSeen|portBack|powerOff|rack|railEnd|rejoined|released|rescued|rudder|sent|signed|spill|swallow|ticket|trace|valve|vent|vest|watch3|wings|wireDone|yard",
        "HAESOL-MAIN-1|yardLimit|0,0,0|0,0,0|117,23,47,44,98,38,112,30,137,23|880,400,R|archive|arrived|borrowed|bridge|closed|compared|count|dialled|draft|dutyMeal|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastMiss|eastOpen|eastSwap|eastTape|eastWait|fed|firstLock|freight|guide|gunwoo|handFree|handGap|modern|opened|paperPlan|planSeen|portBack|powerOff|railEnd|rejoined|released|rescued|rudder|sent|signed|swallow|ticket|trace|valve|vest|watch2|wings|wireDone|yard",
        "HAESOL-MAIN-1|yardLimit|2,0,0|0,0,0|107,23,87,44,98,38,112,30,137,23|880,400,R|archive|arrived|borrowed|bridge|closed|cloth|compared|count|dialled|draft|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastOpen|eastSwap|eastTape|fed|firstLock|freight|guide|gunwoo|handFree|hold|medicine|mirrorDone|modern|opened|paperPlan|planSeen|portBack|powerOff|railEnd|rejoined|released|rescued|rudder|sent|signed|spill|swallow|ticket|trace|valve|vent|vest|watch1|wings|wireDone|yard"
    };
    static void LoadYard(int route,bool walking){
        demoFile=Path.Combine(Path.GetTempPath(),"rail-"+Guid.NewGuid()+".sav");
        var rows=YardFixtures[route].Split('|');
        if(walking)rows[1]="walk";
        string path05=demoFile+".haesol-main-05";
        File.WriteAllLines(path05,rows);
        var original=File.ReadAllBytes(path05);
        NewHost();ExpectText("이전 본편");InputMain("1");
        VerifyMain(run.OnFoot&&run.Has("limitKnown")&&!Inspect().Contains("아직 타지도"),"05 migration");
        YardChecks(route,walking?"05-walk":"05-plate");
        VerifyMain(File.Exists(demoFile+".haesol-main-10")&&original.SequenceEqual(File.ReadAllBytes(path05)),"05 overwrite");
    }
    static void YardChecks(int route,string origin){
        string hp=run.CampaignHeader()[4],pack=run.mainPack.Data;
        var prior=run.facts.Where(k=>!k.StartsWith("watch")).ToArray();
        bool right=(route&1)!=0;
        if(run.scene=="yardLimit")InputMain("1");
        InputMain("ok");VerifyMain(run.OnFoot,"plate repeated");
        WalkTo(right?570:300,400);InputMain("ok 1");ResumeMain();
        WalkTo(right?300:570,400);InputMain("ok 1");ResumeMain();
        WalkTo(880,400);InputMain("ok");ExpectText("1,840 / 1,800");
        if(route<2){
            InputMain("1");ExpectText("1,815 / 1,800");ResumeMain();
            VerifyMain(!run.Has("boardsOff"),"removed early");InputMain("1");
        }else InputMain("2");
        ExpectText("1,790 / 1,800");ResumeMain();
        if(route==2)InputMain("2 2");
        if(origin=="fresh")CaptureMain("-mass");
        InputMain("1");ExpectText("빈 점검 수레");ResumeMain();
        InputMain(right?"2":"1");ExpectText(right?"두 번":"방패");InputMain("1");ResumeMain();
        VerifyMain(run.Has("boardsOff")&&run.Has("cartAcross")&&!run.Has("boardsAcross"),"cart order");
        InputMain("1");ExpectText("선로 밖");ResumeMain();InputMain("1");ResumeMain();
        VerifyMain(run.Has("boardsAcross")&&run.Has("towing")&&!run.Has("hangar"),"tow order");
        InputMain("1");WalkTo(650,400);InputMain("ok 1 1");ResumeMain();
        InputMain((route+1).ToString());ExpectText("첫 활공");ExpectText(right?"오른쪽":"왼쪽");
        VerifyMain(run.reserve.Id==4-route&&run.CampaignHeader()[4]==hp,"first formation");
        ResumeMain();
        if(route==0){
            InputMain("2 1");ExpectText("짚어 드릴게요");ResumeMain();
            InputMain("2");ExpectText("이번엔 이쪽 하나");InputMain("1 1 2 1");ResumeMain();
            VerifyMain(run.scene=="signal"&&!Inspect().Contains("짚어 드릴게요")&&!run.Has("wingStrike"),"later retry");
            InputMain("5");
        }
        VerifyMain(run.reserve.Id==(route==0?0:4-route)&&run.survivors.Length==4&&run.Has("sleeveHand"),"signal");
        InputMain("1");ExpectText("날개 접힘");InputMain(route==1?"2":"1");
        ExpectText("양쪽 천막");ResumeMain();if(origin=="fresh")CaptureMain("-gust");
        InputMain("1 1");if(route==1){ExpectText("양쪽 천막");InputMain("1 1");}
        ExpectText("이번 건 나예요");InputMain("1");ResumeMain();
        VerifyMain(run.Has("sleeveDash")&&!run.Has("sleeveHand"),"sleeve");
        WalkTo(420,400);InputMain("ok 1 1 1 1 tab");ExpectText("어젯밤으로");InputMain("back");
        WalkTo(900,400);InputMain("ok 1");ExpectText("눈높이");ResumeMain();
        if(origin=="fresh")CaptureMain("-seats");
        InputMain(right?"2":"1");ExpectText(right?"헝겊":"전표");InputMain("1 1");ResumeMain();
        WalkTo(600,400);InputMain("ok");ExpectText("조선소 도면");ResumeMain();
        VerifyMain(run.Has("sideDoor")&&run.Has("askedLate")!=right&&run.Has("sharedLoss")==right
            &&prior.All(run.Has)&&hp==run.CampaignHeader()[4]&&pack==run.mainPack.Data
            &&run.ByCrewId().Select(h=>h.Id).SequenceEqual(Enumerable.Range(0,5)),"seat state");
        FlyChecks(route,origin,route);
        Console.WriteLine("YARD PASS "+origin+" "+route);
    }
    static readonly string[] MapFixtures={
        "HAESOL-MAIN-1|mapEdge|1,0,0|0,0,0|107,23,87,44,98,38,112,30,137,23|600,400,L|archive|arrived|askedLate|boardsAcross|boardsOff|borrowed|bridge|cartAcross|cloth|compared|count|dialled|draft|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastMiss|eastOpen|eastSwap|eastTape|eastWait|fed|firstLock|freight|glideHit|gunwoo|handFree|handGap|handles|hangar|laterRetry|limitKnown|lunch|modern|noteReturned|opened|paperPlan|planSeen|portBack|powerOff|railEnd|rejoined|released|rescued|retryFlag|rudder|sent|shelfSeen|shieldWalk|sideDoor|signed|sleeveDash|swallow|ticket|toolsSeen|trace|turnedNote|valve|vest|watch0|wings|wingStrike|wireDone|yard|yard06",
        "HAESOL-MAIN-1|mapEdge|0,0,0|0,0,0|117,23,87,44,98,38,112,30,137,23|600,400,L|archive|arrived|boardsAcross|boardsOff|borrowed|bridge|cartAcross|compared|count|dialled|draft|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastOpen|eastSwap|eastTape|fed|firstLock|freight|gunwoo|handFree|handles|hangar|hold|limitKnown|lunch|margin|medicine|modern|opened|paperPlan|planSeen|portBack|powerOff|rack|railEnd|rejoined|released|rescued|ropeWalk|rudder|sent|sharedLoss|shelfSeen|sideDoor|signed|sleeveDash|spill|swallow|ticket|toolsSeen|trace|valve|vent|vest|watch3|wings|wingStrike|wireDone|yard|yard06",
        "HAESOL-MAIN-1|mapEdge|0,0,0|0,0,0|117,23,47,44,98,38,112,30,137,23|600,400,L|archive|arrived|askedLate|boardsAcross|boardsOff|borrowed|bridge|cartAcross|closed|compared|count|dialled|draft|dutyMeal|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastMiss|eastOpen|eastSwap|eastTape|eastWait|fed|firstLock|freight|guide|gunwoo|handFree|handGap|handles|hangar|limitKnown|modern|opened|paperPlan|planSeen|portBack|powerOff|railEnd|rejoined|released|rescued|rudder|sent|shelfSeen|shieldWalk|sideDoor|signed|sleeveDash|swallow|ticket|toolsSeen|trace|valve|vest|watch2|wings|wingStrike|wireDone|yard|yard06",
        "HAESOL-MAIN-1|mapEdge|2,0,0|0,0,0|107,23,87,44,98,38,112,30,137,23|600,400,L|archive|arrived|boardsAcross|boardsOff|borrowed|bridge|cartAcross|closed|cloth|compared|count|dialled|draft|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastOpen|eastSwap|eastTape|fed|firstLock|freight|guide|gunwoo|handFree|handles|hangar|hold|limitKnown|medicine|mirrorDone|modern|opened|paperPlan|planSeen|portBack|powerOff|railEnd|rejoined|released|rescued|ropeWalk|rudder|sent|sharedLoss|shelfSeen|sideDoor|signed|sleeveDash|spill|swallow|ticket|toolsSeen|trace|valve|vent|vest|watch1|wings|wingStrike|wireDone|yard|yard06"
    };
    static void LoadMap(int route,bool walking,int order){
        demoFile=Path.Combine(Path.GetTempPath(),"flight-"+Guid.NewGuid()+".sav");
        var rows=MapFixtures[route].Split('|');
        if(walking)rows[1]="walk";
        string old=demoFile+".haesol-main-06";
        File.WriteAllLines(old,rows);
        var original=File.ReadAllBytes(old);
        NewHost();ExpectText("이전 본편");InputMain("1");
        if(walking){VerifyMain(run.OnFoot,"06 walk");InputMain("ok");}
        FlyChecks(route,walking?"06-walk":"06-map",order);
        VerifyMain(File.Exists(demoFile+".haesol-main-10")&&original.SequenceEqual(File.ReadAllBytes(old)),"06 overwrite");
    }
    static void FlyChecks(int route,string origin,int order){
        string hp=run.CampaignHeader()[4],bag=run.mainPack.Data,active=run.ActiveCrew;
        int oldWatch=run.reserve.Id;
        ExpectText("조선소 도면");InputMain("1 1");
        var pending=new List<string>{"ridgeRead","holesRead","palmRead"};
        string[] clues=pending.ToArray();
        foreach(char digit in new[]{"012","021","102","120","201","210"}[order]){
            string clue=clues[digit-'0'];
            InputMain((pending.IndexOf(clue)+1).ToString());pending.Remove(clue);
            VerifyMain(run.scene==clue&&run.ChartComplete==(pending.Count==0),"chart "+clue);
            if(clue=="holesRead")ExpectText("여덟 구멍");
            ResumeMain();InputMain("1");
        }
        ExpectText("남의 집");InputMain("1 1");ExpectText("네 모서리");ResumeMain();
        InputMain("1 1 1");ExpectText("오로라호");InputMain("1");ResumeMain();
        VerifyMain(run.ByCrewId().Length==5&&run.Has("boardsOn")&&!run.Has("boardsOff")&&run.Has("liftMounted")&&run.Has("widthMark"),"mount");
        InputMain("1");ResumeMain();ExpectText("여섯 번째");
        VerifyMain(run.reserve.Id==oldWatch&&run.secondReserve.Id==5&&active==run.ActiveCrew&&run.Has("sleeveDash"),"sixth");
        string all=run.CampaignHeader()[4];
        if(origin=="06-map"&&route==0&&order==0){
            for(int first=0;first<5;first++)for(int other=first+1;other<6;other++){
                InputMain("2 "+(first+1)+" "+other);ResumeMain();
                VerifyMain(run.reserve.Id==first&&run.secondReserve.Id==other&&run.survivors.Length==4
                    &&run.CampaignHeader()[4]==all&&!Inspect().Contains("오로라호 획득"),"bench pair");
            }
            InputMain("2 1 6");ResumeMain();
            VerifyMain(run.CampaignHeader()[4]==all,"cancel bench");
        }
        if(route%2==1){
            InputMain("2 1");ResumeMain();InputMain("1");ResumeMain();
            VerifyMain(run.reserve.Id==0&&run.secondReserve.Id==1&&run.survivors.Any(h=>h.Id==5),"change");
        }
        InputMain("1 1");if(route==2)InputMain("2");
        InputMain("1");if(route==1)InputMain("2 1 2 1 2 1");
        InputMain("1");ExpectText("다 탔어");ResumeMain();InputMain("1");ResumeMain();
        VerifyMain(run.Has("sleeveBag")&&!run.Has("sleeveDash"),"single sleeve");
        InputMain("1");ExpectText(route==1?"줄을 두 번":"등받이를 두 번");
        InputMain("1 1 1");ResumeMain();InputMain("i");ExpectText("야간반 소매");InputMain("back");
        if(origin=="fresh")CaptureMain("-air");
        if(route==1||route==2){
            foreach(int x in route==1?new[]{300,860}:new[]{860,300}){
                WalkTo(x,x==300?420:300);InputMain("ok");ExpectText(x==300?"수리비":"양말");InputMain("1");
                ResumeMain();InputMain("ok");ExpectText("태엽을 감는다");InputMain("2");
            }
        }
        if(route==3){Inspect();run.Click(842,634);ExpectText("태엽을 감는다");}
        else InputMain("ok");
        InputMain("1 1");ResumeMain();ExpectText("시원지");
        if(route==3){WalkTo(345,325);InputMain("ok 1");}
        WalkTo(1000,445);if(origin=="fresh")CaptureMain("-river");
        InputMain("ok 1");ResumeMain();ExpectText("하나 받으면");InputMain("1");ResumeMain();ExpectText("유리관");
        VerifyMain(run.Has("onShingle")&&!run.Airborne&&run.survivors.Length==4&&run.ByCrewId().Length==6
            &&all.StartsWith(hp+",")&&all==run.CampaignHeader()[4]&&bag==run.mainPack.Data&&run.Has("routeSet"),"flight");
        SongChecks(route,origin,order);
        Console.WriteLine("FLIGHT PASS "+origin+" "+route+" order "+order);
    }
    static readonly string[] GlassFixtures={
        "HAESOL-MAIN-1|glassStart|1,0,0|0,0,0|107,23,87,44,98,38,112,30,137,23,98,33|1000,445,R|archive|arrived|askedLate|bench5|boardsAcross|boardsOn|borrowed|bridge|cartAcross|cloth|compared|count|dialled|draft|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastMiss|eastOpen|eastSwap|eastTape|eastWait|fed|firstLock|freight|glideHit|gunwoo|handFree|handGap|handles|hangar|holesRead|laterRetry|liftMounted|liftOff|limitKnown|lunch|modern|noteReturned|onShingle|opened|palmRead|paperPlan|pilotSigned|planSeen|portBack|powerOff|railEnd|rejoined|released|rescued|retryFlag|ridgeRead|riverSky|routeSet|rudder|sent|shelfSeen|shieldWalk|sideDoor|signed|sleeveBag|swallow|ticket|toolsSeen|trace|turnedNote|valve|vest|wallPlan|watch0|widthMark|wings|wingStrike|wireDone|yard|yard06",
        "HAESOL-MAIN-1|glassStart|0,0,0|0,0,0|117,23,87,44,98,38,112,30,137,23,98,33|1000,445,R|archive|arrived|bench1|boardsAcross|boardsOn|borrowed|bridge|cartAcross|cloudView|compared|count|deckRope|deckSeat|deckWindow|dialled|draft|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastOpen|eastSwap|eastTape|fed|firstLock|freight|gunwoo|handFree|handles|hangar|hold|holesRead|liftMounted|liftOff|limitKnown|lunch|margin|medicine|modern|onShingle|opened|palmRead|paperPlan|pilotSigned|planSeen|portBack|powerOff|rack|railEnd|railView|rejoined|released|rescued|ridgeRead|riverSky|ropeWalk|routeSet|rudder|sent|sharedLoss|shelfSeen|sideDoor|signed|sleeveBag|spill|swallow|ticket|toolsSeen|trace|valve|vent|vest|wallPlan|watch0|widthMark|wings|wingStrike|wireDone|yard|yard06",
        "HAESOL-MAIN-1|glassStart|0,0,0|0,0,0|117,23,47,44,98,38,112,30,137,23,98,33|1000,445,R|archive|arrived|askedLate|bench5|boardsAcross|boardsOn|borrowed|bridge|cartAcross|circleSeen|closed|cloudView|compared|count|dialled|draft|dutyMeal|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastMiss|eastOpen|eastSwap|eastTape|eastWait|fed|firstLock|freight|guide|gunwoo|handFree|handGap|handles|hangar|holesRead|liftMounted|liftOff|limitKnown|modern|onShingle|opened|palmRead|paperPlan|pilotSigned|planSeen|portBack|powerOff|railEnd|railView|rejoined|released|rescued|ridgeRead|riverSky|routeSet|rudder|sent|shelfSeen|shieldWalk|sideDoor|signed|sleeveBag|swallow|ticket|toolsSeen|trace|valve|vest|wallPlan|watch2|widthMark|wings|wingStrike|wireDone|yard|yard06",
        "HAESOL-MAIN-1|glassStart|2,0,0|0,0,0|107,23,87,44,98,38,112,30,137,23,98,33|1000,445,R|archive|arrived|bench1|bendView|boardsAcross|boardsOn|borrowed|bridge|cartAcross|closed|cloth|compared|count|dialled|draft|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastOpen|eastSwap|eastTape|fed|firstLock|freight|guide|gunwoo|handFree|handles|hangar|hold|holesRead|liftMounted|liftOff|limitKnown|medicine|mirrorDone|modern|onShingle|opened|palmRead|paperPlan|pilotSigned|planSeen|portBack|powerOff|railEnd|rejoined|released|rescued|ridgeRead|riverSky|ropeWalk|routeSet|rudder|sent|sharedLoss|shelfSeen|sideDoor|signed|sleeveBag|spill|swallow|ticket|toolsSeen|trace|valve|vent|vest|wallPlan|watch0|widthMark|wings|wingStrike|wireDone|yard|yard06"
    };
    static void RestoreGlass(int route,string start){
        demoFile=Path.Combine(Path.GetTempPath(),"song-"+Guid.NewGuid()+".sav");
        var rows=GlassFixtures[route].Split('|');rows[1]=start;
        if(start=="shingleLanding")rows=rows.Where(r=>r!="onShingle").ToArray();
        string saved=demoFile+".haesol-main-07";
        File.WriteAllLines(saved,rows);
        var original=File.ReadAllBytes(saved);
        NewHost();ExpectText("이전 본편");InputMain("1");
        if(start=="shingleLanding"){ExpectText("엔진이 멎는다");InputMain("1");}
        if(start!="glassStart"){ExpectText("하나 받으면");InputMain("1");}
        SongChecks(route,start,route);
        VerifyMain(File.Exists(demoFile+".haesol-main-10")&&original.SequenceEqual(File.ReadAllBytes(saved)),"07 overwrite");
    }
    static void VisitHome(bool reed){
        WalkTo(reed?1030:235,400);InputMain(reed?"ok 1 1":"ok 1 1 1");
    }
    static void SongChecks(int route,string origin,int order){
        string hp=run.CampaignHeader()[4],watch=run.WaitingCrew,bag=run.mainPack.Data;
        bool reed=(route&1)!=0,right=route>=2;
        ExpectText("둘을 받으면");InputMain("1");ExpectText("산이 떨어진다");
        InputMain(route==1?"2 1 1 1":"1 1 1");
        if(route!=0){WalkTo(625,330);InputMain(route==1?"ok 2 1":"ok 1 1");}
        VisitHome(reed);ResumeMain();VisitHome(!reed);
        VerifyMain(run.MetBoth&&run.Has("reedLine")==reed&&run.Has("adze")!=reed,"tool");
        int[,] sites={{225,400},{640,320},{1055,400}};
        foreach(char c in new[]{"012","021","102","120","201","210"}[order]){
            int n=c-'0';WalkTo(sites[n,0],sites[n,1]);InputMain("ok 1");ResumeMain();
            InputMain("ok");VerifyMain(run.OnFoot,"duplicate survey");
        }
        WalkTo(640,475);InputMain("ok 1 1 1 1");
        if(origin=="glassStart"){
            int a=run.reserve.Id,b=run.secondReserve.Id;
            InputMain("2 3 3");ResumeMain();
            VerifyMain(run.reserve.Id==2&&run.secondReserve.Id==3&&run.CampaignHeader()[4]==hp,"ford reshuffle");
            InputMain("2 "+(a+1)+" "+(b>a?b:b+1));ResumeMain();
            VerifyMain(run.WaitingCrew==watch,"restore watch");
        }
        InputMain("1");ExpectText("둑 위");ResumeMain();
        if(origin=="fresh")CaptureMain("-ford");
        if(!reed){
            if(route==0){InputMain("2 1");ResumeMain();VerifyMain(run.WaitingCrew==watch,"retry");InputMain("1");}
            InputMain("1");
        }
        ExpectText("뿔에 감긴 끈");
        if(route==1){InputMain("3 1 1");ExpectText("깨진 손잡이");}
        if(right)InputMain("2 1 1 2");else InputMain("1");
        VerifyMain(run.Has("ropeOff")&&run.Has("exhausted")==right,"exit");
        InputMain("1 1");WalkTo(640,400);InputMain(right?"ok 2 1":"ok 1 1");ResumeMain();
        VerifyMain(run.Has("rightFirst")==right&&run.Has("leftFirst")!=right&&!run.BothJobs,"job order");
        WalkTo(right?1040:240,400);InputMain("ok");VerifyMain(run.OnFoot,"job reset");
        WalkTo(right?240:1040,400);InputMain("ok 1");WalkTo(640,400);InputMain("ok 1 1 1");
        VerifyMain(run.BothJobs&&run.Has("riverCircleErased")&&run.Has("wallPlan")&&!run.FreeSail,"tide");
        if(route!=0){
            WalkTo(210,400);InputMain("ok");ExpectText("익힌");InputMain("1");
            WalkTo(465,400);InputMain("ok");ExpectText(right?"건너편":"진흙");InputMain("1");
        }else if(origin=="glassStart"){
            WalkTo(210,400);InputMain("ok");ExpectText("빈 도토리");InputMain("1");
        }
        WalkTo(920,400);InputMain("ok");
        InputMain(route==2?"2 2 1":"1");
        InputMain("1 1 1 1");ExpectText("쐐기 여덟");ResumeMain();
        if(origin=="fresh")CaptureMain("-cuts");
        VerifyMain(!run.FreeSail&&!run.Has("pilotCone")&&!Inspect().Contains("아라"),"early route");
        InputMain("1 1 tab");ExpectText("네 구멍");ExpectText("여덟 구멍");ExpectText("여덟 쐐기");
        InputMain("back i");ExpectText("야간반 소매");InputMain("back");
        WalkTo(970,400);InputMain("ok 1");VerifyMain(!run.FreeSail,"early chart");InputMain("1");
        ExpectText("자유 항해");ResumeMain();
        if(origin=="fresh")CaptureMain("-routes");
        if(route!=0){
            InputMain("1 2 2");
            if(right){
                InputMain("3 1");ExpectText("서기 500년 해솔항");ResumeMain();InputMain("1 2");
                if(route==3){
                    InputMain("4");ExpectText("1000년 · 동벽");ResumeMain();
                    InputMain("1 2 4");ExpectText("2000년 · 동벽");ResumeMain();
                    InputMain("1 2");
                }
            }
            InputMain("2 1");WalkTo(735,400);InputMain("ok 2 1");ResumeMain();
            InputMain("ok");VerifyMain(!Inspect().Contains("솔방울을 내민다"),"duplicate seed");InputMain("1");
            WalkTo(1010,400);InputMain("ok");
        }
        InputMain("1 1");ResumeMain();ExpectText("어디서 기다릴래");
        VerifyMain(Inspect().Contains("회상")==right,"farewell");
        InputMain("1");ExpectText("아라 아래 부두");ResumeMain();
        VerifyMain(run.FreeSail&&run.Has("araBound")&&run.Has("seedHeld")== (route!=0)
            &&run.WaitingCrew==watch&&run.survivors.Length==4&&run.ByCrewId().Length==6
            &&run.CampaignHeader()[4]==hp&&run.mainPack.Data==bag&&run.Has("sleeveBag"),"river inventory");
        AraChecks(order,origin);
        Console.WriteLine("SONG PASS "+origin+" "+route+" order "+order);
    }
        static readonly string[] AraFixtures={
        "HAESOL-MAIN-1|araPier|1,0,0|0,0,0|107,23,87,44,98,38,112,30,137,23,98,33|970,400,R|adze|araBound|archive|arrived|askedLate|atFord|bench5|blackBank|boardsAcross|boardsOn|borrowed|bridge|cartAcross|chartOpen|cloth|compared|count|cutSill|dialled|draft|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastMiss|eastOpen|eastSwap|eastTape|eastWait|fed|firstLock|freight|glideHit|gunwoo|handFree|handGap|handles|hangar|herdGone|holesRead|hungGate|laterRetry|leftFirst|liftMounted|liftOff|limitKnown|lunch|modern|noteReturned|onShingle|opened|palmRead|paperPlan|pilotCone|pilotSigned|planSeen|portBack|powerOff|railEnd|reedHome|rejoined|released|rescued|retryFlag|ridgeRead|riverCircleErased|riverSky|riverSong|ropeOff|routeSet|rudder|seaBank|sent|shelfSeen|shieldWalk|sideDoor|signed|sleeveBag|swallow|ticket|tideDone|toolsSeen|trace|turnedNote|valve|vest|wallPlan|watch0|wedgePrint|whiteBank|whiteHome|widthMark|wings|wingStrike|wireDone|yard|yard06",
        "HAESOL-MAIN-1|araPier|0,0,0|0,0,0|117,23,87,44,98,38,112,30,137,23,98,33|1010,400,R|araBound|archive|arrived|atFord|bench1|blackBank|boardsAcross|boardsOn|borrowed|bridge|cartAcross|chartOpen|cloudView|compared|count|cutSill|deckRope|deckSeat|deckWindow|dialled|draft|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastOpen|eastSwap|eastTape|fed|firstLock|freight|gunwoo|handFree|handles|hangar|herdGone|herdSeen|hold|holesRead|hungGate|jarBroken|leftFirst|liftMounted|liftOff|limitKnown|lunch|margin|matBack|matSeen|medicine|modern|onShingle|opened|palmRead|paperPlan|pilotCone|pilotSigned|planSeen|portBack|powerOff|rack|railEnd|railView|reedHome|reedLine|rejoined|released|rescued|ridgeRead|riverCircleErased|riverSky|riverSong|ropeOff|ropeWalk|routeSet|rudder|seaBank|seedHeld|sent|sharedLoss|shelfSeen|sideDoor|signed|sleeveBag|spill|swallow|ticket|tideDone|toolsSeen|trace|valve|vent|vest|wallPlan|watch0|wedgePrint|whiteBank|whiteHome|widthMark|wings|wingStrike|wireDone|yard|yard06",
        "HAESOL-MAIN-1|araPier|0,0,0|0,0,0|117,23,47,44,98,38,112,30,137,23,98,33|1010,400,R|adze|araBound|archive|arrived|askedLate|atFord|bench5|blackBank|boardsAcross|boardsOn|borrowed|bridge|cartAcross|chartOpen|circleSeen|closed|cloudView|compared|count|cutSill|dialled|draft|dutyMeal|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastMiss|eastOpen|eastSwap|eastTape|eastWait|exhausted|fed|firstLock|freight|guide|gunwoo|handFree|handGap|handles|hangar|herdGone|herdSeen|holesRead|hungGate|jarBroken|leftSource|liftMounted|liftOff|limitKnown|matBack|matSeen|modern|onShingle|opened|palmRead|paperPlan|pilotCone|pilotSigned|planSeen|portBack|powerOff|railEnd|railView|reedHome|rejoined|released|rescued|ridgeRead|rightFirst|riverCircleErased|riverSky|riverSong|ropeOff|routeSet|rudder|seaBank|seedHeld|sent|shelfSeen|shieldWalk|sideDoor|signed|sleeveBag|swallow|ticket|tideDone|tiredHorn|toolsSeen|trace|valve|vest|wallPlan|watch2|wedgePrint|whiteBank|whiteHome|widthMark|wings|wingStrike|wireDone|yard|yard06",
        "HAESOL-MAIN-1|araPier|2,0,0|0,0,0|107,23,87,44,98,38,112,30,137,23,98,33|1010,400,R|araBound|archive|arrived|atFord|bench1|bendView|blackBank|boardsAcross|boardsOn|borrowed|bridge|cartAcross|chartOpen|closed|cloth|compared|count|cutSill|dialled|draft|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastOpen|eastSwap|eastTape|exhausted|fed|firstLock|freight|guide|gunwoo|handFree|handles|hangar|herdGone|herdSeen|hold|holesRead|hungGate|jarBroken|leftSource|liftMounted|liftOff|limitKnown|matBack|matSeen|medicine|mirrorDone|modern|onShingle|opened|palmRead|paperPlan|pilotCone|pilotSigned|planSeen|portBack|powerOff|railEnd|reedHome|reedLine|rejoined|released|rescued|ridgeRead|rightFirst|riverCircleErased|riverSky|riverSong|ropeOff|ropeWalk|routeSet|rudder|seaBank|seedHeld|sent|sharedLoss|shelfSeen|sideDoor|signed|sleeveBag|spill|swallow|ticket|tideDone|tiredHorn|toolsSeen|trace|valve|vent|vest|wallPlan|watch0|wedgePrint|whiteBank|whiteHome|widthMark|wings|wingStrike|wireDone|yard|yard06"
    };
    static void RestoreAra(int i,string start){
        demoFile=Path.Combine(Path.GetTempPath(),"ara-"+Guid.NewGuid()+".sav");
        var rows=AraFixtures[i%4].Split('|');rows[1]=start;
        if(start=="wayChart"||start=="araReady")rows=rows.Where(x=>x!="araBound").ToArray();
        string file=demoFile+".haesol-main-08";
        File.WriteAllLines(file,rows);
        var bytes=File.ReadAllBytes(file);
        NewHost();ExpectText("이전 본편");InputMain("1");
        if(start=="wayChart"){
            if(i==0)InputMain("2 4 1");
            InputMain("1 1");
        }
        if(start=="araReady")InputMain("1");
        if(start!="araPier"){ExpectText("어디서 기다릴래");InputMain("1");}
        AraChecks(i,start);
        VerifyMain(bytes.SequenceEqual(File.ReadAllBytes(file))&&File.Exists(demoFile+".haesol-main-10"),"08 overwrite");
    }
    static void AraChecks(int i,string origin){
        string hp=run.CampaignHeader()[4],watch=run.WaitingCrew;
        bool seed=run.Has("seedHeld");
        ExpectText("아라 아래 부두");InputMain("1");
        VerifyMain(!run.Has("pilotCone")&&run.Has("coneAfloat"),"afloat");
        InputMain("1");CaptureMain("-city");InputMain("1");
        if(i%3==0){for(int t=0;t<260;t++)run.Tick(.05f);}
        else InputMain(i%3==1?"1 1 2":"2 1 2");
        ExpectText("목요일");InputMain("1");
        if(i%3!=0){ExpectText("수염");InputMain("1");}
        InputMain("1");ExpectText(seed?"한 칸":"안 빠졌네");ResumeMain();
        VerifyMain(run.Has("pilotCone")&&!run.Has("coneAfloat")&&run.Has("seedHeld")==seed,"return cone");
        InputMain("1");ExpectText("삼천 년");InputMain("1 1");ResumeMain();
        VerifyMain(run.Has("metMira"),"mira");
        int count=0;
        foreach(char stop in new[]{"ABC","ACB","BAC","BCA","CAB","CBA"}[i%6]){
            if(stop=='A'){
                WalkTo(190,390);InputMain(i%2==0?"ok 1 1":"ok 2 1");InputMain("ok");ExpectText("저쪽");InputMain("1");
            }else if(stop=='B'){
                WalkTo(500,320);InputMain("ok 1 1 ok");ExpectText("나란하다");InputMain("1");
            }else{
                WalkTo(780,435);InputMain("ok 1");WalkTo(480,330);InputMain("ok 1");ResumeMain();
                InputMain("1 ok");ExpectText("손부채질");InputMain("1");
                if(i%2==1){
                    WalkTo(795,430);InputMain("ok 1 1 1 2 1 ok");ExpectText("맨발");InputMain("1");
                    WalkTo(1080,330);InputMain("ok 1 2 4 1 1 1");
                    VerifyMain(run.OnFoot&&run.Has("lowerPier"),"return visit");
                }
                WalkTo(175,420);InputMain("ok 1");
            }
            VerifyMain(run.Prints==++count&&run.FreeSail,"print");
        }
        CaptureMain("-prints");WalkTo(1070,330);InputMain("ok");
        if(i%2==1)InputMain("2 2 1 1");
        InputMain("1");VerifyMain(!run.FreeSail&&run.Has("lastBoat")&&run.Has("blankTube")&&run.Has("captainList")&&run.Has("beanEaten")== (i%2==1),"last ship");
        InputMain("1 1 2 1 1 1 1 1");ExpectText("차례");CaptureMain("-mirror");
        if(i%2==1){
            InputMain("1 1 1 1");ExpectText("배워요");InputMain("1 1 1 1 1 2 1");ResumeMain();
            ExpectText("아직 아무도");InputMain("1 1 1 3 1 1 1 1");ExpectText("마지막 행동을 방어로");
            InputMain("2 2 1");
        }
        InputMain("4 1 1");ResumeMain();InputMain("1 2");ExpectText("셋째");InputMain("1 1 1");
        ExpectText("해저 단층");ResumeMain();
        VerifyMain(run.Has("drained")&&run.Has("sleeveBag")&&run.Has("riverCircleErased")&&run.WaitingCrew==watch&&run.ByCrewId().Length==6&&hp==run.CampaignHeader()[4],"practice carry");
        BoatChecks(i,origin);
        Console.WriteLine("ARA PASS "+origin+" "+i);
    }
        static readonly string[] BoatRows={
        "HAESOL-MAIN-1|quakePier|1,0,0|0,0,0|107,23,87,44,98,38,112,30,137,23,98,33|1070,330,R|adze|araBound|archive|arrived|askedLate|atFord|bench5|blackBank|blankTube|boardsAcross|boardsOn|borrowed|bridge|captainList|cartAcross|chartOpen|classPrint|clinicPrint|cloth|compared|copiedGuard|count|cutSill|dialled|did1|did2|did3|did4|draft|drained|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastMiss|eastOpen|eastSwap|eastTape|eastWait|fed|firstLock|freight|glideHit|gunwoo|handFree|handGap|handles|hangar|herdGone|holesRead|hungGate|inAra|lastBoat|late1|laterRetry|leftFirst|lessonLocked|liftMounted|liftOff|limitKnown|lunch|metMira|modern|noteReturned|onShingle|opened|palmRead|paperPlan|paperWay|pierPrint|pilotCone|pilotSigned|planSeen|portAra|portBack|powerOff|railEnd|reedHome|rejoined|released|rescued|retryFlag|ridgeRead|riverCircleErased|riverSky|riverSong|ropeOff|routeSet|rudder|sawCity|seaBank|sent|shelfSeen|shieldWalk|sideDoor|signed|sleeveBag|socks|swallow|ticket|tideDone|toolsSeen|trace|turnedNote|valve|vest|wallPlan|watch0|wedgePrint|wheelView|whiteBank|whiteHome|widthMark|wings|wingStrike|wireDone|yard|yard06",
        "HAESOL-MAIN-1|quakePier|0,0,0|0,0,0|117,23,87,44,98,38,112,30,137,23,98,33|1070,330,R|araBound|archive|arrived|atFord|beanEaten|bench1|blackBank|blankTube|boardsAcross|boardsOn|borrowed|bridge|captainList|cartAcross|chartOpen|classPrint|clinicPrint|cloudView|compared|copiedGuard|count|cutSill|deckRope|deckSeat|deckWindow|dialled|did2|did3|did4|did5|draft|drained|dryPaper|east|eastAnswered|eastBack|eastHatch|eastHull|eastLog|eastOpen|eastSwap|eastTape|fed|firstLock|foldRoof|freight|gunwoo|handFree|handles|hangar|helpGuard|herdGone|herdSeen|hold|holesRead|hungGate|inAra|jarBroken|lastBoat|late2|leftFirst|leftSource|lessonLocked|liftMounted|liftOff|limitKnown|lunch|margin|matBack|matSeen|medicine|metMira|miraShield|mirrorRetry|modern|onShingle|opened|palmRead|paperPlan|pedals|pierPrint|pilotCone|pilotSigned|planSeen|portAra|portBack|powerOff|rack|railEnd|railView|redRoofs|reedHome|reedLine|rejoined|released|rescued|ridgeRead|riverCircleErased|riverSky|riverSong|ropeOff|ropeWalk|routeSet|rudder|saltPlate|sawCity|seaBank|seedHeld|sent|sharedLoss|shelfSeen|sideDoor|signed|sleeveBag|socks|spill|swallow|ticket|tideDone|toolsSeen|trace|valve|vent|vest|wallPlan|watch0|wedgePrint|wheelView|whiteBank|whiteHome|widthMark|wings|wingStrike|wireDone|yard|yard06"
    };
    static void FromSchool(int route,string start){
        demoFile=Path.Combine(Path.GetTempPath(),"boat-"+Guid.NewGuid()+".sav");
        string file=demoFile+".haesol-main-09";
        var rows=BoatRows[route%2].Split('|');rows[1]=start;
        if(start=="mirrorTurn"){
            string actor=route%2==0?"did1":"did2";
            rows=rows.Where(x=>x!="drained"&&x!=actor&&x!="copiedGuard")
                .Concat(new[]{"copiedHit","inCircle"}).ToArray();
        }
        File.WriteAllLines(file,rows);
        var bytes=File.ReadAllBytes(file);
        NewHost();ExpectText("이전 본편");InputMain("1");
        if(start=="mirrorTurn"){
            ExpectText("마지막 행동");InputMain("2 2 1 1 1 1 2 1");
        }
        if(start=="mirrorTurn"||start=="drain"){ExpectText("물때");InputMain("1");}
        if(start!="quakePier")InputMain("1");
        BoatChecks(route,start);
        VerifyMain(bytes.SequenceEqual(File.ReadAllBytes(file))&&File.Exists(demoFile+".haesol-main-10"),"09 overwrite");
    }
    static void BoatChecks(int route,string origin){
        string hp=run.CampaignHeader()[4],watch=run.WaitingCrew;
        string[] keep={"paperWay","redRoofs","dryPaper","beanEaten","seedHeld","foldRoof","lastBoat","sleeveBag","riverCircleErased","blankTube"};
        bool[] before=keep.Select(run.Has).ToArray();
        bool anchor=(route%4)<2;
        ExpectText("해저 단층");InputMain("1");ExpectText("여덟");InputMain("1");ExpectText("낙수 중지");
        InputMain("1");ExpectText("도윤 · 해주 · 건우 · 다혜");ExpectText("나래 · 미라");CaptureMain("-split");
        InputMain("1");ExpectText(FerryBell);ExpectText("어깨가 한 번");
        InputMain(anchor?"1":"2");ExpectText(anchor?"계선주":"뒤틀린");
        VerifyMain(!run.Has("captainList")&&run.Has("listAfloat")&&!Inspect().Contains("재도전"),"lost paper");
        ResumeMain();InputMain("1 1");ExpectText("부두 방송");InputMain("1");ResumeMain();
        ExpectText("돛줄을 건다");VerifyMain(run.Has("boatRestored")&&run.Has("captainList")&&!run.Has("listAfloat"),"restore");
        InputMain("1 1");ExpectText("스물아홉");InputMain("1");ExpectText("서른하나");CaptureMain("-roll");
        InputMain("1");ExpectText(FerryBell);ExpectText("늘어진");ResumeMain();
        VerifyMain(!Inspect().Contains("종추"),"early source");
        InputMain("1");ExpectText(FerryBell);ExpectText("입을 꼭");InputMain("1 1");ResumeMain();
        ExpectText("미라의 손 안");CaptureMain("-weight");
        VerifyMain(run.Has("rollChecked")&&run.Has("boatSafe")&&run.Has("captainList")&&!run.FreeSail
            &&run.Has("blankTube")&&run.Has("sleeveBag")&&run.Has("riverCircleErased")
            &&before.SequenceEqual(keep.Select(run.Has))&&run.WaitingCrew==watch&&run.CampaignHeader()[4]==hp,"passengers");
        Console.WriteLine("BOAT PASS "+origin+" "+route);
    }
    public static void RunCampaignChecks(){
        for(int b=0;b<4;b++)foreach(var start in new[]{"mirrorTurn","drain","afterDrop","quakePier"})FromSchool(b,start);
        for(int i=0;i<6;i++)foreach(var s in new[]{"wayChart","araReady","beforeAra","araPier"})RestoreAra(i,s);
        for(int i=3;i>=0;i--)
            foreach(string start in new[]{"glassStart","pineRoll","shingleLanding"})RestoreGlass(i,start);
        for(int i=0;i<4;i++){
            RunMain(i);TestPier(i,false);SwitchboardChecks(i,"fresh");
            TestPier(i,true);SwitchboardChecks(i,"pier");
            SwitchboardChecks(i,"return");SwitchboardChecks(i,"desk");
            foreach(string start in new[]{"walk","wireCut","archiveLimit"})ResumeWire(i,start);
            RailChecks(i,false);RailChecks(i,true);
            LoadYard(i,false);LoadYard(i,true);
            for(int o=0;o<6;o++){LoadMap(i,false,o);LoadMap(i,true,o);}
        }
    }
#if !UNITY_5_3_OR_NEWER
    public static int Main(){
        try{RunCampaignChecks();return 0;}catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
#endif
}
