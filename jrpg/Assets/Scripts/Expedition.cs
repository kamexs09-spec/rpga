using System;
using System.Linq;

public sealed partial class Chronicle
{
    static readonly string[] Ports={"미렌항","백야 산성","왕도","바람섬 종탑","열세 번째 자정"};
    static readonly int[] MapX={278,326,752,1006,1065},MapY={450,155,284,518,124};
    static readonly int[] RelicPort={0,1,3,1,4,0,2,3}, RelicEra={3,3,4,4,0,1,3,2};
    static readonly int[] Years={400,600,620,640,740};
    static readonly string[] Age={"원시","마법","중세","현재","미래"};
    static readonly string[] Land={"Origins","Arcana","Harbor","Morning","Highlands"};
    static readonly string[] Report={
        "집채만 한 짐승들이 얕은 여울을 건넌다. 물가에 놓인 돌에는 제비의 발자국이 있다.",
        "공중에 매달린 시간 수정마다 저마다 다른 해가 저문다. 마법사들은 그 빛을 모은다.",
        "파수기가 돌아다니는 거리. 왕실의 도장이 찍힌 수문 봉쇄령이 벽마다 나붙었다.",
        "살아남은 항구에 첫 배가 들어온다. 그러나 내륙의 시계탑은 하나씩 멈춰 간다.",
        "어떤 주파수에도 답이 없다. 끝없는 물결 위로 무너진 석벽의 끝만 남아 있다."
    };
    static readonly string[] Clue={
        "현재, 등대 불빛이 가리키는 계단","현재, 산성 벽화의 열두 번째 눈금",
        "미래, 바람섬에서 가장 오래된 나무","미래, 산꼭대기에 놓인 닻줄 아래",
        "원시, 자정의 균열에서 떨어진 별","마법 전성기, 미렌항의 첫 항해 일지",
        "현재, 수도에서 단 하루만 발행된 신문","중세, 바람섬의 메아리 없는 종"
    };
    void Fly(int destination) {
        if(port!=destination) Travel();
        port=destination; Save();
    }
    void Search() {
        for(int i=0;i<recruit;i++) {
            if(RelicPort[i]==port && RelicEra[i]==era && !cast[i].OwnsRelic) {
                cast[i].Equipped=true;
                cast[i].Recover();
                Say(cast[i].Name+"의 최강 장비 발견   ·   "+cast[i].Relic+" 장착");
                Cue("victory"); Save(); return;
            }
        }
        Say("제비가 남긴 흔적이 없습니다. 동료 창에서 장비 단서를 살펴보세요.");
    }
    void Visit() {
        c.Image(Land[era],0,0,1280,720);
        Dust();
        for(int i=0;i<4;i++) {
            c.Shadow(468+120*i,485,44,12);
            Actors.Draw(c,line[i],468+120*i,485,2.8f,"idle",(time+i*.2f)%1);
        }
        Panel(36,528,1208,157);
        c.Text(Years[era]+"년    "+Age[era]+"   /   "+Ports[port],69,555,830,36,23,Gold,0,true);
        c.Text(Report[era],69,602,865,50,19,White);
        Button("흔적 조사",969,550,238,46,Search);
        Button("제비호로 귀환",969,607,238,46,()=>Switch(View.Atlas));
        Tools();
        if(port==0) Button("마을 탐험",694,89,120,42,EnterHarbor,false,16);
        Button("필드 전투",834,89,135,42,OpenField,true,16);
    }
    void Atlas() {
        c.Image("Atlas",0,0,1280,720);
        c.Rect(0,0,1280,720,"#07112C28");
        int target=(chapter-11)/2;
        int year=new[]{0,1,3,2,4}[target];
        Panel(22,20,586,69);
        c.Text("제비호",41,23,108,59,23,Gold,0,true,true);
        c.Text("다음 행선지    "+Years[year]+"년   /   "+Ports[target],154,23,430,59,20,White,0,true);
        for(int i=0;i<5;i++) {
            int k=i;
            float x=MapX[i],y=MapY[i];
            c.Diamond(x,y,13,k==target?Gold:White);
            c.Diamond(x,y,8,Ink);
            Button(Ports[k],x-89,y+17,178,42,()=>Fly(k),port==k,17);
        }
        EnemyArt.Draw(c,3,MapX[port],MapY[port]-11+Sin(time*2)*4,1.2f,"idle",time%1);
        Panel(20,604,1240,98);
        for(int i=0;i<5;i++) {
            int k=i;
            Button(Age[i]+" "+Years[i],36+127*i,628,119,49,()=>{era=k;Travel();Save();},era==i,16);
        }
        Button("자유 탐색",686,628,132,49,()=>{Travel();Switch(View.Visit);},false,16);
        Button("모의 전투",829,628,132,49,()=>StartBattle(0,true),false,16);
        if(port==target && era==year)
            Button("착륙   ·   이야기 진행",979,628,260,49,()=>{Travel();Go(chapter+1);},true);
        else c.Text("행선지와 연도를 선택하세요.",967,621,268,64,16,Mist,1);
        Tools();
    }

    int swap=-1;
    bool showGear;
    int gearSlot;
    static readonly string[] SlotNames={"무기","방어구","투구","장신구 1","장신구 2"};

    static string BonusText(JobStats stats) {
        string text="";
        if(stats.Hp>0) text+=" HP +"+stats.Hp;
        if(stats.Mp>0) text+=" MP +"+stats.Mp;
        if(stats.Atk>0) text+=" 공격 +"+stats.Atk;
        if(stats.Mag>0) text+=" 마력 +"+stats.Mag;
        if(stats.Def>0) text+=" 방어 +"+stats.Def;
        if(stats.Spd>0) text+=" 속도 +"+stats.Spd;
        return text.TrimStart();
    }
    void GearPanel(Hero h) {
        c.Text("장비 선택",752,130,216,42,21,Gold,0,true);
        for(int i=0;i<SlotNames.Length;i++) {
            int slot=i;
            int key=h.GearAt(slot);
            string item=h.GearName(slot,key)+(key==0?"":"   ["+Hero.GearTag(slot,key)+"]");
            Button(SlotNames[slot]+"    ·    "+item,748,177+44*i,455,39,
                ()=>gearSlot=slot,gearSlot==slot,16);
        }
        c.Text(SlotNames[gearSlot]+" 교체",752,404,455,36,18,Gold,0,true);
        int y=445;
        int choices=Enumerable.Range(0,Hero.RareKey+1).Count(key=>h.Accepts(gearSlot,key));
        int step=choices==6?30:choices==5?36:45;
        for(int i=0;i<=Hero.RareKey;i++) {
            int key=i;
            if(!h.Accepts(gearSlot,key)) continue;
            string label=key==0?"해제":"["+Hero.GearTag(gearSlot,key)+"]  "+h.GearName(gearSlot,key)+"   "+BonusText(h.GearStats(gearSlot,key));
            Button(label,748,y,455,step-4,()=>{
                if(h.Equip(gearSlot,key)) Save();
            },h.GearAt(gearSlot)==key,key==Hero.RelicKey?12:15);
            y+=step;
        }
        c.Text(gearSlot>=3?"착용 중인 장신구를 선택하면 두 칸을 맞바꿉니다.":
            "불 → 번개 → 물 → 불   ·   우위 +25%   ·   같은 속성 저항 20%",741,628,472,34,15,Mist,1);
    }
    void SelectHero(int who) {
        if(swap>=0 && who!=member) {
            int other=Array.IndexOf(line,who);
            if(other>=0) line[other]=member;
            line[swap]=who;
            Save();
        }
        member=who; swap=-1;
    }
    void Crew() {
        c.Image("Atlas",0,0,1280,720);
        c.Rect(0,0,1280,720,"#01101CBE");
        Panel(28,27,1224,665);
        c.Text("승 선 부",65,51,180,52,31,Gold,0,true,true);
        c.Text("출전 "+Math.Min(recruit,line.Length)+"인   /   직업 숙련과 계승",255,55,389,46,19,Mist);
        Button("돌아가기",1060,50,150,46,()=>{showGear=false;swap=-1;Switch(parent);});
        c.Line(63,117,1212,117,1,"#AB9567");

        for(int i=0;i<recruit;i++) {
            int who=i;
            int slot=Array.IndexOf(line,i);
            string prefix=slot<0?"대기":"0"+(slot+1);
            Button(prefix+"     "+cast[i].Name+"   ·   "+Jobs.All[cast[i].JobId].Name,
                60,141+i*61,243,52,()=>SelectHero(who),member==i,17);
        }
        Hero h=cast[member];
        var stats=h.Stats;
        string experience=h.Level==Hero.MaxLevel?"최고 레벨":"다음 레벨까지 "+(h.NextExperience-h.Experience)+" EXP";
        Center("Lv. "+h.Level+"    ·    "+experience,310,124,432,33,17,Mint);
        int place=Array.IndexOf(line,member);
        c.Shadow(531,321,63,17);
        Actors.Draw(c,member,531,319,4.1f,"idle",time%1);
        Center(h.Name+"    /    "+(Jobs.Awakened(h.JobId,h.Mastered)?"각성한 ":"")+Jobs.All[h.JobId].Name,310,332,432,38,23,Gold);
        Center("HP "+stats.Hp+"     MP "+stats.Mp+"     속도 "+stats.Spd,310,379,432,30,17,White);
        Center("공격 "+stats.Atk+"     마력 "+stats.Mag+"     방어 "+stats.Def,310,411,432,30,17,White);
        Center("고유 특기   ·   "+h.Talent,310,456,432,34,17,Mint);
        Center(h.TalentDesc,310,489,432,32,15,White);
        Center(h.OwnsRelic?(h.Equipped?"장착":"보유")+"   ·   "+h.Relic:"장비 단서   ·   "+Clue[member],310,534,432,29,15,Gold);
        if(recruit>4 && place>=0)
            Button(swap==-1?"출전 동료 교체":"교체할 동료를 선택하세요",372,593,308,49,()=>swap=swap<0?place:-1,swap>=0);
        else Center(recruit<5?"다섯 번째 동료부터 교체 가능":"출전 중인 동료를 먼저 선택하세요",310,591,432,48,16,Mist);

        if(showGear) {
            GearPanel(h);
            Button("직업 보기",659,50,155,46,()=>showGear=false,false,17);
            return;
        }
        c.Text("직업 선택",752,134,216,42,21,Gold,0,true);
        c.Text("숙련   "+h.Mastered.Count+" / 8",978,134,226,42,18,Mint,2);
        int inspect=Array.IndexOf(JobList,h.JobId);
        for(int j=0;j<JobList.Length;j++) {
            string id=JobList[j]; var job=Jobs.All[id];
            bool open=Jobs.Unlocked(id,h.Mastered);
            string desc=string.Join(" + ",job.Requires.Select(q=>Jobs.All[q].Name));
            string rank=open ? h.Progress(id)==Jobs.Threshold?"완료":"미숙련" : desc;
            if(focus==buttons.Count) inspect=j;
            Button(job.Name+"     "+rank,748,188+j*46,455,40,()=>{
                if(!open) { Say(desc+" 숙련이 필요합니다."); return; }
                h.Change(id); h.Recover(); Save(); Say(h.Name+"   ·   "+job.Name+" 전직");
            },h.JobId==id,16);
        }
        var skills=Jobs.Skills(JobList[inspect],h.Mastered);
        Button("장비 관리",659,50,155,46,()=>{showGear=true;gearSlot=0;},false,17);
        string summary=Jobs.Awakened(JobList[inspect],h.Mastered)?"모든 직업 기술 계승":
            skills.Count>3?string.Join("  /  ",skills.Take(3).Select(s=>s.Name))+"  외 "+(skills.Count-3)+"개":
            string.Join("  /  ",skills.Select(s=>s.Name));
        c.Text(summary,750,560,458,35,16,Mint,1,true);
        c.Text("직업 숙련 시 마법과 능력치 보너스를 영구 획득합니다.\n모든 직업을 숙련하면 초보자가 각성합니다.",743,605,474,55,15,Mist,1);
    }
}
