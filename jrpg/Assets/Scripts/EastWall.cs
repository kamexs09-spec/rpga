using System;

public sealed partial class Chronicle
{
    bool EastFuture { get { return Has("eastSwap") && !Has("eastBack"); } }

    string EastTitle(){
        if(Has("portBack"))return PortTitle();
        if(Has("gunwoo"))return Has("railEnd")?"서기 1000년  /  동벽 수송 레일":"서기 1000년  /  서류 운반 계단";
        if(Has("archive"))return "서기 1000년  /  백야 산성 기록실";
        if(Has("dialled"))return "서기 1000년  /  동벽 교환대  ·  통화 종료";
        if(Has("eastBack"))return "서기 1000년  /  동벽 교환대  ·  전화 걸기 전";
        return EastFuture?"서기 2000년  /  백야 산성 동벽":"서기 1000년  /  백야 산성 동벽";
    }
    string EastMemory(){
        return (Has("closed")?"해주   동판에서 소을이 이름을 봤을 땐, 다시 못 부를 줄 알았어.":"해주   소을이가 언덕에서 사람을 세던 목소리가 아직도 들려.")+
            "\n"+(Has("hold")?"지한   내 수제비는 왜 하나만 길었을까?":"지한   그 선원, 빈 자루로 뜨거운 국솥부터 받치더라.");
    }
    string EastProps(){
        return (Has("eastSwap")?"시침 제비는 도윤의 품에. 조수표 제비는 나래 손목에.":"시침 제비는 나래의 품에. 조수표 제비는 도윤의 손목에.")+
            (Has("eastLog")?" 해주는 키와 일지에 감싼 열일곱 금 제비를 맡았다.":" 해주는 키를 멨다.");
    }
    void DrawEastBackdrop(){
        if(Has("planSeen")||scene=="holes"){DrawPlan();return;}
        if(Has("eastBack"))DrawExchange();
        if(Has("archive"))return;
        bool field=scene=="walk";
        bool tape=scene=="eastRecord"||scene=="eastCaptain"||scene=="eastReplay";
        bool call=scene=="eastRing"||scene=="eastCall"||scene=="eastSixteen";
        if(!field&&!tape&&!call&&scene!="eastSalt"&&scene!="eastReturn"&&scene!="eastPhone"&&!Has("eastBack"))return;
        // The broken roof tile and the handset stay in the same place across both eras.
        float x=field&&!EastFuture&&!Has("eastBack")?570:435;
        if(EastFuture){
            c.Rect(0,160,1280,100,"#092F4DD9");
            for(int n=0;n<40;n++)c.Rect(n*33,166+n*17%72,22,2,"#8EBBB8");
            c.Line(x+45,152,900,68,6,"#44332B");
        }
        for(int row=0;row<2;row++)
            for(int col=0;col<18;col++)c.Rect(col*79-40*row,211+row*25,77,23,row==0?"#58677A":"#38485B");
        c.Rect(x-54,108,108,138,"#392932");
        c.Rect(x-45,116,90,120,"#163249");
        for(int i=-8;i<=8;i++)c.Rect(x+8*i-4,92+Math.Abs(i)*2,8,13,i%2==0?"#485C70":"#2F4261");
        c.Rect(x-70,115,140,6,"#518480");
        c.Rect(x-50,122,100,5,"#B95137");
        if(EastFuture){
            for(int i=0;i<4;i++)c.Line(x+48,114,x+34+i*8,86+i%2*14,4,"#D7E5D9");
        }else c.Line(x+48,114,x+67,98,3,"#678F61");
        c.Rect(x-30,148,60,70,"#9F865B");
        c.Rect(x-25,157,50,54,"#283548");
        c.Ring(x,185,13,1,Gold,3);
        float y=call&&scene=="eastRing"?132:141;
        c.Rect(x-38,y,76,7,Mist);
        c.Rect(x-38,y,14,15,Mist);c.Rect(x+24,y,14,15,Mist);
        if(!tape&&!call)return;
        c.Rect(650,104,385,115,Ink);
        c.Line(692,161,718,tape?195:128,6,Gold);
        c.Diamond(718,tape?195:128,8,Gold);
        c.Text(tape?"재생쇠 내림   /   스피커":"재생쇠 올림   /   수화기",752,114,275,46,20,White);
        c.Text(tape?"남은 통화 · 네 사람":"지금 걸려 온 전화",752,162,275,42,18,Mint);
    }
    string EastGoal(){
        if(Has("dialled"))return ArchiveGoal();
        if(Has("eastBack"))return "교환대의 그릇에서 아직 김이 난다. 교대표를 보자.";
        if(Has("eastAnswered"))return "해주   열여섯에 전화 받은 사람 하나. 이번엔 저쪽에서 웃는 소리까지 들었다. 나래가 짚은 승강기로.";
        if(Has("eastHatch"))return "덧문에서 종루 밑으로 나왔다. 전화선을 따라 부스 쪽으로 돌아가자.";
        if(Has("eastLog"))return "일지에 아홉 자리. 마지막 자리가 종루에 닿는다. 방수함을 밀어 보자.";
        if(Has("eastOpen"))return "경첩이 뜯겼다. 선반을 따라 방수함까지 가 보자.";
        if(Has("eastTape"))return "키와 닻에 반달이 셋씩. 굵은 줄을 따라 선창으로.";
        if(Has("eastHull"))return "서기 2000년. 전화 덮개에 닻줄이 엉켰다.";
        if(EastFuture)return "판자 끝에 전화가 매달려 있다. 난간까지 가 보자.";
        return "제비 둘, 시계탑에 홈 둘.";
    }
    void DrawEast(){
        if(Has("dialled")){DrawArchivePins();return;}
        if(Has("eastBack")){DrawPin(435,400,"교환대");return;}
        if(!EastFuture){
            DrawPin(270,305,"성벽 아래");DrawPin(570,400,"공중전화");DrawPin(1050,400,"시계탑");return;
        }
        DrawPin(150,400,"승강기");
        DrawPin(435,400,Has("eastHull")?"산호 낀 부스":"난간");
        if(Has("eastTape"))DrawPin(785,400,Has("eastOpen")?"열린 수압문":"굵은 닻줄");
        if(Has("eastOpen"))DrawPin(1080,400,Has("eastHatch")?"종루 덧문":"방수함");
    }
    void InspectEast(){
        fieldMessage=EastGoal();
        if(Has("dialled")){InspectArchive();return;}
        if(Has("eastBack")){
            if(Near(435,400))Enter("eastEnd");
        }else if(!EastFuture){
            if(Near(270,305))fieldMessage="초지 끝에서 흰 점 하나가 무리를 벗어난다. 양 한 마리다.";
            if(Near(570,400)){
                if(Has("eastWait"))fieldMessage="처마 끝 수막새의 빗살 한 귀가 깨졌다.";
                else Enter("eastPhone");
            }
            if(Near(1050,400))Enter("eastSlots");
        }else if(Near(435,400)){
            if(!Has("eastHull"))Enter("eastSalt");
            else if(!Has("eastTape"))Enter("eastLever");
            else fieldMessage="가는 줄에서 소금 덩어리만 떨어진다. 수화기는 고요하다.";
        }else if(Near(785,400)&&Has("eastTape")&&!Has("eastOpen"))Enter("eastNest");
        else if(Near(1080,400)&&Has("eastOpen")&&!Has("eastHatch"))Enter(Has("eastLog")?"eastRamp":"eastShelf");
        else if(Near(150,400)&&Has("eastAnswered"))Enter("eastRide");
    }
    bool EastScene(){
        switch(scene){
        case "eastArrival":
            VoyagePanel("3장  /  산 위의 닻","화강암 성돌 위로 소나무가 굽었다. 부스 너머로 시계탑의 빈 홈 두 개가 보인다.",EastProps(),"Highlands");
            To("동벽을 걷는다","walk");break;
        case "eastPhone":
            VoyagePanel("서기 1000년  /  공중전화","수화기 · 교환대   잠시만 기다려 주세요.\n그릇 부딪히는 소리. 도윤은 수막새의 깨진 빗살을 올려다본다.","","Highlands");
            To("수화기를 건다","walk","eastWait");break;
        case "eastSlots":
            VoyagePanel("시계탑  /  두 홈","나래가 품에서 시침 자국이 난 제비를 꺼낸다.\n도윤이 손목의 끈을 푼다. 두 마리의 부리가 맞닿는다.","","Highlands");
            To("제비 두 마리를 나란히 끼운다","eastTide");To("다시 손에 든다","walk");break;
        case "eastTide":
            VoyagePanel("조수표  /  서기 2000년 · 백야 산성 동벽 · 만조 17:12","나래   내일 날씨도 모른다면서 천 년 뒤 물때는 아셨네.\n눈금이 멎는다. 나래가 시침 제비를 빼 도윤에게 건넨다.\n도윤은 조수표 제비를 뽑아 나래 손목에 걸어 준다.","빈 홈 둘. 해주가 키를 비스듬히 세워 문을 통과한다.","Highlands");
            To("승강기에 오른다","eastLift","eastSwap");break;
        case "eastLift":
            VoyagePanel(EastTitle(),"초지가 작아지고 숲이 한꺼번에 눕는다. 물고기 떼가 눈높이를 지난다.\n문이 열린다. 발밑의 검은 판자에서 작은 조개가 부서진다.",EastProps(),"Midnight");
            To("판자에 발을 딛는다","walk");break;
        case "eastSalt":
            VoyagePanel(EastTitle(),"깨진 빗살 사이를 흰 산호가 메웠다.\n수화기 · 무응답"+(Has("eastWait")?"\n도윤이 기다려 달라는 말을 들었던 만큼 한 박자 더 듣는다.":""),"","Midnight");
            To("수화기를 건다","eastShadow");break;
        case "eastShadow":
            VoyagePanel(EastTitle(),"소금 가루가 떨어진다. 산꼭대기 부스보다 높은 곳에 배의 용골이 걸려 있다.\n긴 그늘이 지난다. 해주가 한 걸음 옆으로 비켜선다.","","Midnight");
            To("해주 곁에 선다","eastHull");break;
        case "eastHull":
            VoyagePanel(EastTitle(),"해주   내가 저 나무 알아. 물 먹으면 저렇게 시커매져. 배 밑에다 써.\n도윤   어느 쪽이 밑인데?\n해주가 두 사람이 선 판자를 가리킨다. 뒤집힌 선체다.","","Midnight");
            To("부스 앞으로","walk","eastHull");break;
        case "eastLever":
            VoyagePanel("현재 2000년  /  녹음 · 서기 1000년 동벽","덮개 안에 수정 재생쇠가 있다. 해주가 수화기를 든다. 나래가 손을 뻗는다.","","Midnight");
            To("남은 통화를 듣는다","eastRecord");break;
        case "eastRecord":
            VoyagePanel("현재 2000년  /  녹음 · 1000년  /  재생쇠 내림 · 넷이 듣는다","기록 · 동벽 교환원   해솔항, 들리세요? 여긴 산성입니다. 배 한 척 댈 수 있어요!\n기록 · 동벽 선장   우리 배 갑판이 성벽보다 높아요. 밧줄을 아래로 던질게요.\n기록 · 동벽 교환원   배 이름 다시 한번만요. 여보세요?","수화기 밖 스피커로도 잡음이 샌다.","Midnight");
            To("닻을 올려다본다","eastCaptain");break;
        case "eastCaptain":
            VoyagePanel("현재 2000년  /  녹음 · 1000년","기록 · 동벽 선장   해주호! 해, 주! 우리 집에서 처음 물속에 들어간 여자 이름이오!\n해주   엄마가 그랬어. 작살 들고 나가면 나중엔 집안에서 내 이름 아는 사람도 없을 거라고.\n기록 · 동벽 선장   아래쪽부터 태워! 저 위엔 아직 물 안 닿아!","녹음이 끝난다. 해주   한 번만 더 듣자. 목소리 기억하게.","Midnight");
            To("이름을 부르기 직전으로 되감는다","eastReplay");break;
        case "eastReplay":
            VoyagePanel("현재 2000년  /  녹음 · 1000년","도윤   이름 물어볼 걸 그랬네. 저 선장.\n해주   그러게. 내 이름은 두 번이나 들었는데.\n기록 · 동벽 선장   해주호!","이번엔 해주가 먼저 웃는다.","Midnight");
            To("수화기를 내려놓는다","walk","eastTape");break;
        case "eastNest":
            VoyagePanel("선창  /  닻 아래",Has("eastMiss")?"선창 문의 두 고리 위로 당겨질 줄의 그림자가 진다.":"해주가 키의 반달 세 개를 짚는다. 닻에 새긴 마지막 자국까지 똑같이 삐뚤다.\n갑각수가 닻을 안는다. 빈 쪽으로 작은 집게가 나왔다가 숨는다.","해주   저쪽만 비워 둬. 나온다.","Midnight");
            To("빈틈을 가로질러 건다",Has("eastMiss")?"eastNest":"eastBounce","eastMiss");
            To("껍데기 쪽으로 돌린다","eastLoose");To("닻 밑을 본다","eastShell");break;
        case "eastShell":case "eastBounce":
            VoyagePanel("닻 아래",scene=="eastShell"?"껍데기가 한쪽에만 쌓여 있다.":"집게가 줄을 튕긴다.\n도윤   얘가 내 손은 피해!","","Midnight");
            To("고리로 돌아간다","eastNest");break;
        case "eastLoose":
            VoyagePanel("수압문","빈틈에 새끼 발이 보인다. 해주가 닻과 문 사이에 줄을 고정한다.","","Midnight");
            To("남은 줄에서 손을 뗀다","eastYoung");break;
        case "eastYoung":
            VoyagePanel("수압문","어미가 물러선다. 경첩이 뜯긴다.\n지한   잠깐. 밑에 또 있어.\n해주가 마지막 한 마리를 발끝으로 물에 밀어 넣는다.","","Midnight");
            To("선창으로","walk","eastOpen");break;
        case "eastShelf":
            VoyagePanel("빈자리 아홉 개","칼질이 서툰 나무토막의 끝에서만 칼날이 한 번에 돌아갔다. 위쪽에 방수함이 있다.","","Midnight");
            To("방수함을 연다","eastBook");To("깎인 면을 포갠다","eastReef");break;
        case "eastReef":
            VoyagePanel("부표 단면","휘어진 암초와 곧은 암초 사이에 작은 배가 그려져 있다.","","Midnight");
            To("방수함을 연다","eastBook");break;
        case "eastBook":
            VoyagePanel("항해 일지  /  서기 1000년 마지막 날","동벽 대피종에 닻을 걸었다. 아래층 열일곱 명 전원 승선.\n아홉 번째 부표를 지나자 배 밑을 긁는 소리가 났다. 뒤에 오는 배에 알려 줄 것.\n도윤   열일곱. 여기 새긴 자국도 열일곱.","여백에 암초 두 개와 작은 배가 있다.","Midnight");
            To("날개를 나란히 댄다","eastWrap");break;
        case "eastWrap":
            VoyagePanel("방수함","나래   그럼 우리 제비에 있는 하나는…….\n도윤이 한 금 제비를 도로 품에 넣는다. 해주가 열일곱 금 제비를 일지로 감싼다.\n해주   얘는 이 배 거야. 이쪽이랑 같이 둬.","","Midnight");
            To("부표 아홉 곳을 잇는다","eastRamp","eastLog");break;
        case "eastRamp":
            VoyagePanel("선창 안쪽","마지막 자리가 종루에 닿는다. 방수함을 밀자 뒤편 덧문이 열린다.","","Midnight");
            To("경사판을 거슬러 오른다","walk","eastHatch");break;
        case "eastRing":
            VoyagePanel("현재 2000년  /  수신 · 서기 1000년 동벽","벨 한 번. 받침 위에서 수화기가 들썩인다.\n재생쇠는 올라와 있다. 스피커는 잠잠하다.","지금 누가 걸고 있다.","Midnight");
            To("전화를 받는다","eastCall");break;
        case "eastCall":
            VoyagePanel("현재 2000년  /  수신 · 1000년  /  해주의 수화기","도윤이 해주에게 수화기를 넘긴다.\n수화기 · 동벽 교환원   해솔항, 들리세요? 여긴 산성입니다. 배 한 척 댈 수 있어요!\n해주   응. 밧줄은 위에서 내려올 거야. 아래층에 열일곱 명 있지?","세 사람이 해주의 말에 고개를 든다.","Midnight");
            To("대답을 기다린다","eastSixteen");break;
        case "eastSixteen":
            VoyagePanel("현재 2000년  /  수신 · 1000년  /  해주의 수화기","수화기 · 동벽 교환원   열여섯인데요?\n해주   거기 전화 받는 사람. 너도 세야지.","수화기 · 웃다가 숨을 삼킨다. 배가 성벽에 닿으며 전화가 끊긴다.","Midnight");
            To("해주가 수화기를 건다","walk","eastAnswered");break;
        case "eastRide":
            VoyagePanel(EastTitle(),"나래가 승강기의 눈금을 짚는다. 해주가 마지막으로 오른다. 문틈으로 산호 낀 전화기가 사라진다.","","Midnight");
            To("서기 1000년 동벽으로","eastReturn","eastBack");break;
        case "eastReturn":
            VoyagePanel("서기 1000년  /  배가 오기 전 · 교환원이 번호를 누르기 전","같은 높이의 수화기. 산호 대신 솔잎 하나. 그릇에서 김이 오른다.\n닻이 있던 자리에 대피종이 있다.","","Highlands");
            To("교환대로 걷는다","walk");break;
        case "eastEnd":
            VoyagePanel(EastTitle(),"교환원   동벽 열여섯. 아니, 열일곱. 나는 교대 끝나면 나갈 거니까 일단 열여섯으로 적자.\n교환원의 손이 해솔 번호 위에서 멈춘다.\n다음 근무자 이름 옆에는 ‘남문 파견’ 도장이 찍혀 있다.","해주가 교환원의 얼굴을 본다.","Highlands");
            To("등받이에 구명조끼를 건다","vest","vest");To("동벽에 남는다","walk");break;
        default:return ExchangeScene();
        }
        return true;
    }
}
