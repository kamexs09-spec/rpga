public sealed partial class Chronicle
{
    // eastAnswered owns the one call. dialled only advances its sender's viewpoint.
    void DrawExchange(){
        if(Has("gunwoo")){
            if(Has("railEnd")){
                c.Rect(270,86,740,132,"#604531");
                c.Rect(470,98,340,108,Ink);
                foreach(int x in new[]{454,826})foreach(int y in new[]{98,206}){
                    c.Line(x-10,y-6,x,y+3,4,Gold);c.Line(x,y+3,x+10,y-6,4,Gold);
                }
            }else{
                c.Rect(330,73,620,166,"#E5D3AE");
                for(int i=0;i<12;i++)c.Rect(392+i*43,208-i*10,31,3,Ink);
                c.Rect(363,186,23,36,White);
                c.Text("서류 운반 계단",377,90,250,40,20,Ink);
            }
            return;
        }
        if(Has("archive")){
            c.Rect(0,66,1280,178,"#132938F7");
            c.Rect(110,90,230,72,"#728B94");
            c.Rect(117,98,216,54,Has("valve")?"#315360":"#3AABB8");
            c.Line(225,162,225,210,9,Gold);
            c.Ring(225,205,19,1,Gold,4);
            c.Text(Has("valve")?"급수 차단":"급수관",272,185,165,34,18,White);
            c.Rect(804,110,300,122,"#573E32");
            c.Rect(831,86,246,98,"#F3E4BF");
            c.Text(Has("wireDone")?"해솔 당직    __________":"첫 물결이 닿기 전에",843,110,226,42,17,Ink,1,true);
            for(int i=0;i<10;i++)c.Rect(836+i*24,197,15,14,Gold);
            string link=Has("powerOff")?"전원 차단":Has("wireDone")?"회선 끊김":scene=="wireConfess"?"송화구  →  건우":
                scene=="wireRub"||scene=="wirePrivate"?"송화구 가림":
                scene=="wireSoup"||scene=="wireAnswer"?"송화구  →  해주":"동벽 기록실";
            c.Text(link,418,130,340,52,22,Mint,1,true);
            return;
        }
        c.Rect(0,64,405,197,"#102332");
        for(int i=0;i<5;i++)c.Line(20+i*82,69,20+i*82,246,9,"#213B49");
        c.Rect(22,80,188,12,"#986445");
        c.Ring(115,107,13,1,Gold,4);
        c.Rect(69,117,92,68,"#9D793F");
        c.Rect(60,166,110,28,"#B88944");
        c.Rect(51,188,128,10,Gold);
        c.Line(115,198,115,244,4,"#D1B988");
        if(!Has("vest"))return;
        // The large search nail stays empty. The voyage log never leaves Haeju.
        c.Rect(690,88,480,112,Ink);
        c.Diamond(930,117,10,Gold);
        for(int i=0;i<8;i++)c.Diamond(755+i*50,167,5,Mist);
        c.Rect(220,123,113,110,"#563630");
        c.Rect(229,116,39,95,"#E18737");c.Rect(285,116,39,95,"#E18737");
        c.Rect(226,150,101,8,White);c.Rect(226,184,101,8,White);
    }
    string ArchiveGoal(){
        if(Has("railEnd"))return PlanGoal();
        if(Has("gunwoo"))return "건우가 다섯 번째로 서명했다. 운반 계단을 올라 동벽으로.";
        if(Has("wireDone"))return "소을이 사람들을 부르러 갔다. ‘해솔 당직’ 옆 이름은 아직 비어 있다.";
        if(Has("compared"))return "소을에게 보낼 말이 생겼다. 전신기로.";
        if(Has("valve"))return "연기가 걷혔다. 서류함에서 경보 원본을 찾자.";
        if(Has("handFree"))return "건우가 손을 빼냈다. 전신기가 있는 쪽으로 가자.";
        if(Has("archive"))return "빠진 문서 하나 찾으러 왔다. 지금은 문에 낀 손부터.";
        return "밥그릇에 물결이 번졌다. 종줄을 따라 계단을 찾자.";
    }
    void DrawArchivePins(){
        if(Has("railEnd")){PlanPins(false);return;}
        if(Has("gunwoo")){DrawPin(530,400,"첫 줄");DrawPin(1080,400,"동벽");return;}
        if(Has("valve")&&!Has("compared"))DrawPin(745,302,Has("lunch")?"도시락 자리":"반납구");
        if(!Has("archive")){
            DrawPin(435,400,"교환대");DrawPin(1000,400,"종줄");return;
        }
        if(!Has("handFree")){DrawPin(530,400,"황동판");return;}
        if(Has("valve"))DrawPin(530,400,Has("compared")?"빈 서류함":"서류함");
        DrawPin(965,400,"전신기");
    }
    void InspectArchive(){
        if(Has("railEnd")){PlanPins(true);return;}
        if(Has("gunwoo")){
            if(Near(530,400)){
                if(!Has("handGap"))Enter("halfHand");
                else fieldMessage="첫 줄 옆, 손 하나만큼 희다.";
            }
            if(Near(1080,400)){Mark("railEnd");Enter("pilot");}
            return;
        }
        if(Has("valve")&&!Has("compared")&&Near(745,302)){
            if(Has("lunch"))fieldMessage="도시락 자리. 연필 한 자루가 종이를 누르고 있다.";
            else Enter("lunchBox");
            return;
        }
        if(!Has("archive")){
            if(Near(435,400))fieldMessage="교환원이 조끼 깃을 반듯이 편다. 수화기는 받침 위에 있다.";
            if(Near(1000,400))Enter("stairLatch");
        }else if(Near(530,400)){
            if(!Has("handFree"))Enter("trapped");
            else if(Has("valve")&&!Has("compared"))Enter("original");
        }else if(Near(965,400)&&Has("handFree")){
            if(Has("wireDone"))Enter("archiveLimit");
            else if(Has("compared"))Enter("wireSoup");
            else if(Has("valve"))fieldMessage="활자에 첫 줄만 남았다. 해주가 키에 감은 수신문을 짚는다.";
            else Enter("smoke");
        }
    }
    bool ExchangeScene(){
        const string desk="서기 1000년  /  동벽 교환대";
        const string room="서기 1000년  /  산성 기록실";
        const string wire="현재 1000년 기록실  /  전신 · 500년 해솔항";
        switch(scene){
        case "vest":
            VoyagePanel(desk,"해주   그거, 교대 끝나고 입어요. 밑에 열여섯 벌 따로 있어요.\n교환원   어떻게 아셨어요? 저도 방금 셌는데.","해주가 열일곱 번째 조끼의 어깨끈을 교환원의 키에 맞춘다.","Highlands");
            To("빈 못을 올려다본다","nails");break;
        case "nails":
            VoyagePanel(desk,"도윤   제일 위엔 뭘 걸어요?\n교환원   수색이 다 끝나면 한 마리 깎아요. 온 대륙에서 마지막까지 대답한 사람 수만큼\n　　　   금을 그어서. 저건 수색대장이 직접 걸어요.","구역 못 여덟 개. 그 위의 큰 못 하나. 해주는 일지를 풀지 않는다.","Highlands");
            To("창가로","soup");break;
        case "soup":
            VoyagePanel(desk,"지한   데워 줄까?\n아이   아뇨. 유리에 김 서리면 배 이름을 못 읽어요.\n지한이 창을 손바닥 너비만큼 열고 그 틈으로 그릇을 내민다.","아이   제비 그려진 배 오면 깨워 줘요. 그분은 사람부터 세느라 밥 먹는 거 잊어버려요.","Highlands");
            To("창밖을 본다","outgoing");break;
        case "outgoing":
            VoyagePanel("발신 · 1000년 동벽  /  수신 · 2000년 산호 낀 부스","교환원이 해솔 번호를 누른다. 도윤은 받침에서 손을 뗀다.\n교환원   해솔항, 들리세요? 여긴 산성입니다. 배 한 척 댈 수 있어요!\n수화기 · 해주   응. 밧줄은 위에서 내려올 거야. 아래층에 열일곱 명 있지?","수화기 안쪽은 교환원만 듣는다. 창가의 해주는 입을 다문 채 조끼 끈을 펴고 있다.","Highlands");
            To("교환원의 손을 본다","outReply");break;
        case "outReply":
            VoyagePanel("발신 · 1000년 동벽  /  교환원의 수화기","교환원   열여섯인데요?\n수화기 · 해주   거기 전화 받는 사람. 너도 세야지.\n교환원이 웃다가 숨을 삼킨다. 승선 명단의 빈칸에 자기 이름을 적는다.","선체가 성벽에 닿는다. 지한의 그릇에 동그란 물결이 번진다.","Highlands");
            To("종줄을 따라 시선을 내린다","underBell","dialled");break;
        case "underBell":
            VoyagePanel(desk,"아이 손끝에서 종줄이 팽팽해진다. 바닥 아래 문짝이 덜컹한다.\n도윤   잠깐. 저 아래도 방이 있어요?\n교환원   기록실이요. 대장님이 아까 내려가셨는데…….","교환원이 수화기를 내려놓는다.","Highlands");
            To("종 아래로","walk");break;
        case "stairLatch":
            VoyagePanel("대피종 아래","벽 안에서 종이 한 번 더 울린다. 계단 아래 문틈에 장갑 한 짝이 끼었다.","","Highlands");
            To("걸쇠를 당겨 내려간다","walk","archive");break;
        case "trapped":
            VoyagePanel(room,"늙은 군인   장화 신은 사람. 내 손 옆을 밟게.\n지한   어느 정도 옆으로요?\n늙은 군인   내가 비명 지르면 좀 더 옆으로.","문 아래 황동판이 보인다.","Highlands");
            To("황동판을 밟는다","glove","handFree");break;
        case "glove":
            VoyagePanel(room,"건우   산성 수비대장 건우네. 방금 자네가 살린 건 손가락 두 개하고, 안에 있는 명령서 팔백 장이야.\n문틈에 장갑 검지 끝이 남았다.","도윤은 발판을 누르고 있다. 나래가 전신기 쪽을 돌아본다.","Highlands");
            To("나래와 함께 급수관을 살핀다","smoke");break;
        case "smoke":
            VoyagePanel(room,"천장 물탱크에서 급수관이 내려온다. 연기 사이로 활자가 움직인다.\n방화문이 닫히면 물탱크가 비워진다.",Has("vent")?"지한이 손수건으로 배기창 손잡이를 감싸고 기다린다.":"도윤의 발은 아직 황동판 위다.","Highlands");
            To("급수 밸브를 잠근다","valve","valve");
            if(!Has("vent"))To("배기창을 짚는다","smoke","vent");
            To("출입문을 짚는다",Has("spill")?"smoke":"spill","spill");break;
        case "spill":
            VoyagePanel(room,"건우   나갈 때 쓰는 발판이야. 물부터 잠그고.\n배수 홈을 따라 전신지의 잉크가 번진다. 원본은 마른 채다.","","Highlands");
            To("물받이에서 관을 따라간다","smoke");break;
        case "valve":
            VoyagePanel(room,"나래가 초침을 늦추고 지한이 배기창을 연다. 물소리가 잦아든다.\n전신기   첫 물결이 닿기 전에 수문을 닫을 것.\n같은 첫 줄이 계속 찍힌다.","","Highlands");
            To("황동판에서 발을 뗀다","walk");break;
        case "lunchBox":
            VoyagePanel(room,"위에서 두 번째 칸에 손톱자국이 깊다. 반대편에는 아이 글씨.\n‘아버지, 밥은 맨 아래.’\n빈 도시락에 짧은 연필이 가득하다.","건우   밤번이 자꾸 연필을 귀에 꽂고 집에 가서.","Highlands");
            To("종이 뒤집기","pencil","turnedNote");To("그대로 두기","pencil");break;
        case "pencil":
            VoyagePanel(room,Has("turnedNote")?"건우   우리 쪽도 맨 아래였네. 뜨거운 걸 높은 데 두면 꺼내다 엎어.":"지한이 맨 아래 칸을 조금 열어 둔다.","건우가 연필 한 자루로 새 종이를 눌러 놓는다.","Highlands");
            To("반납구에서 물러난다","walk","lunch");break;
        case "original":
            VoyagePanel(room,"건우가 남은 장갑을 벗고 경보 원본을 꺼낸다. 여덟 수문 지도는 방패 끈에 끼운다.\n해주가 키에 감은 500년 수신문을 푼다.\n건우   어제 계단에서 굴렀네. 이놈도, 나도. 매의 왼쪽 눈이 빠졌지.","같은 도장을 찍어도 흠까지 같을까?","Highlands");
            To("두 장을 불빛에 포갠다","compare");break;
        case "compare":
            VoyagePanel(room,"건우   밀물이 빠지면 즉시 돌려보낼 것.\n해솔 수신문에는 마지막 줄이 없다. 두 매의 빈 눈이 겹친다.\n나래   수신처는 ‘해솔 제500호’. 지금 해솔항엔 전신기가 몇 대죠?","건우   한 대.","Highlands");
            To("두 장을 들고 전신기로","walk","compared");break;
        case "wireSoup":
            VoyagePanel(wire,"나래가 수신 번호를 500에 맞춘다. 솥전을 긁는 숟가락 소리가 난다.\n전신 · 소을   거기 누구요? 외상 갚으러 왔어요?\n해주   소을아. 어제 국 끓인 솥, 바닥에 뭐라고 써 있었어?","해주가 전신기의 송화구를 든다.","Highlands");
            To("숟가락 소리를 듣는다","wireAnswer");break;
        case "wireAnswer":
            VoyagePanel(wire,"전신 · 소을   ‘해주야, 가져갔으면 씻어서 돌려놔라.’ 너희 어머니 글씨 좀 어떻게 해 봐.\n해주가 송화구를 손으로 덮는다.",Has("closed")?"해주는 동판에서 읽은 이름 대신 지금 들리는 목소리에 귀를 기울인다.":"해주는 언덕에서 아이들을 세던 목소리를 알아듣는다.","Highlands");
            To("원본을 뒤집는다","wireRub");break;
        case "wireRub":
            VoyagePanel(room,"원본 뒷면에 비스듬히 빛이 닿는다. 윗장에 썼던 글씨가 눌려 있다.","송화구를 가린 동안은 기록실 안에서만 듣는다.","Highlands");
            To("숯을 눕혀 문지른다","wirePrivate");break;
        case "wirePrivate":
            VoyagePanel(room,"눌린 글씨   수신 연도 오백. 마지막 행은 송신하지 말 것. 시계국장 재하.\n건우   내가 허락했네. 내가 전신실에 내려가서 기다리면 됐는데.\n해주   그 얘기, 이쪽에도 해 줘요.","소을에게는 아직 닿지 않았다.","Highlands");
            To("손을 떼고 송화구를 건우에게 돌린다","wireConfess");break;
        case "wireConfess":
            VoyagePanel(wire,"건우   내가 글도 없는 종이에 도장을 찍어 줬네. 그 인장이 찍힌 명령이 거기까지 갔어.\n전신 · 소을   잠깐만요. 밑에 사는 사람들도 좀 부를게요.","소을이 숟가락을 솥전에 걸친다. 다른 주민은 아직 오지 않았다.","Highlands");
            To("수문 당직자의 이름을 묻는다","wireCut","wireDone");break;
        case "wireCut":
            VoyagePanel(room,"대답이 오기 전에 연락이 끊긴다. 건우가 원본 모서리에 ‘해솔 당직’이라 적고 한 칸을 남긴다.\n해주가 수신문을 건넨다. 건우가 두 귀를 어긋나게 접어 방패 끈 안쪽 지도에 넣는다.","해주는 키와 일지를 챙긴다.","Highlands");
            To("기록실로 돌아선다","walk");break;
        case "archiveLimit":
            VoyagePanel(room,"도윤   지금 정정 명령을 보내면요?","건우가 송신 손잡이에 손을 얹는다.","Highlands");
            To("송신지를 본다","jammed");break;
        case "jammed":
            VoyagePanel(room,"첫 물결이 닿기 전에……\n첫 물결이 닿기 전에……\n활자에서 다시 연기가 난다. 건우가 전원을 끊는다.","정정문은 건너가지 못했다.","Highlands");
            To("문틈 아래를 본다","lining","powerOff");break;
        case "lining":
            VoyagePanel(room,"건우   저쪽 병사들이 내 말을 듣겠나? 집을 잃게 한 것도 내 도장이 찍힌 종이였는데.\n검지 끝이 잘린 장갑을 주워 뒤집는다. 안감에 삐뚤빼뚤한 두 글자.\n건우.","건우의 엄지가 실밥에 걸린다.","Highlands");
            To("기다린다","stitch");break;
        case "stitch":
            VoyagePanel(room,"건우   첫 근무 날 누나가 꿰매 줬네. 잃어버리면 돌려받으라고.\n　　　 난 도장 찍고 나면 내 손 떠난 줄 알았어. 저 종이도 내 이름으로 찾아왔는데.\n도윤   직접 가서 얘기해 주세요. 누굴 믿을지는 저쪽이 정하게.","건우가 정정할 한 줄을 손으로 마저 적고 인장을 내려놓는다.","Highlands");
            To("방패 위에 승선부를 편다","fifth","draft");break;
        case "fifth":
            VoyagePanel(room,"건우   자네들 건너온 그 문, 방패도 들어가나?\n해주   사람만 먼저 세요. 짐은 나중에.","나래가 다섯 번째 줄을 짚는다. 건우가 펜을 든다.","Highlands");
            To("서명을 기다린다","signedShield","gunwoo");break;
        case "signedShield":
            VoyagePanel("서류 운반 계단","건우가 마지막 획을 긋는다. 승선부의 다섯 번째 선이 방패 밑까지 뻗는다.\n그제야 인장과 잘린 장갑을 챙긴다.","건우 합류  ·  출전 도윤 / 나래 / 지한 / 해주","Highlands");
            To("계단을 오른다","marks");break;
        case "marks":
            VoyagePanel("서류 운반 계단","열두 줄의 키 표시. 첫 줄의 아이가 허공을 쥐었다. 손을 잡아 줬을 자리만 희다.\n나래   이거 누가 지웠어요?\n건우   해마다 키를 재 달라는데, 첫해에 누가 데려왔는지는 아무도 기억을 못 해.","승선부 첫 줄에도 같은 길이만큼 빛이 끊긴다.","Highlands");
            To("계단으로","walk");break;
        case "halfHand":
            VoyagePanel("첫 줄 옆","나래가 오른손을 댄다. 도윤이 옆에 손을 대려다 반 뼘 띄운다.\n도윤   얼마나 컸나 보게?\n나래   아니. 키 잴 때 손을 어디다 뒀더라.","","Highlands");
            To("함께 오른다","walk","handGap");break;
        case "pilot":
            VoyagePanel("백야 산성 동벽  /  수송 레일","거꾸로 매달린 조종사가 밧줄을 손본다.\n다혜   하나, 연료 잠그고. 둘, 고정핀 뽑고. 셋…… 저기요! 혹시 시계탑에서 오셨어요?\n나래   네. 어디 고장 났어요?","다혜   아뇨. 그 탑 승강기, 무게가 얼마나 나가요?","Highlands");
            To("비행선 배 밑을 올려다본다","pattern");break;
        case "pattern":
            VoyagePanel("5장  /  접힌 승강기","승강기와 꼭 맞는 사각형. 네 귀퉁이에 제비가 한 마리씩 새겨져 있다.\n나래   ……저걸 누가 재 갔지?\n다혜   제가 쟀어요. 세 번이나. 근데 계속 손바닥 하나만큼 남아요.","다혜가 밧줄을 타고 내려온다.","Highlands");
            To("동벽에 남는다","walk");To("다혜에게 탑을 묻는다","paper");break;
        default:return PlanScene();
        }
        return true;
    }
}
