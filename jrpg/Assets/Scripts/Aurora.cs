public sealed partial class Chronicle
{
    bool Airborne {get{return Has("liftOff")&&!Has("onShingle");}}
    bool ChartComplete {get{return Has("ridgeRead")&&Has("holesRead")&&Has("palmRead");}}
    string FlightGoal(){
        if(Has("riverSky"))return "해주   물살 없는 쪽으로 대. 물새가 내려앉는 자갈톱을 봐.";
        if(Near(300,420))return Has("railView")?"건우가 방패를 유리에서 멀찍이 뗀다.":"끊어진 선로 너머로  ·  Enter";
        if(Near(860,300))return Has("cloudView")?"오로라호의 그림자가 구름을 건넌다.":"구름 위로  ·  Enter";
        return "방향키로 기수와 고도를 바꾼다. 첫 물길로 가려면 항로를 연다.";
    }
    void InspectSky(){
        if(Has("riverSky")){
            if(Near(1000,445))Enter("shingleLanding");
            else if(Near(345,325)&&!Has("bendView"))Enter("riverBend");
            else fieldMessage="물새들이 오른쪽 얕은 여울로 모여든다. 자갈톱까지 내려가자.";
        }else if(Near(300,420)&&!Has("railView"))Enter("railView");
        else if(Near(860,300)&&!Has("cloudView"))Enter("cloudView");
        else Enter("setRiver");
    }
    void DrawAirship(float x,float y,float scale){
        float d=rightward?scale:-scale;
        c.Shadow(x,y+17*scale,26*scale,5*scale);
        c.Line(x-28*d,y-6*scale,x+26*d,y-6*scale,22*scale,"#713D32");
        c.Line(x-29*d,y-10*scale,x+26*d,y-10*scale,16*scale,"#D79D59");
        c.Line(x-21*d,y-13*scale,x+21*d,y-13*scale,5*scale,"#FFE3A0");
        for(int i=-1;i<=1;i++)c.Line(x+i*15*d,y-17*scale,x+i*13*d,y+6*scale,2*scale,Ink);
        c.Line(x-7*d,y+10*scale,x+14*d,y+10*scale,9*scale,Ink);
        c.Line(x-9*d,y+8*scale,x+15*d,y+8*scale,3*scale,Mint);
        c.Line(x-26*d,y-7*scale,x-42*d,y-21*scale,7*scale,"#973D27");
        c.Line(x-26*d,y-7*scale,x-42*d,y+2*scale,5*scale,"#973D27");
        for(int i=0;i<3;i++)c.Rect(x+(i*6-5)*scale,y+7*scale,3*scale,3*scale,Gold);
        c.Line(x-16*d,y+12*scale,x-23*d,y+6*scale,3*scale,Gold);
    }
    void PineBank(float x,float y){
        c.Rect(x-2,y-22,4,22,"#684F3F");
        for(int i=0;i<3;i++){
            int w=6+i*4;
            c.Line(x-w,y-19+i*6,x,y-25+i*5,6,"#163F43");
            c.Line(x,y-25+i*5,x+w,y-19+i*6,6,"#163F43");
        }
    }
    void DrawSky(){
        bool river=Has("riverSky");
        c.Rect(0,80,1280,640,river?"#38625E":"#23567A");
        for(int i=0;i<16;i++){
            float x=i*91-(cx*.06f);
            float peak=162+(i*71)%104+cy*.13f;
            for(int j=0;j<22;j++){
                int w=6+j*6;
                c.Rect(x-w,peak+j*7,w*2,8,river?"#508569":j<4?"#AAC8C5":"#477D90");
            }
            PineBank(x,peak+119);
        }
        if(river){
            for(int i=0;i<2;i++){
                c.Line(0,411,545,220+205*i,80,"#73C3BA");
                c.Line(545,220+205*i,1280,460,80,"#73C3BA");
            }
            c.Line(927,448,1064,438,35,"#EACF96");
            for(int i=0;i<36;i++){
                int x=20+i*34;
                c.Line(x,392+x*.038f,x+12,392+x*.038f,2,"#B7E0CF");
                PineBank(x,500+i*7%31);
            }
            for(int i=0;i<5;i++){
                int x=695+i*54,y=337+i*19;
                c.Line(x-10,y-6,x,y,3,White);c.Line(x,y,x+10,y-6,3,White);
            }
            DrawPin(345,325,"다른 굽이");DrawPin(1000,445,"자갈톱");
        }else{
            for(int i=0;i<28;i++){
                float x=i*48-cx*.04f,y=493+(i*67)%37;
                c.Rect(x,y-16,32,22,"#C79964");
                c.Rect(x+10,y-9,9,15,Ink);
                c.Line(x-7,y-14,x+16,y-26,8,"#142D42");
                c.Line(x+16,y-26,x+39,y-14,8,"#142D42");
            }
            for(int i=0;i<14;i++){
                int x=28+i*92;
                if(x>232&&x<370)continue;
                float y=493-x*.244f;
                c.Rect(x-5,y,10,79,"#704C39");
                c.Line(x,y+28,x-23,y+4,5,"#704C39");
            }
            c.Line(0,498,232,441,11,Ink);c.Line(370,400,1280,180,11,Ink);
            c.Line(0,493,232,436,3,Gold);c.Line(370,395,1280,175,3,Gold);
            for(int i=0;i<10;i++){
                float x=150*i-cx*.11f,y=149+i%3*18;
                for(int j=-6;j<=6;j++){
                    int w=76-j*j*2;
                    c.Rect(x-w,y+j*4,w*2,5,"#B8D9E3");
                }
            }
            DrawPin(300,420,"끊어진 선로");DrawPin(860,300,"구름 위");
            if(cy<355)c.Text("제비 표식  ·  첫 물길로",465,96,350,47,19,Gold,1,true);
        }
        DrawAirship(cx,cy,1.35f);
    }
    void DrawChart(){
        if(Has("riverSong")){DrawRiver();return;}
        c.Rect(0,65,1280,178,"#102337F0");
        if(Has("riverSky")||scene=="crossRiver"){
            c.Line(210,210,570,113,35,Mint);
            c.Line(570,113,1100,202,35,Mint);
            c.Line(210,210,1100,202,25,Mint);
            c.Line(870,180,1000,183,17,Gold);
            if(scene=="glassStart"||scene=="pineRoll")c.Diamond(scene=="glassStart"?673:507,141,14,"#BA7544");
            return;
        }
        if(Has("pilotSigned")||scene=="brass"||scene=="invitation"){
            DrawAirship(391,165,3);
            c.Text("오로라호",640,102,400,54,29,Gold,1,true);
            if(Has("pilotSigned"))for(int i=0;i<6;i++)c.Line(690+i*54,178,708+i*54,204,3,Mint);
            return;
        }
        c.Rect(292,80,696,147,"#F1DDB5");
        if(Has("wallPlan")){
            for(int i=0;i<4;i++)c.Ring(338+i%2*600,107+i/2*93,7,1,Ink,4);
            c.Text("배 밑 본  ·  네 모서리",399,128,480,52,21,Ink,1,true);
        }else{
            c.Line(335,192,590,130,8,"#348A91");
            c.Line(590,130,910,193,8,"#348A91");
            if(Has("ridgeRead"))c.Line(590,130,916,101,5,"#348A91");
            if(Has("holesRead"))for(int i=0;i<8;i++)c.Ring(350+i*82,156,6,1,Ink,3);
            if(Has("palmRead"))c.Text("손바닥 자국",326,92,200,36,18,Ink);
        }
    }
    void SignPilot(){
        Mark("pilotSigned");
        SetWatch(reserve.Id,5);
        Enter("crewSix");
    }
    void FormationChoices(){
        string done=Has("inAra")?"circleTeam":Has("riverSong")?"fordTeam":"crewReady";
        for(int i=0;i<6;i++){
            int id=i;
            if(scene=="pickFirst")Choice(CrewNames[id]+" 대기",()=>Enter("pickNext"+id));
            else{
                int first=scene[scene.Length-1]-'0';
                if(id!=first)Choice(CrewNames[id]+" 대기",()=>{SetWatch(first,id);Enter(done);});
            }
        }
        To("편성 유지",done);
    }
    bool FlightScene(){
        const string maps="격납고  /  건우의 수문 지도";
        const string mount="격납고  /  승강기 장착";
        const string deck="오로라호  /  첫 출항";
        const string sky="서기 1000년  /  백야 산성 상공";
        const string river="기원전 2000년  /  시원지";
        switch(scene){
        case "breakwater":
            PlanPanel(maps,"푸른 선이 옆문에 닿아 언덕 아래서 끊긴다.\n건우   안으로 물이 든다고 쌓은 거야. 조선소 문이 방파제 노릇을 하고 있어.\n다혜   그럼 밖에다 길을 하나 더 내면…….","해주   그 물 나가는 쪽에 누가 사는데?");
            To("나머지 일곱 항구를 펼친다","chartDesk");break;
        case "chartDesk":
            PlanPanel(maps,"다른 항구의 푸른 선도 종이 끝에서 잘렸다. 조선소 도면 아래 기름 묻은 뒷장이 보인다.","세 장의 모서리를 눌러 두면 따로 보던 자국을 겹쳐 볼 수 있다.");
            if(!Has("ridgeRead"))To("산등성이 맞추기","ridgeRead","ridgeRead");
            if(!Has("holesRead"))To("등불에 비추기","holesRead","holesRead");
            if(!Has("palmRead"))To("손바닥 자국에 먹지 대기","palmRead","palmRead");
            break;
        case "ridgeRead":
            PlanPanel(maps,"연필로 그린 능선이 맞물린다. 가장 낮은 골짜기에 해솔항의 부두가 있다.\n해주   어라. 우리 집 앞에서 바다로 나가는 강이 두 줄이네?");
            To(ChartComplete?"세 자국을 포갠다":"다른 자국을 본다",ChartComplete?"dryRiver":"chartDesk");break;
        case "holesRead":
            PlanPanel(maps,"등불 앞에 해도를 든다. 끊긴 선들이 여덟 구멍을 통과한다.\n도윤   구멍 옆에 다 솔방울이 하나씩 있어.\n오른쪽 강줄기 끝은 찢겨 나갔다.");
            To(ChartComplete?"세 자국을 포갠다":"다른 자국을 본다",ChartComplete?"dryRiver":"chartDesk");break;
        case "palmRead":
            PlanPanel(maps,"나래의 먹지에 그려진 여섯 손가락 아래로 눌린 글씨가 이어진다.\n「물이 들기 전에 아래 마을에서 잘 곳을 물을 것」\n승선부에서 같은 손을 짚자 한 장이 열린다.","「기원전 2000년, 시원지. 첫 물길을 파는 날」");
            To(ChartComplete?"세 자국을 포갠다":"다른 자국을 본다",ChartComplete?"dryRiver":"chartDesk");break;
        case "dryRiver":
            PlanPanel(maps,"나래   오백 년 도면엔 오른쪽 강이 벌써 없어. 원래 어디로 나갔는지 모르면…….\n다혜   우리 문 열다 남의 집 벽을 뜯겠네요.\n다혜가 천장 손잡이를 끌어내린다.","해주   잡아 줄까?     다혜   네. 제가 아래서 길이 좀 재게요.");
            To("해주가 줄을 붙든다","twoCircles");break;
        case "twoCircles":
            PlanPanel(maps,"매듭을 한 뼘 낮춘다. 줄자 아저씨 자리에 앉은 해주의 손이 손잡이를 감싼다.\n다혜가 분필로 사라진 강 끝에 원을 그린다. 조선소 옆문에도 하나.\n다혜   먼저 강이 바다에 닿던 데를 찾아요. 그다음엔 목수들 만나러 가요. 두 번째는 지우지 마요.","도윤   네가 가지고 있어. 가야 할 데는 조종사가 제일 잘 알잖아.");
            To("도면을 선실 벽에 건다","refit","wallPlan");break;
        case "refit":
            PlanPanel(mount,"건우가 옆길 끝에 두었던 발판을 한 장씩 건넨다. 다혜가 볼트를 조인다.\n나래가 배 밑 본을 펴자 네 모서리의 제비 부리가 선체의 자국과 맞는다.","발판 두 장 재장착. 승강기와 운반 틀 1,840kg.");
            To("네 모서리를 맞춰 승강기를 올린다","stretcher","boardsOn","-boardsOff");break;
        case "stretcher":
            PlanPanel(mount,"나래가 승선부를 황동 받침에 올려 두 손으로 잡는다. 걸쇠가 잠기자 손을 놓는다.\n남은 틈은 손바닥 하나. 들것을 든 지한의 손등이 문틀을 비켜 간다.\n지한   이만큼 비워 둔 사람, 손 한번 제대로 찧어 봤네.","다혜가 손등이 지나간 자리에 연필로 짧은 선을 긋는다.");
            To("줄자를 다시 편다","pencilWidth","liftMounted");break;
        case "pencilWidth":
            PlanPanel(mount,"다혜   반장님한테 세 번이나 줄여 달랬어요. 의자 하나 더 들어간다고.\n지한   그랬으면 전 여기서부터 옆걸음으로 다녔겠네요.\n지한이 들것을 든 채 게처럼 두 걸음 걷는다. 다혜가 웃다가 선 옆에 폭을 적는다.");
            To("마지막 잠금쇠를 채운다","brass","widthMark");break;
        case "brass":
            PlanPanel(mount,"유리 바닥 아래 해도가 밝아진다. 승강기 바늘은 연도, 조타륜은 장소를 가리킨다.\n다혜가 제 옷소매로 계기판을 닦는다. 황동 이름판에 빛이 흐른다. 「오로라호」\n다혜   저 나사 하나 때문에 다들 퇴근을 못 했어요. 날면 덜컹거릴 거라고.","다혜가 손톱으로 나사 머리를 민다. 끄떡없다.");
            To("나래가 승선부를 펼친다","invitation");break;
        case "invitation":
            PlanPanel(mount,"나래   다혜. 먼저 물어볼게요. 어디까지 같이 갈래요?\n다혜   저 두 동그라미 다 지우면요?\n나래   그때 또 물어볼게요.","다혜가 기름 묻은 손을 작업복에 닦고 여섯 번째 줄에 이름을 쓴다.");
            Choice("마지막 획을 따라간다",SignPilot);break;
        case "crewSix":
            PlanPanel(deck,"조종사 다혜 합류  ·  오로라호 획득\n여섯 번째 귀환선이 조종석까지 이어진다.","출전   "+ActiveCrew+"     /     대기   "+WaitingCrew);
            To("출항 허가를 묻는다","permit");To("네 명을 다시 고른다","pickFirst");break;
        case "crewReady":
            PlanPanel(deck,"출전   "+ActiveCrew+"\n대기   "+WaitingCrew,"여섯 명이 모두 승선했다.");
            To("출항 허가를 묻는다","permit");To("네 명을 다시 고른다","pickFirst");break;
        case "permit":
            PlanPanel(deck,"건우   이 배, 출항 허가는 받았나?\n다섯 사람이 건우의 인장을 본다. 건우가 장갑을 벗는다.\n건우   ……들어 보니 내가 해 줘야 할 것 같군.");
            To("해도를 펼친다","course");break;
        case "course":
            PlanPanel(deck,"같은 해안이 눈금 아래 포개진다. 오백 년 조선소에 분필 동그라미.\n기원전 2000년에는 그 아래로 푸른 강이 지나간다.","이번 항로는 시원지로 이어진다.");
            To("시원지 · 첫 물길","cabinRound","routeSet");if(!Has("circleSeen"))To("조선소 원을 먼저 짚는다","circleSee","circleSeen");break;
        case "circleSee":
            PlanPanel(deck,"다혜가 손톱으로 사라진 물길을 따라간다.\n다혜   여기 문을 내면 어디로 빠지는지, 그거 하나만 더 보고요.");
            To("시원지 · 첫 물길","cabinRound","routeSet");break;
        case "cabinRound":
            PlanPanel(deck,"해도 귀퉁이에서 첫 물길까지 선이 이어진다. 항로가 정해졌다.","출전   "+ActiveCrew+"     /     대기   "+WaitingCrew);
            To("출항한다","countSix");
            if(!Has("deckRope"))To("작업대","deckRope","deckRope");
            if(!Has("deckWindow"))To("창가","deckWindow","deckWindow");
            if(!Has("deckSeat"))To("표시 없는 좌석","deckSeat","deckSeat");break;
        case "deckRope":
            PlanPanel(deck,"해주가 조종석 옆에 밧줄을 건다.\n해주   전화 안 될 때 써. 두 번.\n다혜가 줄 끝을 손목에 한 바퀴 감는다.");
            To("선실로","cabinRound");break;
        case "deckWindow":
            PlanPanel(deck,"덧창이 열리자 살대 사이로 쪼개졌던 백야의 산줄기가 한 번에 이어진다.\n지한   무서우면 눈 감아도 돼요.\n건우   그럼 바늘은 자네가 잡게.","건우가 꿰매던 장갑을 지한에게 내민다.");
            To("선실로","cabinRound");break;
        case "deckSeat":
            PlanPanel(deck,"등받이를 세운다. 조종석에서는 보이지 않던 산성 전체가 창에 담긴다.\n다혜가 문가에서 잠깐 바라보다 조종석으로 돌아간다.");
            To("선실로","cabinRound");break;
        case "countSix":
            PlanPanel(deck,"다혜   하나, 연료 열고. 둘, 고정핀 확인. 셋…….     지한   흡기구, 깨끗해요.\n해주   줄 풀었어.     건우   항로 비었다.     나래   시각 맞췄어요.\n통로를 따라 세던 도윤이 조종석 바로 뒤에서 멈춘다.     도윤   여섯. 다 탔어.","다혜가 입술로 한 번 더 센다. 계기판이 떨린다. 덜컹거리지 않는다.");
            To("지한이 야간반 소매를 접어 가방에 넣는다","callNight","-sleeveDash","sleeveBag");break;
        case "callNight":
            PlanPanel(deck,"다혜   해솔 야간반, 들리면 받아요. 오로라호, 여섯 명 태우고 출항합니다.\n수신등은 꺼진 채다.");
            To("기다린다","answerRope");break;
        case "answerRope":
            PlanPanel(deck,(Has("deckRope")?"해주가 작업대에 걸어 둔 줄을 두 번 당긴다.":"해주가 다혜 눈앞에서 등받이를 두 번 두드린다.")+"\n다혜가 손등으로 같은 박자를 돌려준다. 지상에서는 아무 대답도 없다.\n다혜   셋. ……올라갑니다.");
            To("조종간을 당긴다","rise");break;
        case "rise":
            PlanPanel(sky,"창을 가득 채웠던 격납고 문틀이 아래로 미끄러진다.\n큰 날개 밑으로 작은 부리가 보인다. 물고기 꼬리가 달렸다.\n잠긴 해솔항에서 동벽까지 레일이 이어진다. 기와와 함석지붕 너머로 소나무 능선이 굽는다.","도윤   우리 저걸 다 걸어왔어?     다혜   어느 쪽으로 갈까요?");
            To("기수를 돌린다","freeSky");break;
        case "freeSky":
            PlanPanel(sky,"도윤   레일이…….\n다혜   이젠 없어도 돼요.","방향키나 클릭으로 좌우와 높이를 바꾼다. 경유지는 건너뛰어도 된다.");
            To("하늘로","walk","liftOff");break;
        case "railView":
            PlanPanel(sky,"끊어진 구간을 날아서 건넌다. 건우가 아래를 보다 방패로 유리를 친다.\n건우   ……수리비 견적부터 냈는데.\n다혜가 기수를 돌려 반대쪽에서도 한 번 건너 준다.");
            To("기수를 돌린다","walk","railView");break;
        case "cloudView":
            PlanPanel(sky,"산봉우리와 오로라호의 그림자만 남는다. 해주가 신을 벗는다.\n해주   발만 좀 담가 보고 싶어서.\n지한이 말없이 양말을 받아 준다.");
            To("구름 아래로","walk","cloudView");break;
        case "setRiver":
            PlanPanel(sky,"조타륜으로 시원지의 강 어귀를 짚는다. 조종석 밑으로 여섯 귀환선이 스친다.");
            To("첫 물길로 · 태엽을 감는다","crossRiver");To("조금 더 날아본다","walk");break;
        case "crossRiver":
            PlanPanel(river,"등대가 낮아지고 항구의 벽돌이 사라진다. 다혜가 마지막 길잡이 불에 손을 흔든다.\n두 갈래 강이 유리창을 가득 채운다.","해주   여기서부턴 내가 길 알아. 물살 없는 쪽으로 대.");
            To("강 어귀로","walk","riverSky");break;
        case "riverBend":
            PlanPanel(river,"물새들이 한꺼번에 몸을 기울여 얕은 여울 쪽으로 내려앉는다.");
            To("물새를 따라간다","walk","bendView");break;
        case "shingleLanding":
            PlanPanel(river,"엔진이 멎는다. 툭. 툭. 나무가 갈라진다.\n다혜   저거, 우리 배에서 나는 소리 아니죠?");
            To("자갈톱에 문을 연다","pineRoll","onShingle");break;
        case "pineRoll":
            PlanPanel(river,"강가에서 한 사람이 돌도끼로 통나무를 찍고 있다.\n솔방울 하나가 굴러온다. 지한이 발끝을 살짝 들어 길을 터 준다.","아이들   하나 받으면 하나 보내.");
            To("솔방울을 따라간다","glassStart");break;
        case "glassStart":
            VoyagePanel(river,"아이가 지한의 발밑을 지난 솔방울을 반으로 갈라진 유리관에 넣는다.\n맞은편 아이의 손바닥이 관 끝을 막는다.","아이들   둘을 받으면 둘을 보내.","Origins");
            To("아이들의 다음 가락을 기다린다","threeCones","riverSong");break;
        case "pickFirst":
        case "pickNext0":case "pickNext1":case "pickNext2":
        case "pickNext3":case "pickNext4":case "pickNext5":
            VoyagePanel(Has("inAra")?"거울 수조":Has("riverSong")?"시원지  /  둑 위로":deck,scene=="pickFirst"?"첫 번째 대기자를 고른다.":CrewNames[scene[scene.Length-1]-'0']+"와 함께 대기할 한 명을 고른다.","두 사람을 정하면 나머지 네 명이 출전한다.",Has("inAra")?"Arcana":Has("riverSong")?"Origins":"Morning");
            FormationChoices();break;
        default:return RiverScene();
        }
        return true;
    }
}
