using System;

public sealed partial class Chronicle
{
    sealed class Page {
        public readonly string Art, Place, Speaker, Body, Label, Action;
        public Page(string art, string place, string who, string words, string label="계속", string action="next") {
            Art=art; Place=place; Speaker=who; Body=words; Label=label; Action=action;
        }
    }
    static readonly Page[] Story={
        new Page("Harbor","640년   /   수몰된 미렌항","이안",
            "들었어? 물 밑에서 종이 울렸어. 짧게 세 번, 길게 두 번.\n스무 해 전 그날, 우리가 못 들어간 창고의 구조 신호야.","부두 탐험"),
        new Page("Harbor","640년   /   시계탑","세라",
            "멈춘 시침에 목각 제비가 걸려 있어. 예언자 아델의 글씨야.\n‘640년, 오늘 밤. 마지막 배는 산꼭대기에서 떠났다.’","제비를 돌린다"),
        new Page("Harbor","640년   /   시계탑 승강기","로엔",
            "승선부 첫 줄에 ‘아델, 승객 한 사람’이라고 쓰여 있어.\n이 승강기가 타임머신이라면… 저 종이 울리던 밤으로 돌아갈 수 있겠어.","620년으로","travel"),
        new Page("Harbor","620년   /   중세의 수문","니아   ·   잠수부",
            "거기 셋! 구경만 할 거야? 저 고철 덩어리가 수문을 붙잡고 있어!\n내가 작살로 틈을 벌릴 테니, 그 사이에 관절을 쳐!","니아와 전투","fight0"),
        new Page("Harbor","620년   /   수문 관리소","이안",
            "명령서엔 ‘첫 물결이 오기 전에 수문을 닫을 것’이라고 적혀 있어.\n그런데 수문을 닫으면 또 탑 밑에 물이 쌓여. 창고 사람들은 잠들었고…","명령대로 수문을 닫는다","choose"),
        new Page("Highlands","640년   /   멸망한 현재","니아",
            "수문을 닫았을 땐 다들 환호했어. 그런데 지금 이 닻 아래에 우리 집이 있어.\n탑이 미뤄 둔 밀물이 한꺼번에 돌아왔어. 이번엔 사람들을 먼저 깨우자.","수문으로 복귀","retry"),
        new Page("Morning","640년   /   되살아난 미렌항","로엔",
            "종을 듣고 창고에서 뛰쳐나온 사람들이 이 여관을 지었대.\n밀물에 부서진 배로 말이야. 봐, 우리 넷 몫도 장부에 달아 놨어.","산성의 미래로","travel"),
        new Page("Highlands","740년   /   산성의 선착장","니아",
            "아델이 말한 마지막 배의 닻이야. 우리 가족의 인양선이었어.\n항구 하나를 살려도 결국 대륙은 잠겼구나. 산성에 있던 사람들을 만나야 해.","640년으로","travel"),
        new Page("Highlands","640년   /   백야 산성","바스   ·   수비대장",
            "내가 봉인한 원본에는 한 줄이 더 있네. ‘밀물이 빠지면 즉시 돌려보낼 것.’\n왕실 시계국이 이 줄을 잘랐어. 내가 부하들에게 직접 정정 명령을 전하겠네.","바스와 합류"),
        new Page("Highlands","640년   /   산성 격납고","세라",
            "제비 문양을 따라왔더니 비행선이 한 척 남아 있어.\n저 날개 달린 놈부터 해치우자. 첫 네 명이 모이면 합격기를 쓸 수 있어!","산성 전투","fight1"),
        new Page("Atlas","640년   /   비행선 제비호","리타   ·   조종사",
            "빈 좌석은 무너진 조선소에 남겨 둔 친구들 몫이야. 이번엔 태우러 갈 거야.\n시계탑 승강기를 달아 놨어. 이제 어디든, 어느 시대로든 날 수 있어.","항로 선택"),
        new Page("Atlas","제비호","시원지","","","map"),
        new Page("Origins","400년   /   원시의 첫 물길","니아",
            "부족 사람들이 돌을 옮겨 두 갈래 강을 만들고 있어. 왼쪽은 마을로, 오른쪽은 바다로.\n아델의 제비가 새겨진 저 돌을 봐. 왕실 수문에선 오른쪽 길이 사라졌어.","물길을 탁본한다"),
        new Page("Atlas","제비호","마법 학당","","","map"),
        new Page("Arcana","600년   /   마법 전성기","세라",
            "탁본을 수정에 비추니 설계도가 보여. 물을 바다로 돌려보낼 여덟 개의 종이야.\n그런데 누군가 종을 떼어 내고 왕도 쪽에 시간을 빼내는 관을 달았어.","왕실 인장을 챙긴다"),
        new Page("Atlas","제비호","왕도","","","map"),
        new Page("Morning","640년   /   왕도 축제 거리","유노   ·   왕실 기록관",
            "나무에 새긴 내 칼금이 703개입니다. 신문 날짜는 전부 같고요.\n시계국장 카시르가 밀물을 태워 오늘을 반복하고 있어요. 내일을 기록하게 해 줘요.","유노와 합류"),
        new Page("Atlas","제비호","종탑","","","map"),
        new Page("Harbor","620년   /   바람섬 종탑","단   ·   순회 종지기",
            "여덟 종을 함께 울려야 물이 바다로 돌아갈 수 있어. 이제 나까지 여덟이네.\n저 제비 날개의 칼금을 봐. 저건 조수표가 아니라 최후의 구조 신호야.","단과 합류"),
        new Page("Atlas","제비호","열세 번째 자정","","","map"),
        new Page("Midnight","시간 밖   /   열세 번째 자정","세라",
            "바다가 머리 위에 있어… 승선부가 빛나고 있어. 가려진 첫 줄이 보여.\n‘640년, 전 세계 생존자 한 사람. 아델.’ 이게 그 사람이 떠나온 미래였어.","허공의 선착장"),
        new Page("Midnight","최심부   /   영원의 심장","카시르   ·   왕실 시계국장",
            "내일이 오면 수도도 언젠가는 가라앉지. 그래서 가장 행복했던 하루를 남겼다.\n지평선 너머의 작은 마을 몇 개가 그 대가라면, 너희는 거절할 수 있었을까?","최후의 결전","fight2"),
        new Page("Midnight","시간 밖   /   멈추지 않는 밀물","이안",
            "카시르는 쓰러졌어. 그런데 왜 바다가 계속 떨어지는 거지?\n…저 빛은 제비 표식이야. 모두 각자 종을 하나씩 잡아!","여덟 종을 울린다"),
        new Page("Midnight","시간 밖   /   마지막 승객","아델   ·   예언자",
            "오래 기다렸지? 너희가 물길을 열어 줘서 이제 내 차례야.\n내가 여기로 돌아온 길을 따라, 내가 살아남은 그 재앙도 계속 돌아오고 있었어.","아델의 손을 잡는다"),
        new Page("Midnight","시간 밖   /   마지막 승객","아델",
            "나의 시간선을 지우면 그 길도 닫혀. 이제 나를 구하러 오지 마.\n내가 한 번도 가 보지 못한 내일이 오면… 다 같이 아침을 먹어 줘.","아델을 배웅한다","travel"),
        new Page("Morning","641년   /   미렌항의 첫 아침","이안",
            "아무도 아델을 몰라. 승선부에 이름을 썼던 우리 여덟 말고는.\n여기요, 따뜻한 수프 하나 더 주세요. 오늘은 아홉 명이에요.","엔딩","end")
    };

    void Go(int n) {
        chapter=n;
        int before=recruit;
        recruit=n>=18?8:n>=16?7:n>=10?6:n>=8?5:n>=3?4:3;
        Switch(Story[n].Action=="map"?View.Atlas:View.Story);
        if(recruit>before) Say(cast[recruit-1].Name+" 합류   ·   "+cast[recruit-1].Talent);
        Save();
    }
    void AdvanceStory() {
        if(chapter==0) { EnterHarbor(); return; }
        var cmd=Story[chapter].Action;
        if(cmd.StartsWith("fight",StringComparison.Ordinal)) { StartBattle(cmd[5]-'0'); return; }
        if(cmd=="end") { Switch(View.End); Cue("victory"); return; }
        if(cmd=="retry" || cmd=="travel" || cmd=="choose") Travel();
        Go(cmd=="retry"?4:chapter+1);
    }

    void StartNew() { Reset(); Go(0); }
    void Title() {
        c.Image("Harbor",0,0,1280,720);
        c.Rect(0,0,1280,720,"#000B2133");
        for(int i=0;i<80;i++) c.Rect(370+12*i,0,12,720,"#010D23"+Math.Min(196,i*4).ToString("X2"));
        Dust();
        float x=873,y=260;
        c.Ring(x,y,185,1,"#DFC48157");
        c.Ring(x,y,177,1,"#DFC48136");
        for(int i=0;i<60;i++) {
            float a=i*.10472f+time*.019f;
            float r=i%5==0?162:171;
            c.Line(x+Cos(a)*177,y+Sin(a)*177,x+Cos(a)*r,y+Sin(a)*r,1.5f,"#FAD79693");
        }
        c.Diamond(x,75,7,Gold);
        Center("E C H O E S    O F    T H E    T I D E",540,163,665,40,17,Gold,true);
        Center("잔향의 연대기",512,211,723,103,72,White,true);
        c.Line(694,332,1054,332,1,Gold);
        c.Diamond(874,332,7,Gold);
        Center("사 라 진   예 언 자",560,350,625,38,21,Gold,true);
        if(view==View.Overwrite) {
            Panel(591,422,562,155);
            Center("기존 자동 저장을 덮어쓰고 시작할까요?",595,440,555,42,21,White);
            Button("돌아가기",617,498,240,52,()=>Switch(View.Title));
            Button("새로 시작",881,498,240,52,StartNew);
        } else {
            if(available) Button("이어하기",727,445,294,55,Load);
            Button("새로운 여정",727,available?512:461,294,55,()=>{ if(available) Switch(View.Overwrite); else StartNew(); });
            Button(muted?"소리 켜기":"소리 끄기",727,available?579:528,294,46,ToggleMusic,false,16);
            Button("해솔항  ·  본편 장면 리허설",60,579,325,46,OpenVoyage,true);
            Button("본편  ·  해솔항에서 시작 / 계속",60,510,325,54,OpenCampaign,true);
        }
        Center("방향키  선택     ·     Enter  확인     ·     Esc  돌아가기     ·     M  소리",532,656,680,36,15,Mist);
    }
    void Dust() {
        for(int i=0;i<56;i++) {
            float x=(i*379%1290)+8*Sin(time*.6f+i),y=690-((time*(4+i%9)+i*91)%680);
            int s=i%7==0?3:1;
            c.Rect(x,y,s,s,(i%3==0?"#FFF5DDA4":"#FFD484BB"));
        }
    }
    void Narrative() {
        var page=Story[chapter];
        c.Image(page.Art,0,0,1280,720);
        Dust();
        if(view==View.End) {
            c.Rect(0,0,1280,720,"#05142BC0");
            Center("아홉 번째 아침",0,194,1280,99,54,White,true);
            Center("예언자가 보지 못한 내일이 왔다.",0,290,1280,60,23,Gold,true);
            Button("제비호로 돌아가기",480,421,320,58,()=>Go(19));
            Button("처음 화면",480,495,320,50,()=>Switch(View.Title));
            return;
        }
        Panel(28,24,372,60);
        c.Text(page.Place,49,25,333,56,20,Gold,0,true);
        if(chapter==10) EnemyArt.Draw(c,3,354,408,3,"idle",time%1);
        if(chapter==21) EnemyArt.Draw(c,2,307,486,2.85f,"idle",time%1);
        if(chapter==23 || chapter==24) {
            c.Ring(380,484,108,.26f,Gold,2);
            Actors.Draw(c,8,380,478,3,"cast",time%1);
        }
        for(int i=0;i<Math.Min(4,recruit);i++) {
            int id=line[i];
            float x=610+i*124, y=478+(i%2)*22;
            c.Shadow(x,y,43,13);
            Actors.Draw(c,id,x,y,2.75f,"idle",(time*.8f+i*.22f)%1);
        }
        if((chapter==8 || chapter==16 || chapter==18) && Array.IndexOf(line,recruit-1)<0) {
            c.Shadow(372,487,44,12);
            Actors.Draw(c,recruit-1,372,487,3,"idle",time%1);
        }
        Panel(45,527,1190,163);
        c.Text(page.Speaker,80,544,790,34,21,Gold,0,true);
        c.Text(page.Body,80,584,920,77,20,White);
        if(page.Action=="choose") {
            Button(page.Label,950,554,258,48,AdvanceStory,false,16);
            Button("대피종을 울리고 수문을 연다",950,614,258,48,()=>{Travel();Go(6);},false,16);
        } else Button(page.Label+"   ›",988,596,213,56,AdvanceStory);
        Tools();
    }
}
