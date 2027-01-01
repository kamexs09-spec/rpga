public sealed partial class Chronicle
{
    string PortTitle(){
        if(Has("hangar"))return "서기 1000년 정오  /  산성 격납고";
        if(Has("yard"))return "서기 1000년 정오  /  조선소 옛 노선";
        if(Has("freight"))return "해솔항  /  시계탑 화물문";
        return "해솔항  /  여관 앞 잔교";
    }
    string PlanGoal(){
        if(Has("yard"))return YardGoal();
        if(Has("freight"))return Has("trace")?"한 사람이 더 지나가게 넓힌 흔적. 레일 끝의 레버로.":"접힌 문짝 아래 바퀴 자국을 잇자.";
        if(Has("portBack"))return Has("fed")?"걸쇠의 굽은 쪽이 기중기 빈 홈과 닮았다.":"솥을 매단 기중기. 윤 씨가 손을 흔든다.";
        if(Has("paperPlan"))return "다혜는 견인기에, 우린 배로 해솔 기중기에.";
        return Has("planSeen")?"다혜와 산성 승강기 밑틀을 재 보자.":"다혜가 내려온다. 비행선 아래로 가 보자.";
    }
    void PlanPins(bool inspect){
        if(Has("yard")){YardPins(inspect);return;}
        if(Has("freight")){
            if(!Has("trace"))PlanPin(inspect,520,"녹슨 반원","foldDoor");
            else{
                if(!Has("mirrorDone"))PlanPin(inspect,460,"가는 줄","mirror");
                PlanPin(inspect,1020,"해제 레버","lever");
            }
        }else if(Has("portBack"))PlanPin(inspect,800,"기중기",Has("fed")?"crane":"serve");
        else if(Has("paperPlan"))PlanPin(inspect,220,"선착장","formation");
        else if(Has("planSeen")){
            if(!Has("margin"))PlanPin(inspect,655,"종이 여백","margin");
            PlanPin(inspect,250,"산성 승강기","corners");
        }else PlanPin(inspect,965,"다혜","paper");
    }
    void PlanPin(bool inspect,int x,string label,string next){
        if(!inspect)DrawPin(x,400,label);
        else if(Near(x,400))Enter(next);
    }
    void DrawPlan(){
        c.Rect(0,64,1280,180,"#102337E0");
        if(Has("yard")){DrawYard();return;}
        if(scene=="branchRail"||scene=="salt"){
            c.Rect(275,90,730,115,Ink);
            for(int i=0;i<12;i++)c.Rect(305+i*58,96,12,103,"#896650");
            for(int y=120;y<=170;y+=50)c.Rect(275,y,730,7,Mist);
            c.Ring(480,144,23,1,Gold,9);
        }else if(scene=="turnOut"||scene=="turnIn"||scene=="slip"||scene=="block"){
            for(int i=0;i<4;i++){
                int x=240+i*145;
                Actors.Draw(c,survivors[i].Id,x,192,2,"idle",0,true);
                c.Text(survivors[i].Name,x-56,196,112,36,18,White,1,true);
            }
            for(int i=0;i<2;i++){
                int x=880+i*180;
                c.Line(x,90,x,190,24,Mist);
                c.Line(x,190,x+(i==0?1:-1)*(scene=="turnOut"?32:80),190,18,Gold);
            }
        }else if(Has("released")){
            c.Rect(420,90,440,135,Ink);
            c.Line(470,163,810,163,4,Mist);
            c.Line(640,146,640,180,5,Gold);
            int needle=scene=="scale"?560:scene=="tilted"?478:640;
            c.Diamond(needle,163,12,Mint);
            c.Text(needle==640?"1,840 kg":"평형추",480,95,320,42,20,White,1,true);
        }else if(Has("portBack")&&!Has("freight")){
            bool high=scene=="higher"||scene=="ladle";
            c.Rect(340,80,600,13,Gold);
            c.Rect(390,93,5,high?35:104,Mist);c.Rect(338,high?128:197,110,32,Ink);
            c.Rect(887,93,5,high?118:45,Mist);c.Rect(810,high?211:138,160,12,Gold);
        }else{
            c.Rect(365,78,550,148,"#F4DEB6");
            for(int i=0;i<4;i++){
                int x=405+i%2*470,y=105+i/2*90;
                c.Ring(x,y,7,1,Ink,6);
                c.Line(x,y,x+10,y-10,3,Ink);
            }
            c.Text(Has("paperPlan")?"나래가 맡은 본":"다혜의 본",475,124,330,48,21,Ink,1,true);
        }
    }
    void WatchChoices(string target){
        for(int i=4;i>=0;i--){
            int id=i;
            Choice(CrewNames[id]+" 대기",()=>{SetWatch(id);Enter(target);});
        }
    }
    string WatchHint(){return "출전   "+ActiveCrew+"    /    받침목   "+reserve.Name;}
    void PlanPanel(string title,string body,string note=""){
        VoyagePanel(title,body,note,Has("portBack")?"Morning":"Highlands");
    }
    bool PlanScene(){
        const string wall="백야 산성  /  동벽";
        const string phone="해솔항  /  선로 전화 · 산성 견인기";
        switch(scene){
        case "paper":
            PlanPanel(wall,"나래   해솔항 탑에 들어가 봤어요?\n다혜   저 밑에 있는 탑이요. 잠깐. 해솔에도 있어요?\n장화가 레일에 닿는 순간 접은 종이가 떨어진다.");
            To("종이를 펼친다","holes");break;
        case "holes":
            PlanPanel(wall,"빛이 네 군데로 샌다. 구멍마다 반쪽짜리 제비 부리 자국.\n다혜   배 밑에 대고 뜬 거예요. 선체 설계도도, 여기에 뭘 달아야 하는지 아는 사람들도……\n물 위로 기중기 끝만 보인다.","건우   어젯밤에 못 돌아온 그 조선소인가.     다혜   네. 오늘은 돌아갈 거예요.");
            To("다혜가 본을 접는다","walk","planSeen");break;
        case "margin":
            PlanPanel(wall,"도윤이 본에 손을 대려다 멈춘다. 다혜가 빈 여백을 내민다.\n다혜   거기는 마음껏 재셔도 돼요.\n도윤   내 손으론 한 뼘도 안 되는데.","다혜가 손을 나란히 대 본다.");
            To("승강기로","walk","margin");break;
        case "corners":
            PlanPanel(wall,"다혜가 본을 펴고 나래가 세 모서리를 맞춘다. 네 번째가 남는다.\n건우가 문틀을 두드리자 돌가루가 떨어진다.\n나래   밑틀이 박혔어요. 뜯으면 동벽도 같이 싣고 가야 해요.","다혜   그 무게는 안 물어봐도 알겠네요.");
            To("목적지 창을 돌린다","yearsOnly");break;
        case "yearsOnly":
            PlanPanel(wall,"「백야 산성 동벽」은 그대로다. 연도만 돌아간다.\n나래   오백 년을 내려가도 이 절벽이야. 해솔 건 바퀴가 있어서 선로로 뺄 수 있어.\n건우   수문을 다 돌려면 오늘 안엔 어림도 없겠군.","다혜   그럼 승강기를 갖고 다녀요. 제가 격납고로 배를 당겨 놓을게요.");
            To("다혜가 장갑을 벗는다","wrist");break;
        case "wrist":
            PlanPanel(wall,"다혜   잠깐, 이름도 모르네. 전 다혜예요.\n해주   해주. 엄마가 키를 하나 줬어. 배 이름은 나중에 물어봐 줘. 아직 안 지었거든.\n다혜가 손목에 ‘해주네 배’라고 쓴다. 해주가 기름때를 닦다가 글씨까지 반쯤 지운다.","해주   미안. 다시 써 줘?     다혜   나중에요. 그땐 진짜 이름으로.");
            To("나래가 본을 말아 겨드랑이에 낀다","walk","paperPlan");break;
        case "formation":
            PlanPanel(wall,"다혜가 견인기에 남는다. 다섯은 해솔항으로 이어진 뱃길에 오른다.\n나래   기중기부터 보자. 이걸 통째로 들어야 하니까.","한 명은 대기하고 네 명이 출전한다.");
            WatchChoices("sailing");break;
        case "sailing":
            PlanPanel(wall,"도윤이 뱃전에 손을 짚는다. 멀리 기중기에 매달린 솥이 보인다.\n지한   저걸 다 먹어야 올려 주나?", "출전   "+ActiveCrew+"    /    대기   "+reserve.Name);
            To("해솔항 잔교에 내린다","walk","portBack");break;
        case "serve":
            PlanPanel(PortTitle(),"윤 씨   빈손으로 왔어? 올라온 김에 한 솥씩만 날라 줘!\n윤 씨가 배급표 두 장을 일꾼들에게 내민다.","한 곳을 고르면 나머지 두 곳은 일꾼들이 맡는다.");
            To("창고 옆문","lintel");To("옛 파수기 앞","drying");To("시계탑 당직실","serving");break;
        case "lintel":
            PlanPanel(PortTitle(),"쿵. 도윤이 이마를 감싼다.\n윤 씨   어젯밤에도 거기 박더니.\n도윤이 어제 다친 자리를 더듬는다. 윤 씨가 못에 헝겊을 묶는다.");
            To("빈 솥을 살핀다","meal","cloth");break;
        case "drying":
            PlanPanel(PortTitle(),"아이들이 파수기 손가락에 그릇을 걸어 말린다.\n해주가 흰 어깨 관절을 문지른다.\n아이   거긴 기름칠했어요!");
            To("빈 솥을 살핀다","meal","rack");break;
        case "serving":
            PlanPanel(PortTitle(),"건우가 경비병의 그릇을 받는다. 배급표 뒷면에 경비병의 글씨.\n건우   근무 중인 사람도 한 그릇.\n건우가 자기 그릇도 내민다.");
            To("빈 솥을 살핀다","meal","dutyMeal");break;
        case "meal":
            PlanPanel(PortTitle(),"빈 솥 바닥에서 황동 걸쇠가 굴러 나온다. 지한이 남겨 둔 한 그릇을 받아 온다.",Has("cloth")?"옆문에 헝겊이 펄럭인다.":"윤 씨가 내민 헝겊을 도윤이 옆문에 맨다. 어제 다친 자리가 욱신거린다.");
            To("식기 전에",Has("hold")?"dough":"broth");break;
        case "dough":
            PlanPanel(PortTitle(),"해주   생선 수제비 끝이 왜 한쪽만 길어요?\n주인   처음 끓인 날 손 다친 애가 숟가락질을 못 했대요. 집어 먹으라고.\n지한이 그릇을 들어 주려다 입을 벌린다. 해주가 멀쩡한 손으로 긴 끝을 집어 넣어 준다.");
            To("걸쇠를 들고 돌아간다","walk","fed");break;
        case "broth":
            PlanPanel(PortTitle(),"해주   맑은 생선국에 찻잎 넣자던 사람 아직도 살아 있어요.\n주인   알아요. 저기 써 있잖아요.\n「차는 옆집에서. 특히 망토 입은 손님.」 지한이 망토를 벗어 도윤에게 건넨다.");
            To("걸쇠를 들고 돌아간다","walk","fed");break;
        case "crane":
            PlanPanel(PortTitle(),"걸쇠의 굽은 쪽이 빈 홈에 들어간다. 줄 반대편에는 철제 발판이 달렸다.");
            To("솥을 내린다","outlet");To("바로 올린다","higher");break;
        case "higher":
            PlanPanel(PortTitle(),"솥만 대롱거린다. 발판은 물에 잠겼다.\n윤 씨   나도 방금 그거 해 봤어. 나랑 똑같은 생각 했네!");
            To("다시 올려 본다","ladle");To("솥을 내린다","outlet");break;
        case "ladle":
            PlanPanel(PortTitle(),"가느다란 점심 운반줄에서 국자가 올라오고 건너편 작은 발판이 내려간다.");
            To("국자를 내린다","lower");break;
        case "lower":
            PlanPanel(PortTitle(),"반대편 발판이 올라온다. 도윤이 옆줄의 솥 손잡이를 잡는다.");
            To("솥을 내린다","outlet");break;
        case "outlet":
            PlanPanel(PortTitle(),"솥이 내려간다. 빈 국자와 철제 발판이 올라와 탑 상층 화물문에 멎는다.");
            To("발판을 건넌다","walk","freight");break;
        case "foldDoor":
            PlanPanel(PortTitle(),"문짝을 안으로 접자 녹슨 반원이 이어진다. 벽 두 판이 레일로 펼쳐진다.\n수리 쪽지가 쏟아진다. 나래가 문밖 신발 자국에 뒤축을 댄다. 한참 크다.\n나래   이런. 선생님한테 보낸 게 다 여기 떨어졌네.","도윤   뭐라고 썼는데?     나래   처음 다섯 장은 읽어도 돼.");
            To("다섯 장을 펼친다","notes");break;
        case "notes":
            PlanPanel(PortTitle(),"고장마다 네모가 비었다. 나래   선생님이 고친 데마다 점을 찍어 주셨어.\n나래   틀린 날엔 내가 다시 풀 때까지 옆에 계셨고.     도윤   그럼 틀린 날이 더 길었겠네.\n나래   응. 그날은 같이 저녁도 먹었어.","발판에 한 장이 남았다.");
            To("여섯째 쪽지를 줍는다","sixth");To("나래에게 자리를 내준다","hinge");break;
        case "sixth":
            PlanPanel(PortTitle(),"「저 오늘 혼자 고쳤어요. 내일은 보러 오실 거죠?」\n도윤은 읽기 전에 뒤집어 나래에게 돌려준다.","나래가 글씨를 안으로 접어 다섯 장 사이에 넣는다.");
            To("문을 여닫는다","hinge","noteReturned");break;
        case "hinge":
            PlanPanel(PortTitle(), (Has("noteReturned")?"":"나래가 마지막 쪽지를 직접 주워 글씨를 안으로 접는다.\n")+"옆 사람 하나가 비를 피할 만큼만 바닥이 말랐다.\n문이 덜컥하자 나래가 아래 나사를 반 바퀴 조인다. 두 번째는 조용하다.");
            To("본을 바닥에 맞춘다","carbon");break;
        case "carbon":
            PlanPanel(PortTitle(),"네 구멍이 포개진다. 쪽지 아래 먹지에 제비 부리 네 개가 남았다.\n「문 열릴 쪽으로 손바닥 하나 더. 들것 든 사람이 손을 다친다」");
            To("빈 들것을 통과시킨다","fingers");break;
        case "fingers":
            PlanPanel(PortTitle(),"지한의 손등이 문틀을 스치지 않고 지나간다.\n나래   서린 선생님이 못 그리는 게 딱 하난데. 손. 손가락을 꼭 여섯 개 그리세요.\n여섯 번째 손가락에 지우다 만 줄이 있다.","나래가 먹지를 접어 품에 넣고 본을 다시 만다.");
            To("레일로","walk","trace");break;
        case "mirror":
            PlanPanel(PortTitle(),"수레 밑 거울을 기울인다. 바다는 수평인데 레일을 따라 기름이 바다 쪽으로 떨어진다.\n도윤   여기 누워서 일했다고?     건우   둘이 했지. 한 사람은 밖에서 바퀴만 보고 있었네.","거울을 돌려놓자 지한과 눈이 마주친다. “이제 나오셔도 돼요. 제가 보고 있어요.”");
            To("레버 옆으로","walk","mirrorDone");break;
        case "lever":
            PlanPanel(PortTitle(),"철제 팔 하나는 레일을 잠그고 하나는 사람들을 밀어낸다.\n건우   저놈이 막고 있는 게 사람이야, 수레야?\n나래   멈춰! 저거부터 부수면 승강기가 혼자 출항해!",WatchHint());
            To("바퀴를 받친다","block");break;
        case "block":
            PlanPanel(PortTitle(),"받침목을 괴니 팔이 한 뼘 물러난다. 나무가 미끄러지자 곧바로 되짚는다.\n바닥의 두 발자국은 화살표가 뒤집히는 자리 바깥에 있다.",WatchHint());
            To("걸쇠를 살핀다","turnOut");To("편성을 바꾼다","regroup");break;
        case "regroup":
            PlanPanel(PortTitle(),"나무를 누를 한 사람을 정한다. 네 사람은 철제 팔 앞으로.","역회전 · 방어   /   정회전 · 걸쇠");
            WatchChoices("block");break;
        case "turnOut":
            PlanPanel(PortTitle(),"정회전 → 철제 팔이 벌어진다. 안쪽 걸쇠가 드러났다.",WatchHint());
            To("걸쇠를 공격한다",Has("firstLock")?"releaseArms":"turnIn","firstLock");To("방어한다","turnIn");break;
        case "turnIn":
            PlanPanel(PortTitle(), (Has("firstLock")?"첫 걸쇠가 열려 수레가 받침목까지 굴렀다.\n":"")+"← 역회전 · 화살표가 뒤집힌다. 방패판이 닫히며 팔이 밀려온다.",WatchHint());
            To("걸쇠를 공격한다","slip");To("발을 고정하고 방어한다","turnOut");break;
        case "slip":
            PlanPanel(PortTitle(), "칼끝이 튕기고 네 사람이 발판 끝까지 밀려난다. 받침목은 움직이지 않는다.\n"+reserve.Name+"   여기처럼, 발부터!","받침목을 그대로 두고 다시 선다.");
            To("재편성한다","regroup","-firstLock");break;
        case "releaseArms":
            PlanPanel(PortTitle(),"마지막 걸쇠가 풀린다. 팔이 바닥을 짚고 수레를 레일에 내려놓는다.\n해주   우리도 저렇게 좀 내려 주지.\n다섯이 모인다. 해주가 뛰어내리자 철제 팔이 뒤늦게 건우의 방패를 받는다.","건우   고맙네.");
            To("저울을 본다","scale","released");break;
        case "scale":
            PlanPanel(PortTitle(),"승강기와 운반 틀이 저울 위에 있다. 바늘이 왼쪽으로 기울었다.");
            To("평형추를 오른쪽으로","weight");To("왼쪽으로","tilted");break;
        case "tilted":
            PlanPanel(PortTitle(),"바늘이 왼쪽 끝에 닿았다.");
            To("평형추를 오른쪽으로","scale");break;
        case "weight":
            PlanPanel(PortTitle(),"「승강기와 운반 틀 합계 1,840kg」. 옛 전표에는 작은 글씨가 더 있다.\n「젖은 옷을 입은 여섯 명의 무게까지 감안할 것」\n도윤   여섯? 여기 다섯인데.     지한   조종사는 헤엄쳐 오시게?","수화기 너머에서 다혜가 웃는다.");
            To("무게를 알린다","bridgeBreak");break;
        case "bridgeBreak":
            PlanPanel(phone,"산비탈에서 돌이 구른다. 다혜   하나, 견인기 정지. 둘, 줄 고정. 셋……\n나래   다혜?     전화 · 다혜   수레 세워요! 가운데 다리 끊겼어요. 바로 밑이 조선소예요.\n건우가 받침목을 다시 쳐 넣는다. 산성 견인등이 꺼지고 폐선에 작은 불 하나가 남는다.","전화 · 다혜   그거 끄지 마요. 제가 집에 갈 때 보는 불이에요.");
            To("아래를 비춘다","lamp");break;
        case "lamp":
            PlanPanel(phone,"손전등을 거두자 주황빛이 산성까지 닿는다. 나래가 1,840kg 전표를 접어 넣는다.\n전화 · 다혜   등 안에 글씨 보이세요?","운반 틀은 받침목에 고정한다. 가벼운 점검 수레만 끊어진 자리로 보낸다.");
            To("점검 계단을 내려간다","salt","ticket");break;
        case "salt":
            PlanPanel("6장  /  빈 좌석 · 점검 계단","절벽 아래, 옛 노선 신호등을 덮은 소금이 엄지에 묻어난다.");
            To("소금을 닦는다","homeLight");break;
        case "homeLight":
            PlanPanel("조선소 신호등  /  전화 · 산성 견인기","「다혜. 이쪽이 집. 또 지나치면 그냥 자라.」\n해주   조종사 맞아?     전화 · 다혜   손잡이 안 내려놓으면 그쪽 말 다 들려요.\n해주가 얼른 끊는다. 곧장 벨이 울린다.");
            To("수화기를 다시 든다","alone");break;
        case "alone":
            PlanPanel("조선소 신호등  /  전화 · 산성 견인기","전화 · 다혜   ……왜 끊어요. 계속 말해 줘요. 저 혼자 여기서 줄 감고 있단 말이에요.\n해주   아까 산 위에서 배를 봤거든.     전화 · 다혜   ……얼마나 큰데요?\n해주   네가 지금 앉은 것보다 커. 한참 커.","수화기 너머로 줄 감는 소리가 일정해진다.");
            To("등 아래 분기기를 민다","branchRail");break;
        case "branchRail":
            PlanPanel("조선소  /  옛 노선","건우의 장화 앞에서 풀숲이 갈라진다. 녹슨 레일 두 줄이 조선소 안으로 이어진다.","건우   조선소에서 산성으로 올라가던 옛길이군.");
            To("조선소 옛 노선에 들어선다","walk","yard","yard06");break;
        case "yardLimit":
            PlanPanel("조선소  /  옛 노선","나래가 전표를 하중판 옆에 댄다. 1,840 / 1,800kg.\n나래   사십 킬로 넘쳐. 네가 내리겠다는 소리는 하지 마, 도윤. 아직 타지도 않았으니까.","분기기 옆에 공구함이 있다. 선반 아래로는 볼트 자국이 보인다.");
            To("전표를 나래에게 돌려준다","walk","limitKnown");break;
        default:return YardScene();
        }
        return true;
    }
}
