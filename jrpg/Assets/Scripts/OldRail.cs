public sealed partial class Chronicle
{
    bool YardReady {get{return Has("shelfSeen")&&Has("toolsSeen");}}
    bool AtSeats {get{return Has("sleeveDash");}}
    string YardGoal(){
        if(Airborne)return FlightGoal();
        if(Has("sideDoor"))return "도면에 있던 조선소 옆문. 건우가 수문 지도를 꺼낸다.";
        if(Has("handles"))return "혼자 밤새 의자를 달았단다. 어젯밤으로 가는 홈이 있는지 원판을 보자.";
        if(AtSeats)return "조종석 뒤로 두 걸음. 등받이가 접혀 있다.";
        if(Has("hangar"))return "격납고 안에서 다혜가 둘까지만 세고 있다. 조종석 창으로.";
        if(!Has("limitKnown"))return "다혜는 산성에 있다. 조선소 분기기 옆 하중판을 살피자.";
        if(YardReady)return "두 장의 발판이 같은 볼트로 고정됐다. 하중판 아래 저울을 보자.";
        if(Has("toolsSeen"))return "볼트 자리가 닳았다. 선반의 무게 표시를 보자.";
        if(Has("shelfSeen"))return "한 장에 25kg. 분기기 옆 공구함을 열어 보자.";
        return "전표는 1,840. 옛길은 1,800까지. 내릴 수 있는 짐을 찾아보자.";
    }
    void YardPins(bool inspect){
        if(Airborne){if(inspect)InspectSky();return;}
        if(Has("hangar")){
            if(Has("sideDoor"))PlanPin(inspect,600,"수문 지도","mapEdge");
            else if(Has("handles"))PlanPin(inspect,900,"원판","dateDial");
            else if(AtSeats)PlanPin(inspect,420,"등받이","spool");
            else PlanPin(inspect,650,"조종석 창","intake");
            return;
        }
        if(Has("limitKnown")){
            if(!Has("shelfSeen"))PlanPin(inspect,300,"선반","shelfMass");
            if(!Has("toolsSeen"))PlanPin(inspect,570,"공구함","toolBolts");
        }
        if(!Has("limitKnown")||YardReady)
            PlanPin(inspect,880,YardReady?"저울":"하중판",YardReady?"scaleTrial":"yardLimit");
        else if(inspect&&Near(880,400))fieldMessage=YardGoal();
    }
    string SignalCrew(){return "발판   "+ActiveCrew+"     /     신호기   "+reserve.Name+"     /     조종석   다혜";}
    void DrawYard(){
        if(Has("sideDoor")){DrawChart();return;}
        c.Rect(0,65,1280,177,"#102337ED");
        if(!Has("hangar")){
            if(!Has("limitKnown")&&scene=="walk"){
                c.Text("운반 틀    1,840 kg       /       옛 선로    하중판 →",290,115,700,65,23,Mist,1,true);
                return;
            }
            bool detached=Has("boardsOff");
            int count=detached||scene=="bothTrial"?2:scene=="oneTrial"?1:0;
            int mass=1840-count*25;
            c.Text(detached?"운반 틀 · 발판 분리 완료":count==0?"계량 전표  /  옛 노선 한도":"저울 모의 계량",140,93,470,44,20,Mist);
            c.Text(mass.ToString("N0",System.Globalization.CultureInfo.InvariantCulture)+" / 1,800 kg",140,143,470,60,29,mass>1800?Gold:Mint);
            c.Rect(680,127,290,65,"#806049");
            for(int i=0;i<2;i++){
                bool off=i<count;
                int x=(off?1020:710)+i*(!off?130:88);
                c.Rect(x,off?184:103,78,29,off?Mint:Gold);
            }
            return;
        }
        if(AtSeats){
            for(int i=0;i<4;i++){
                int x=270+i*205;
                c.Rect(x,111,142,89,i==3?"#695445":"#885F42");
                c.Rect(x-7,195,156,16,Gold);
                if(i<3&&(Has("handles")||scene=="windowSeat"||scene=="reach"||scene=="tonight"))c.Text(i==1?"대패":i==0?"줄자":"가위",x,125,142,53,20,White,1,true);
            }
            c.Line(956,68,969,95,4,Mist);c.Ring(969,100,10,1,Gold,3);
            return;
        }
        if(scene=="glide"||scene=="wingsIn"||scene=="gust"||scene=="closeIn"){
            bool single=scene=="glide",both=scene=="gust";
            for(int i=0;i<4;i++){
                int x=200+i*205;
                bool target=both||(single&&i==GlideIndex);
                c.Rect(x-85,82,170,9,target?Gold:Mist);
                Actors.Draw(c,survivors[i].Id,x,192,2,"idle",0,true);
                c.Text((target?"▼ ":"")+survivors[i].Name,x-90,196,180,36,18,target?Gold:White,1,true);
            }
            DrawCliffBird(1050,146,single||both);
            c.Text(both?"양쪽":single?(GlideIndex==0?"왼쪽":"오른쪽"):"날개 접힘",950,191,205,42,21,Gold,1,true);
        }else if(scene=="nest"||scene=="birdAway"){
            DrawCliffBird(635,155,true);
        }else c.Text("산성 격납고    /    승강기 고정",370,121,540,60,22,Mint,1,true);
    }
    void DrawCliffBird(int x,int y,bool open){
        for(int side=-1;side<=1;side+=2){
            int dx=side*(open?67:30),dy=open?-35:22;
            c.Line(x,y,x+dx,y+dy,24,"#71939B");
            for(int i=0;i<4;i++){
                int tip=open?142-i*17:37-i*7;
                c.Line(x+dx,y+dy+i*4,x+side*tip,y+(open?-48+i*16:39),9,i==0?Gold:Mist);
            }
        }
        c.Diamond(x,y,29,"#426479");
        c.Diamond(x-10,y-3,4,White);c.Diamond(x+10,y-3,4,White);
        c.Diamond(x,y+11,8,Gold);
    }
    int GlideIndex {get{return Has("ropeWalk")?3:0;}}
    void WingMiss(bool single){
        if(single)Mark("glideHit");
        Mark(Has("retryFlag")?"laterRetry":"retryFlag");
        Enter("wingFall");
    }
    bool YardScene(){
        const string yard="조선소  /  옛 선로";
        const string line="옛 선로  /  전화 · 산성 견인기";
        const string bay="산성 격납고  /  정비 발판";
        const string cabin="조종석 뒤  /  빈 좌석";
        switch(scene){
        case "shelfMass":
            PlanPanel(yard,"선반에 걸린 운반 틀의 옆면도. 접이식 발판 아래 ‘한 장 25kg’.\n지한   여기 봐. 글씨가 발판에 가려져 있었어.");
            To("무게를 적는다","walk","shelfSeen");break;
        case "toolBolts":
            PlanPanel(yard,"공구함 뚜껑 안쪽에 남은 기름 자국 두 쌍. 같은 크기의 볼트가 맞는다.\n건우   발판을 양쪽 다 뗄 수 있겠어.");
            To("공구함을 닫는다","walk","toolsSeen");break;
        case "scaleTrial":
            PlanPanel(yard,"분기기 바닥에 바퀴 네 개가 새겨졌다. 빈 점검 수레로 저울을 눌러 본다.\n나래가 전표의 무게에 바늘을 맞춘다.","실제로 풀기 전에 저울에서 먼저 빼 본다.");
            To("한 장만 뺀다","oneTrial");To("둘 다 빼 본다","bothTrial");break;
        case "oneTrial":
            PlanPanel(yard,"나래   아직 십오 킬로 초과야.\n도윤   내가 들고 걸을게.\n나래   들 거면 이십오짜리를 통째로 들어. 십오만 뜯지 말고.","반대쪽 발판에도 같은 볼트 자리가 있다.");
            To("두 번째도 빼 본다","bothTrial");break;
        case "bothTrial":
            PlanPanel(yard,"바늘이 한계선 바로 안쪽에 멎는다. 작은 덮개가 열리고 두 사람의 발자국이 보인다.\n지한   발자국은 여기서부터 선로 밖으로 이어져요.","해솔항 쪽 받침목은 그대로다. 두 발판은 옆길로 옮긴다.");
            To("운반 틀 발판 두 장을 분리한다","companions","boardsOff");To("다시 잰다","scaleTrial");break;
        case "companions":
            PlanPanel(yard,"빈 점검 수레를 먼저 보낸다. 승강기는 받침목에, 발판 두 장은 길가에 남겨 둔다.","도윤과 한 사람은 옆길로. 나머지 셋은 앞뒤 분기기를 지킨다.");
            To("건우와 걷는다","shieldWalk","shieldWalk");To("해주와 걷는다","ropeWalk","ropeWalk");break;
        case "shieldWalk":
            PlanPanel(yard,"건우가 도윤을 절벽 안쪽으로 밀어 넣고 바깥에 선다.\n건우   자네가 내 쪽으로 넘어지면 내가 받지. 내 방패가 자네 쪽으로 넘어지면 누가 받나?\n중간 지점에서 도윤이 말없이 방패 아래를 함께 든다.","빈 수레의 마지막 바퀴가 건너편에 닿는다.");
            To("분기기 신호를 확인한다","carry","cartAcross");break;
        case "ropeWalk":
            PlanPanel(line,"해주   물속에서 줄을 두 번 당기면 엄마가 두 번 당겨 줘. 그쪽으로 올라가.\n수화기 너머로 줄 감는 소리가 멎는다. 견인줄이 짧게 두 번 당겨진다.\n해주가 줄을 두 번 튕겨 준다.","빈 수레의 마지막 바퀴가 건너편에 닿는다.");
            To("분기기 신호를 확인한다","carry","cartAcross");break;
        case "carry":
            PlanPanel(line,"점검 수레가 선로를 비웠다. 양쪽에서 분기기를 고정한다.\n도윤이 발자국을 따라 돌아간다. 이번엔 발판을 한 장씩 나른다.","선로와 나란한 좁은 길. 사람은 운반 틀에 올라타지 않는다.");
            To("두 장을 옆길 끝에 내려놓는다","clearRails","boardsAcross");break;
        case "clearRails":
            PlanPanel(line,"건우   발판 둘, 옆길 끝. 다섯 명 모두 선로 밖.\n전화 · 다혜   이쪽도 준비됐어요. 제가 당길게요.","운반 틀과 승강기만 선로에 남았다.");
            To("받침목을 빼고 출발을 알린다","winch","towing");break;
        case "winch":
            PlanPanel(line,"나래가 마지막 바퀴를 따라 옆길로 오른다. 견인기가 멎는다.\n승강기를 정비 발판에 고정하자 비행선이 격납고 밖으로 한 뼘 끌려 나간다.","지붕 위를 훑고 지나가는 날개 그림자.");
            To("산성 격납고로","walk","hangar","-towing");break;
        case "intake":
            PlanPanel(bay,"다혜   하나, 연료 잠그고. 둘, 고정핀 뽑고. 셋, 흡기구…… 하나, 연료 잠그고.\n지한   다혜. 둘까지 했어요. 셋은 내가 볼게요. 어디예요?\n조종석 창에 손바닥이 붙는다. 손끝이 가리킨 흡기구에 찢어진 소매가 걸려 있다.");
            To("지한이 소매를 뺀다","nest","sleeveHand");break;
        case "nest":
            PlanPanel(bay,"휘파람이 멎자 괴수가 방향을 튼다. 절벽 둥지에서 작은 부리가 바위에 부딪힌다.\n환기통이 낮게 울린다. 괴수가 먹던 물고기를 내려놓고 입구를 막는다.\n나래   소리가 나는 데를 지키는 거야. 반대편으로 바람을 빼면?","다혜   열 수 있어요. 대신 한 번 열면 바로 내려와요.");
            To("정비 발판으로 내려간다","signal");break;
        case "signal":
            PlanPanel(bay,Has("retryFlag")?(Has("laterRetry")?"다혜가 창 안에서 깃발을 가리킨다.":"다혜   여기선 천이 먼저 보여요. 제가 짚어 드릴게요."):"다혜가 반대쪽 덮개를 한 치 연다. 천이 먼저 빨려 들고 뒤이어 발톱 그림자가 닿는다.","위에서 신호기를 잡을 한 명을 고른다. 나머지 네 명이 발판으로 내려간다.");
            for(int i=4;i>=0;i--){int id=i;Choice(CrewNames[id]+" 신호",()=>{SetWatch(id);Enter("glide");});}break;
        case "glide":
            PlanPanel(bay, (GlideIndex==0?"왼쪽":"오른쪽")+" 천막이 팽팽해진다. 깃발이 같은 쪽을 짚는다.\n첫 활공 · "+survivors[GlideIndex].Name+" 쪽으로 발톱 그림자가 번진다.\n"+(Has("glideHit")?reserve.Name+"   이번엔 이쪽 하나!":"다혜   천 당기는 쪽에 계신 분, 버텨요!"),SignalCrew());
            To(survivors[GlideIndex].Name+" 방어","wingsIn");Choice("공격한다",()=>WingMiss(true));break;
        case "wingsIn":
            PlanPanel(bay, "날개가 어깨를 스치며 뒤쪽 밧줄만 끊는다. 괴수가 좁은 환기통에 머리를 넣는다.\n신호 · "+reserve.Name+"   깃이 바닥에 닿았어!",SignalCrew());
            To("날개 접힘 · 집중 공격","gust","wingStrike");To("거리를 둔다","gust");break;
        case "gust":
            PlanPanel(bay, (Has("wingStrike")?"환기통 한쪽이 들린다.\n":"")+"양쪽 천막 · 전원 방어. 깃발이 가로로 눕는다.\n다혜   내 쪽 문도 열게요. 고개 숙여요!",SignalCrew());
            To("전원 방어","closeIn");Choice("공격한다",()=>WingMiss(false));break;
        case "closeIn":
            PlanPanel(bay,"돌풍이 지나갔다. 양쪽 천이 축 늘어진다. 괴수가 다시 날개를 접는다.",SignalCrew());
            To("집중 공격",Has("wingStrike")?"birdAway":"gust","wingStrike");To("다음 돌풍을 기다린다","gust");break;
        case "wingFall":
            PlanPanel(bay,"돌풍이 네 사람을 발판 안쪽 그물까지 밀어낸다. 다혜가 덮개를 닫는다.","견인기는 멎은 채다. 신호 담당부터 다시 정한다.");
            To("정비 발판에서 재편성","signal","-wingStrike");break;
        case "birdAway":
            PlanPanel(bay,"괴수가 환기통을 발톱에 낀 채 절벽 너머로 날아간다. 떨어진 통이 바위에 부딪힌다.\n다섯이 모인다. 흡기구 쪽에서 휘파람이 한 번 더 난다. 모두 고개를 숙인다.\n지한   ……이번 건 나예요. 죄송합니다.","다혜가 웃는다. 웃음이 멎고도 조종간에서 손을 떼지 못한다.");
            To("지한이 소매를 접어 계기판 위에 놓는다","walk","-sleeveHand","sleeveDash");break;
        case "spool":
            PlanPanel(cabin,"접힌 등받이를 펴자 실타래가 굴러나온다. 지한이 발로 멈춘다.\n다혜   가위는 재단사 언니. 대패는 반장님. 줄자 아저씨가 창가…….\n맨 끝 등받이 하나만 깨끗하다.","계기판에 접힌 소매. 손목에 ‘야간반’이 수놓여 있다.");
            To("다혜가 가위와 줄자 그림을 바꿔 끼운다","windowSeat");break;
        case "windowSeat":
            PlanPanel(cabin,"다혜   아니다. 그 아저씨 멀미해요. 바다 보면 더해요.\n해주   배 만드는 사람이?\n다혜   그래서 꼭 자기가 만든 배 탓을 해요. 남이 만든 배 타고도.","도윤   어제 여기서 기다렸어?");
            To("다혜의 손을 따라 올려다본다","reach");break;
        case "reach":
            PlanPanel(cabin,"다혜   어제는 의자가 없었어요. 시험 비행이라. 비워 두면 한 명이라도 더 태울 수 있잖아요.\n가장 낮은 손잡이가 다혜의 손끝에 간신히 닿는다.\n다혜   배부터 띄우고 뛰어내리랬는데…… 잡을 데가 없었어요. 내가 내민 게 저거였거든요.","손을 놓는다. 손잡이만 흔들린다.");
            To("기다린다","tonight");break;
        case "tonight":
            PlanPanel(cabin,"다혜   아침까지 의자 달았어요. 이제 그때로 내려가면 돼요. 어젯밤으로 맞춰 주세요.\n나래   ……이 눈금 봐요.");
            To("승강기 쪽으로","walk","handles");break;
        case "dateDial":
            PlanPanel(cabin,"서기 1000년. 원판을 당기면 바늘이 해솔항과 산성 사이만 오간다.\n나래   손끝에 홈이 걸리죠? 우린 이 길만 따라가요. 어젯밤 조선소로 이어진 홈은 없어요.\n다혜   그걸 지금 얘기해요? 아까 나 분명히 돌아간다고 했잖아요.","도윤   난 물 밑으로 내려간다는 줄 알았어.");
            To("다혜가 고개를 젓는다","listenSeat");break;
        case "listenSeat":
            PlanPanel(cabin,"다혜   그래서 아무도 안 물어봤어요? 내가 거기 가서 뭘 할 건지?\n도윤은 손잡이를 멈추려던 손을 거둔다. 다혜와 눈높이가 맞도록 발판에 앉는다.");
            To("미안해. 내가 먼저 물었어야 했어","apology","askedLate");To("내가 어젯밤에 못 구한 사람이 있어","warehouse","sharedLoss");break;
        case "apology":
            PlanPanel(cabin,"다혜   ……나도 몇 시에 갈 수 있냐고 먼저 물었어야 했어요. 무게부터 묻고.\n나래가 계량 전표를 내민다. 다혜가 숫자가 안 보이게 뒤집어 돌려준다.");
            To("수첩에 옆문을 그린다","sketch");break;
        case "warehouse":
            PlanPanel(cabin,"다혜   그 사람은요?\n도윤   오늘 거기 헝겊을 묶었어. 내가 또 문에 머리 박을까 봐. 그 사람이 챙겨 줬어.\n다혜   그분이 살아 있으면, 어떻게 나왔는지 물어봤어요?");
            To("수첩에 옆문을 그린다","sketch");break;
        case "sketch":
            PlanPanel(cabin,"도윤   내 기억엔 아직도 저 문이 막혀 있어. 윤 씨가 그러더라. 여기로 내가 자길 업고 나왔대.\n다혜   우리도 옆문이 있었어요. 도면에는. 거기다 벽돌을 쌓았어. 왜 그랬는지 아무도 모르고.\n나래   해솔 공사 명부에 조선소 목수들 이름도 있어요. 오백 년에 가면 물어볼 수 있어요.","다혜   그럼 그쪽부터 가요.");
            To("건우가 방패에서 지도를 꺼낸다","walk","sideDoor");break;
        case "mapEdge":
            PlanPanel(cabin,"다혜가 접어 둔 조선소 도면을 가져온다. 건우가 수문 지도의 모서리를 눌러 준다.","조선소 옆문 바로 앞에 옛 선로가 끊겨 있다.");
            To("옆문과 옛 선로를 맞춘다","breakwater");break;
        default:return FlightScene();
        }
        return true;
    }
}
