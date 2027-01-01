using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

public sealed partial class Chronicle
{
    // Main story owns neither the demo inventory nor the rehearsal checkpoint.
    bool campaign;
    readonly Inventory mainPack=new Inventory(), combatPack=new Inventory(), foundPack=new Inventory();
    Hero[] survivors;
    Hero reserve,secondReserve;
    string WaitingCrew {get{return (reserve==null?"건우":reserve.Name)+(secondReserve==null?"":" · "+secondReserve.Name);}}
    string ActiveCrew {get{return string.Join(" · ",survivors.Select(h=>h.Name));}}
    Hero[] ByCrewId(){
        return reserve==null?survivors:survivors.Concat(new[]{reserve,secondReserve}).Where(h=>h!=null).OrderBy(h=>h.Id).ToArray();
    }
    void SetWatch(int id,int second=-1){
        var crew=ByCrewId();
        if(crew.Length==4)crew=crew.Concat(new[]{new Hero(4){Name=CrewNames[4]}}).ToArray();
        if(crew.Length==5&&Has("pilotSigned"))crew=crew.Concat(new[]{new Hero(5){Name=CrewNames[5]}}).ToArray();
        if(crew.Length==6&&(second<0||id==second))throw new FormatException();
        reserve=crew[id];
        secondReserve=second<0?null:crew[second];
        survivors=crew.Where(h=>h.Id!=id&&h.Id!=second).ToArray();
        for(int i=0;i<6;i++){facts.Remove("watch"+i);facts.Remove("bench"+i);}
        Mark("watch"+id);
        if(second>=0)Mark("bench"+second);
    }
    float cx,cy;
    string overlay, fieldMessage;
    int useItem=-1;
    bool OnFoot {get{return view==View.Haesol && campaign && scene=="walk";}}
    bool Returned {get{return Has("rejoined");}}
    static Hero[] FreshTeam(){
        return Enumerable.Range(0,4).Select(i=>new Hero(i){Name=CrewNames[i]}).ToArray();
    }
    void OpenCampaign(){
        OpenVoyage();
        campaign=true;
        StopWalking();
        overlay=null;
    }
    void BeginCampaign(){
        facts.Clear(); missed=null; reserve=secondReserve=null; survivors=FreshTeam();
        mainPack.Reset(); mainPack.Add(Inventory.Health,1);
        foundPack.Reset(); cx=164;cy=400;rightward=true;
        Enter("dark");
    }
    string[] CampaignHeader(){
        return new[]{"HAESOL-MAIN-1",scene,mainPack.Data,foundPack.Data,
            string.Join(",",ByCrewId().SelectMany(h=>new[]{h.Hp,h.Mp})),
            (int)Math.Round(cx)+","+(int)Math.Round(cy)+","+(rightward?"R":"L")};
    }
    void LoadCampaign(string[] rows){
        if(rows.Length<6||rows[0]!="HAESOL-MAIN-1")throw new FormatException();
        var team=FreshTeam();
        var stats=rows[4].Split(',');
        var xy=rows[5].Split(',');
        int x,y;
        bool six=rows.Skip(6).Contains("pilotSigned");
        var watches=Enumerable.Range(0,6).Where(i=>rows.Skip(6).Contains("watch"+i)).ToArray();
        var bench=Enumerable.Range(0,6).Where(i=>rows.Skip(6).Contains("bench"+i)).ToArray();
        if(six?(watches.Length!=1||bench.Length!=1||watches[0]==bench[0]):(bench.Length!=0||watches.Contains(5)))throw new FormatException();
        if(watches.Length>1||stats.Length!=8+2*(watches.Length+bench.Length)||xy.Length!=3||!int.TryParse(xy[0],out x)||!int.TryParse(xy[1],out y)||
           x<90||x>1190||y<290||y>510)throw new FormatException();
        if(watches.Length==1)team=team.Concat(new[]{new Hero(4){Name=CrewNames[4]}}).ToArray();
        if(six)team=team.Concat(new[]{new Hero(5){Name=CrewNames[5]}}).ToArray();
        for(int i=0;i<team.Length;i++){
            var h=team[i];
            if(!int.TryParse(stats[i*2],out h.Hp)||!int.TryParse(stats[i*2+1],out h.Mp)||
                h.Hp<0||h.Hp>h.Stats.Hp||h.Mp<0||h.Mp>h.Stats.Mp)throw new FormatException();
        }
        mainPack.Load(rows[2]); foundPack.Load(rows[3]);
        facts.Clear();Mark(rows.Skip(6).ToArray());
        reserve=secondReserve=null;survivors=team;
        if(watches.Length==1)SetWatch(watches[0],six?bench[0]:-1);
        cx=x;cy=y;rightward=xy[2]=="R";missed=null;
        // 05 saved the same walk state before and after reading the sign.
        bool legacyYard=Has("yard")&&!Has("yard06");
        if(legacyYard)Mark("yard06","limitKnown");
        Enter(legacyYard&&rows[1]=="yardLimit"?"walk":rows[1],false);
    }
    void PrepareCampaign(ref string next,bool save){
        StopWalking();overlay=null;fieldMessage=null;useItem=-1;
        if(!save)return;
        // B is committed together with the merged bag. Loading A or B never awards anything.
        if(next=="reply"&&!Returned){
            for(int i=0;i<Inventory.Names.Length;i++){
                int n=foundPack.Count(i);
                if(n>0&&!mainPack.Add(i,n))throw new InvalidOperationException("회상 가방 한도 초과");
            }
            foundPack.Reset(); Mark("rejoined");cx=168;cy=400;
        }
        if(next=="walk"&&(scene=="sailing"||scene=="outlet"||scene=="branchRail")){cx=155;cy=400;rightward=true;}
        if(next=="inn"){cx=160;cy=400;}
        if(next=="castle"){cx=160;cy=400;}
        if(scene=="stairLatch"&&next=="walk"){cx=160;cy=400;rightward=true;}
        if(next=="eastArrival"||next=="eastLift"||next=="eastReturn"){
            cx=160;cy=400;rightward=true;
        }
    }
    string JournalLine(){
        if(Has("inAra"))return AraGoal();
        if(Has("riverSong"))return RiverGoal();
        if(Has("east"))return EastGoal();
        if(Has("arrived"))return "돌계단 위에 동벽 시계탑이 있다.";
        if(Has("borrowed"))return "해주가 키를 들고 나갔다. 잔교에서 산성행 배를 타자.";
        if(Has("modern"))return "여관에 그 집 장부가 남았을까?";
        if(Has("rescued"))return Has("hold")?"수송선을 붙들었다. 밀가루를 얼마나 건졌는지 언덕에서 보자.":"돛줄을 잘랐다. 언덕에 올라가 국부터 돌리자.";
        if(Has("opened"))return "언덕으로 가는 배가 걸렸다. 돛줄 끝과 수송선 사이에 남은 폭을 보자.";
        if(Has("closed"))return "내가 입을 열기도 전에 해주가 언덕을 가리켰다.";
        if(Has("count"))return "소을은 맨 뒤에서 세겠단다. 위층까지 올라갈 시간과 물 내려갈 쪽을 보고 결정하자.";
        if(Returned)return "서기 500년, 해솔. 아직 치지도 않았는데 창고에서 내 말을 알아들었다. 덧창으로 가 보자.";
        if(Has("signed"))return "세 사람의 이름 아래로 줄이 생겼다. 태엽을 감아 보자.";
        if(Has("wings"))return "벽 뒤에 승강기가 있다. 황동 받침에 책이 펼쳐졌다.";
        if(Has("swallow"))return "나래가 제비를 뒤집었다. 날개 끝이 시침에 꼭 맞는다.";
        if(Has("bridge"))return "시계공은 이 벽을 매일 걸어 다녔을 텐데. 발을 어디다 디뎠지?";
        if(Has("sent"))return "종이 울리면 지붕 위 쇠줄도 떤다. 시계탑까지 따라가자.";
        return "해솔항. 난간에 빈 솥이 있다. 답을 보내자.";
    }
    bool CampaignPage(){
        switch(scene){
        case "menu":
            VoyagePanel("해솔항   /   본편","두 번이면 돼\n1장 구조 신호   ·   2장 언덕의 저녁   ·   3장 산 위의 닻   ·   4장 명령서의 뒷면","별도 자동 저장   /   5장 접힌 승강기 · 6장 빈 좌석 · 7장 첫 물길 · 8장 마지막 배까지","Morning");
            if(File.Exists(ResumePath))Choice(File.Exists(VoyagePath)?"본편 이어하기":"이전 본편에서 이어하기",ResumeVoyage);
            To("첫 장면부터","confirm");break;
        case "confirm":
            VoyagePanel("해솔항 본편","본편 10의 자동 저장을 새로 씁니다.\n본편 01~09과 옛 시연판, 장면 리허설의 기록은 유지됩니다.");
            Choice("시작한다",BeginCampaign);To("돌아간다","menu");break;
        case "roof":
            VoyagePanel("서기 1000년  ·  해솔항    04:17","도윤   나 얼마나 잤어?\n지한   내가 차 따르는 동안.\n나래   아직. ……됐어, 잡았어.","도윤   지한, 쇠붙이 좀. 소리 큰 걸로.");
            To("난간으로","walk");break;
        case "roofline":
            VoyagePanel("솥을 두드리는 소리 두 번","손잡이가 엄지 아래서 튄다. 지한이 솥을 붙잡는다.\n시계탑 · 땡 땡 땡　댕― 댕―","종이 울리자 주황색 실을 감은 쇠줄이 떨린다.");
            To("쇠줄을 따라간다","walk");break;
        case "tower":
            VoyagePanel("시계 문자판 뒤","왼쪽 날개 끝에 칼금 하나.\n1000년, 마지막 배가 산성에서 떠났다. 서린.\n지한   떠났다고? 저 줄 맨 뒤에 내 환자가 셋이야.","나래   선생님 글씨야.");
            To("날개를 시침에 맞춘다","walk","wings");break;
        case "sign":
            VoyagePanel("승강기  /  황동 받침","서린, 승객 한 사람.\n나래가 선생님 이름 위에서 손을 멈춘다.\n나래   서명한 승객은 같은 선으로 돌아옵니다.");
            To("이름을 쓴다","walk","signed");break;
        case "reply":
            VoyagePanel("서기 500년  ·  해솔항 수문 관리소    04:17","도윤   거기, 제 말 들려요?\n솥을 두드리는 소리 두 번. 국자는 아직 난간에 닿지 않았다.\n야간조원   아휴, 들었구나! 여기서 기다리면 되죠?","도윤이 국자를 허리띠에 꽂는다.");
            To("관리소로","walk");break;
        case "window":
            VoyagePanel("첫 매듭","도윤   거기 창고지기 윤 씨는요?\n야간조원   여긴 제가 처음 맡았는데요. 어제 지붕 올렸어요!\n도윤   그럼, 지금부터 한 분씩 이름 불러 주세요!","해주가 도윤의 빈손에 스카프 끝을 쥐여 준다.");
            To("2장  ·  첫 이름을 듣는다","count");break;
        case "count":
            VoyagePanel("2장  /  언덕의 저녁","해주   소을아. 너.\n소을   나 왜?\n해주   네 이름.","소을   아이고. 소을입니다! 오늘부터 창고 맡았어요!");
            To("명령서를 펼친다","walk","count");break;
        case "gate":
            VoyagePanel("첫 물결이 닿기 전에 수문을 닫을 것",Has("closed")?"해주   언덕이야! 너부터 뛰어!":"해주   열면 우리 집 배도 깨질 거야.\n소을   우리 다 신발 신었어요! 어느 쪽으로 가요?","문을 닫으면 창고 위층으로 올라갈 시간을 번다.");
            To("대피종을 울리고 수문을 연다","evac","opened");
            if(!Has("closed"))To("닫고 창고 위층으로 보낸다","tablet");break;
        case "tablet":
            VoyagePanel("서기 1000년  /  구조선","지한이 방수포에 싸인 동판을 받는다.\n첫 수문 준공 이튿날, 수문을 넘은 두 번째 밀물에 잃은 이들.\n열여섯 이름. 해주가 소을의 이름을 다시 짚는다.","동판에서 아는 이름을 읽었다. 승선부를 보자.");
            To("소을이 길을 묻던 순간으로","walk","closed");break;
        case "evac":
            VoyagePanel("언덕으로",Has("closed")?"해주   소을아. 이젠 너부터 셀게.":"파수기의 눈에 옛 기록이 비친다. 두 번째 밀물. 해주가 렌즈를 가린다.","소을   나 먼저 왔어! 그다음 누구야?");
            To("빈 문짝에 들것을 받친다","walk");break;
        case "boat":
            VoyagePanel("배 한 척이 지나갈 폭","마지막 선원이 건너뛴다. 빈 수송선에서 밀가루 자루가 미끄러진다.\n해주   줄 끊으면 바로 빠져. 둘 다 끌고 가려면 저 갑판 좀 비워 줘.","지한이 기운 들것을 무릎으로 받치고 있다.");
            To("돛줄을 끊는다","rescue","rescued");To("수송선을 붙든다","rescue","rescued","hold");break;
        case "rescue":
            VoyagePanel("언덕 아래",Has("hold")?"두 배가 닿는다. 넷이 들것을 받아 언덕으로 올린다.\n소을이 반죽을 길게 뜯어 내민다.":"선원이 줄을 당겨 준다. 밀가루가 하얗게 풀린다.\n소을이 생선국에 물을 조금 더 붓는다.",JournalLine());
            To("언덕에 오른다","hill");break;
        case "hill":
            VoyagePanel("반달 자국 세 개","해주   배도 없는데 이걸 어쩌라고.\n어머니   다음 배에 달아. 이번엔 네가 앞에 앉고.","어머니가 딸의 손 위에 손을 포갠다.");
            To("키를 받아 든다","ledger","rudder");break;
        case "ledger":
            VoyagePanel("숯으로 그린 물고기","소을   국 한 솥에 열여섯 그릇. 그릇은 전부 돌아왔고, 돈은 한 푼도 안 돌아왔고.\n해주   집도 떠내려간 사람들한테 무슨 돈을 받아.\n소을   외상 있으면 갚으러 왔다고 하면 되지.","해주가 명령서와 키를 챙긴다.");
            To("물고기를 살피고 귀환한다","inn","modern");break;
        case "inn":
            VoyagePanel("서기 1000년  /  해솔항","도윤   윤 씨? 어제 전…… 문밖에 있었는데요.\n윤 씨   그럼 난 누구 등에 업혀 나왔대?\n도윤의 터진 솔기에서 창고 열쇠가 나온다.","윤 씨   자네가 버티니까 소방대 애들이 옆문을 뜯었잖아.");
            To("놋쇠 물고기 아래로","walk");break;
        case "book":
            VoyagePanel("외상 장부 제83권   /   "+(Has("hold")?"생선 수제비":"맑은 생선국"),"장부 첫 장에 꼬리가 두 갈래인 물고기가 있다.\n나래   여기 두 사람은 내일 아침값을 벌써 냈네.\n서린 선생님이랑…… 이름 대신 키가 적혀 있어. ‘창턱에 턱이 겨우 닿는 손님.’");
            To("창가의 제비를 뒤집는다","chart");break;
        case "chart":
            VoyagePanel("백야 산성 동벽  ·  만조 17시 12분","나래가 시침의 제비를 댄다. 두 부리가 해도의 한 점을 가리킨다.\n주인   빌려 가요. 저기 걸어 놓으랬지, 못을 박으란 말은 안 했으니까.","도윤은 조수표 제비의 끈을 손목에 건다.");
            To("잔교로","walk","borrowed");break;
        case "sail":
            VoyagePanel("산성행 배","해주   거긴 배 대기 좀 힘들겠는데.\n지한   암초가 많아?\n해주   산이 하나 있어.");
            To("키를 돌린다","castle","arrived");break;
        case "castle":
            VoyagePanel("3장 입구  /  백야 산성 선착장","해주가 키를 다시 빼 어깨에 멘다. 나래가 동벽 시계탑을 짚는다.",JournalLine(),"Highlands");
            To("돌계단 아래로","walk");break;
        case "boundary":
            VoyagePanel("백야 산성  /  돌계단","해주가 어깨에 멘 키를 고쳐 잡는다.\n"+EastMemory(),"나래   저기, 부스 뒤에 시계탑 보여?","Highlands");
            To("돌계단을 오른다","eastArrival","east");To("선착장에 남는다","walk");break;
        default:return EastScene();
        }
        return true;
    }
    bool Rooftop {get{return !Returned;}}
    bool Bridge {get{return Rooftop && Has("bridge");}}
    bool CanStand(float x,float y){
        return x>=90&&x<=1190&&y>=290&&y<=510&&
            (!Rooftop||x<=476||x>=668||(Bridge&&y>=364&&y<=436));
    }
    void RestFeet(){
        bool moving=walking||following||held!=0;
        StopWalking();
        if(moving)WriteVoyage();
    }
    bool WalkKey(string key){
        if(key=="back"){
            if(overlay!=null){ClosePanel();return true;}
            RestFeet();return false;
        }
        if(key=="i" || key=="tab"){
            if(overlay!=null)ClosePanel();else ShowPanel(key=="i"?"pack":"journal");
            return true;
        }
        if(overlay!=null)return false;
        int d=Direction(key);
        if(d!=0){held|=d;following=false;fieldMessage=null;return true;}
        if(key=="ok"){InspectGround();return true;}
        return false;
    }
    bool WalkClick(float x,float y){
        if(overlay!=null||y<158||y>535)return false;
        goalX=Math.Max(90,Math.Min(1190,x));goalY=Math.Max(290,Math.Min(510,y));
        if(Rooftop&&goalX>476&&goalX<668)goalY=400;
        fieldMessage=null;held=0;following=true;return true;
    }
    void WalkCampaign(float dt){
        if(overlay!=null)return;
        if(!following&&held==0){if(walking)RestFeet();return;}
        float targetX=goalX,targetY=goalY;
        if(following&&Rooftop){
            if(!Bridge&&goalX>476){targetX=434;targetY=400;}
            else if((cx<668&&goalX>=668)||(cx>476&&goalX<=476)){
                targetY=400;
                if(Math.Abs(cy-400)>.05f)targetX=cx;
            }
        }
        float dx=following?targetX-cx:((held&2)/2-(held&1));
        float dy=following?targetY-cy:((held&8)/8-(held&4)/4);
        float len=(float)Math.Sqrt(dx*dx+dy*dy);
        if(len<.1f){RestFeet();return;}
        float distance=270*Math.Min(dt,.05f);
        if(following)distance=Math.Min(len,distance);
        float nx=cx+dx*distance/len,ny=cy+dy*distance/len;
        if(CanStand(nx,cy))cx=nx;
        if(CanStand(cx,ny))cy=ny;
        walking=true;stride=(stride+distance/84f)%1f;
        if(dx!=0)rightward=dx>0;
        if(Has("eastHatch")&&!Has("eastAnswered")&&cx<=620){Enter("eastRing");return;}
        if(Returned&&!Has("count")&&Near(750,400)){Enter("window");return;}
        if(following&&Math.Abs(goalX-cx)<.2f&&Math.Abs(goalY-cy)<.2f)RestFeet();
    }
    bool Near(int x,int y){return Math.Abs(cx-x)<=70&&Math.Abs(cy-y)<=65;}
    void ShowPanel(string page){RestFeet();overlay=page;focus=0;useItem=-1;buttons.Clear();}
    void ClosePanel(){overlay=null;useItem=-1;focus=0;buttons.Clear();}
    void InspectGround(){
        RestFeet();
        if(Has("inAra")){AraPins(true);return;}
        if(Has("riverSong")){RiverPins(true);return;}
        if(Has("east")){InspectEast();return;}
        if(Has("arrived")){
            if(Near(1040,400)){Enter("boundary");return;}
        } else if(Has("modern")){
            if(Near(345,400)){
                if(!Has("borrowed"))Enter("book");else fieldMessage="창가에는 빈 못만 남았다.";
                return;
            }
            if(Near(1040,400)&&Has("borrowed")){Enter("sail");return;}
        } else if(Returned){
            if(Has("opened")&&Near(1080,400)){Enter("boat");return;}
            if(Has("count")&&!Has("opened")&&Near(345,400)){Enter("gate");return;}
        } else {
            if(Near(170,302)){
                if(!Has("medicine")&&foundPack.Add(Inventory.Health,1)){
                    Mark("medicine");WriteVoyage();fieldMessage="처마 밑 약통에서 회복약 한 병을 챙겼다.";
                }else fieldMessage="약통은 비었다.";
                return;
            }
            if(Near(265,445)){
                if(!Has("sent"))Enter("pot");else fieldMessage="지한이 솥전을 잡고 있다. 더 치지 않는다.";
                return;
            }
            if(Near(436,400)&&Has("sent")&&!Bridge){
                Mark("bridge");fieldMessage="도윤이 간판 끝을 누른다. 건너편에서 주전자가 달그락한다.";
                WriteVoyage();return;
            }
            if(Near(754,310)){fieldMessage="외상은 이름만. 도윤과 나래가 나란히 제 이름을 가린다.";return;}
            if(Near(880,430)&&!Has("swallow")){Mark("swallow");Enter("tower");return;}
            if(Near(1100,350)&&Has("wings")){Enter(Has("signed")?"wind":"sign");return;}
        }
        fieldMessage=JournalLine();
    }
    void DrawPin(int x,int y,string label){
        bool near=Near(x,y);
        c.Rect(x-76,y-82,152,34,Ink);
        c.Text(label,x-75,y-82,150,34,16,near?Gold:White,1,true);
        c.Diamond(x,y-32,7,near?Gold:Mint);
    }
    string WalkTitle(){
        if(Has("inAra"))return Has("lowerPier")?"기원전 5000년  /  아라 아래 부두":"기원전 5000년  /  아라 학당";
        if(Has("riverSky"))return "기원전 2000년  /  시원지 · 두 갈래 강";
        if(Airborne)return "서기 1000년  /  오로라호 · 해솔항 상공";
        if(Has("east"))return EastTitle();
        if(Has("arrived"))return "서기 1000년  /  백야 산성 선착장";
        if(Has("modern"))return "서기 1000년  /  해솔항 여관과 잔교";
        if(Returned)return "서기 500년  /  해솔항 수문 관리소";
        return cx<668?"서기 1000년  /  해솔항 여관 지붕":"서기 1000년  /  시계탑 점검 발판";
    }
    void DrawWalk(){
        c.Image(Has("inAra")?"Arcana":Has("riverSong")?"Origins":Has("portBack")?"Morning":EastFuture?"Midnight":Has("arrived")?"Highlands":Has("modern")?"Morning":"Harbor",0,0,1280,720);
        c.Rect(0,0,1280,720,"#04121D55");
        if(Has("east")&&!Airborne)DrawEastBackdrop();
        c.Rect(0,0,1280,80,Ink);
        c.Text(WalkTitle(),54,9,850,58,25,Gold,0,true);
        c.Text(Returned?ActiveCrew:"도윤   나래   지한",855,18,362,44,18,Mint,2);
        c.Rect(60,263,1160,270,"#102337EA");
        for(int i=0;i<14;i++)c.Line(60,264+i*20,1220,264+i*20,2,"#436072");
        if(Rooftop){
            c.Rect(485,260,172,276,"#07152C");
            if(Bridge){
                c.Rect(453,354,238,92,"#795238");
                c.Frame(453,354,238,92,Gold,3);
                c.Text("생선 두 마리",469,446,200,46,17,White,1,true);
            }
            DrawPin(170,302,Has("medicine")?"빈 약통":"약통");
            DrawPin(265,445,Has("sent")?"빈 솥":"솥 · 국자");
            if(!Bridge)DrawPin(436,400,"간판");
            DrawPin(754,310,"가게 처마");DrawPin(880,430,"점검 손잡이");
            if(Has("wings"))DrawPin(1100,350,Has("signed")?"태엽":"승선부");
        }else if(Has("inAra"))AraPins(false);
        else if(Has("riverSong"))RiverPins(false);
        else if(Has("east"))DrawEast();
        else if(Has("arrived"))DrawPin(1040,400,"돌계단");
        else if(Has("modern")){
            DrawPin(345,400,Has("borrowed")?"빈 못":"외상 장부");
            DrawPin(1040,400,"산성행 배");
        }else{
            DrawPin(750,400,"창고 덧창");
            if(Has("count"))DrawPin(345,400,Has("opened")?"열린 수문":"대피종과 수문");
            if(Has("opened"))DrawPin(1080,400,"구조선");
        }
        if(Airborne)DrawSky();
        else Actors.Draw(c,0,cx,cy,1.4f,walking?"walk":"idle",stride,rightward);
        if(overlay==null){
            Panel(40,545,1200,154);
            c.Text(saveWarning??fieldMessage??JournalLine(),68,555,1140,44,19,White);
            Button(Airborne?"항로  Enter":"조사  Enter",68,612,212,54,InspectGround,true);
            Button("수첩  Tab",295,612,210,54,()=>ShowPanel("journal"));
            Button("가방  I",520,612,210,54,()=>ShowPanel("pack"));
            if(Airborne&&!Has("riverSky"))Button("첫 물길로",750,612,230,54,()=>Enter("setRiver"));
            else c.Text("방향키 또는 클릭  ·  이동      Esc  ·  제목",750,612,458,54,16,Mist,2);
            return;
        }
        c.Rect(102,110,1076,518,"#061525");
        Panel(102,110,1076,518);
        if(overlay=="journal"){
            c.Text("여행 수첩    /    마른 쪽부터 읽는다",155,145,928,56,23,Gold);
            c.Text("물에 빠진 사람한테 제일 먼저 물어볼 것. 이름.",155,225,928,50,21,White);
            c.Text("도윤   내 이름도 대 줘야지.",155,281,928,50,19,Mist);
            if(Has("paperPlan"))c.Text(Has("riverSong")?"나래   배 밑 본은 네 구멍, 해도는 여덟 구멍."+(Has("wedgePrint")?" 탁본의 여덟 쐐기는 관을 끊은 자리야.":""):"나래   본의 네 구멍은 배 밑에 대고 뜬 자리야.",155,330,924,40,18,Gold);
            c.Text(JournalLine(),155,375,960,48,19,Mint);
            c.Text(Has("east")?EastProps():Has("borrowed")?"시침 제비는 나래의 품에. 조수표 제비는 도윤의 손목에.":
                   Has("swallow")?"시침 제비의 왼쪽 날개에 칼금 하나.":Has("sent")?"두 번. 엄지 밑에서 국자가 튀었다.":"",155,440,924,50,18,White);
        }else{
            var pack=Returned?mainPack:foundPack;
            c.Text(Has("gunwoo")?"출전   "+ActiveCrew+"     대기   "+WaitingCrew:Returned?"가방   /   도윤 · 나래 · 지한 · 해주":"회상에서 챙긴 물건   /   세 사람",155,140,924,50,23,Gold);
            if(Has("sleeveBag"))c.Text("지한의 가방  ·  야간반 소매",155,520,560,48,19,Mint);
            c.Text(string.Join("     ",Enumerable.Range(0,3).Select(i=>Inventory.Names[i]+" × "+pack.Count(i))),155,204,920,46,20,White);
            if(Returned){
                if(useItem>=0&&!survivors.Any(h=>pack.Recovery(useItem,h)>0))
                    c.Text("지금은 필요하지 않다.",740,270,320,42,18,Mist);
                for(int i=0;i<4;i++){
                    Hero h=survivors[i];
                    c.Text(h.Name+"   HP "+h.Hp+"/"+h.Stats.Hp+"   MP "+h.Mp+"/"+h.Stats.Mp,155,260+46*i,520,44,19,Mint);
                    if(useItem>=0&&pack.Recovery(useItem,h)>0)Button(h.Name+"에게 사용",740,260+46*i,276,39,()=>{
                        if(pack.Use(useItem,h)>0){useItem=-1;WriteVoyage();}
                    });
                }
                for(int i=0;i<3;i++){
                    int id=i;
                    if(pack.Count(id)>0)Button(Inventory.Names[id],155+i*185,450,170,44,()=>{useItem=id;},useItem==i);
                }
            }else c.Text("주머니의 물건은 네 사람이 다시 만났을 때 가방에 넣는다.",155,284,910,50,18,Mist);
        }
        Button("덮는다",810,538,264,52,ClosePanel);
    }
}
