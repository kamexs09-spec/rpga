public sealed partial class Chronicle
{
    const string FerryBell="땡 땡 땡　댕― 댕―　딸꾹";
    void DrawLastBoat(){
        c.Rect(0,65,1280,178,"#11213AEB");
        for(int i=0;i<8;i++)c.Diamond(145+i*42,104,9,Gold);
        c.Text("수문 응답   8 / 8",120,133,350,50,20,White,1,true);
        if(Has("pierTeam")){
            c.Text("교각   도윤 · 해주 · 건우 · 다혜",480,92,660,50,23,White,1,true);
            c.Text("관제창   나래 · 미라      문   지한",480,154,660,50,20,Mist,1,true);
        }else if(Has("rollChecked")){
            c.Text("부두   31 / 31",510,86,280,50,21,Gold,1,true);
            for(int i=0;i<31;i++)c.Ring(535+(i%16)*34,161+(i/16)*42,10,1,Mint,2);
        }else if(Has("boatSafe")){
            c.Text("선장  /  손도장 스물아홉  /  마지막 한 칸",450,122,760,50,21,White,1,true);
        }else c.Text("아라   ·   아래 부두 관제창",480,122,680,50,22,White,1,true);
    }
    bool LastBoatScene(){
        const string room="아라  /  아래 부두 관제실";
        const string span="남쪽 교각  /  마지막 배";
        const string quay="바위턱  /  부두 안쪽";
        switch(scene){
        case "eightReplies":
            VoyagePanel(room,"빈 통학선들이 서로의 그림자를 밟고 올라간다.\n창에 불이 하나씩 들어온다. 미라가 양손의 손가락을 차례로 접는다.\n미라   여덟. 자, 잠깐 귀 막아요.","[현장] 수문지기들의 마지막 응답","Arcana");
            To("창밖을 본다","fallStop");break;
        case "fallStop":
            VoyagePanel(room,"폭포가 일제히 쏟아진다. 아이들이 창가에서 무지개를 센다.\n아이   다섯, 여섯…… 어, 저쪽부터 없어져요.\n바닥이 들썩인다. 물줄기가 뚝 끊긴다.","[항만 방송] 남쪽 섬 침하. 낙수 중지. 마지막 배가 교각을 통과할 때까지 기다리십시오.","Arcana");
            To("미라의 손을 따라간다","pierSplit","pierTeam");break;
        case "pierSplit":
            VoyagePanel(room,"미라가 관제창에 손을 얹는다. 비상 수정에 배와 부두가 함께 새겨진다.\n나래   표시창은 제가 잡을게요.\n지한이 문을 젖힌다. 도윤과 해주, 건우와 다혜가 그 사이로 달려 나간다.","지한   이쪽 비워 둘게. 내려오는 대로 이리 보내!","Arcana");
            To("교각으로","liveBell");break;
        case "liveBell":
            VoyagePanel(span,"찢어진 돛이 교각을 감는다. 선수에 매달린 소미가 종줄을 당긴다.\n짧게 세 번, 길게 두 번. 소미의 어깨가 한 번 솟는다.\n"+FerryBell,"갑판이 기운다. 발밑으로 사람들이 미끄러진다.","Arcana");
            To("닻줄을 잡는다","capsize","-captainList","listAfloat","anchorFirst");To("돛을 내린다","capsize","-captainList","listAfloat","sailFirst");break;
        case "capsize":
            VoyagePanel(span,(Has("anchorFirst")?"도윤이 닻줄을 잡는 순간 계선주가 통째로 뽑힌다.":"해주가 끈을 잡아당긴다. 뒤틀린 돛대에 줄이 물렸다.")+
                "\n선장이 명부를 머리 위로 든다. 갑판이 뒤집힌다.\n물 위로 소미의 신발 한 짝과 종이 한 장이 떠오른다.","","Arcana");
            To("종이를 따라간다","wetGlass");break;
        case "wetGlass":
            VoyagePanel(room,"명부가 유리창에 한 번 붙었다 떨어진다. 소미가 쓴 첫 줄.\n미라가 비상 손잡이의 덮개를 부순다.\n나래   교각까지만 돌려요. 저 종소리까지 남으면…….","미라가 고리를 끝까지 민다. 배와 부두가 함께 움직인다. 선장의 손이 물에 잠긴다.","Arcana");
            To("열린 문 쪽으로","pierCall");break;
        case "pierCall":
            VoyagePanel(room,"미라가 송화기를 입 앞으로 당긴다. 교각의 네 사람이 고개를 든다.\n[부두 방송 · 미라] 따로 안 돼요. 돛이 걸리기 전에 잘라 줘요.\n미라   한 번이에요.","미라가 비상 운항 손잡이를 당긴다.","Arcana");
            To("교각을 본다","beforeSnag","-listAfloat","captainList","boatRestored");break;
        case "beforeSnag":
            VoyagePanel(span,"신발 한 짝이 거꾸로 날아 소미의 발에 끼워진다. 명부는 선장의 손에 있다.\n"+(Has("anchorFirst")?"계선주가 제자리에 선다. 그 위로 아직 느슨한 돛줄이 지나간다.":"돛대가 펴진다. 끈이 물렸던 자리로 아직 손 하나가 들어간다.")+"\n해주   도윤아, 내가 걸면 바로!","돛 끝이 아직 교각에 닿지 않았다.","Arcana");
            To("교각 위에서 돛줄을 건다","rockTurn","-pierTeam","boatSafe");break;
        case "rockTurn":
            VoyagePanel(quay,"해주가 작살을 걸고 도윤이 돛줄을 끊는다. 건우의 방패에 돛대가 걸린다.\n다혜   조금만 더 버텨요. 바위턱까지…… 됐다!\n배가 옆으로 돈다. 선장이 명부를 품고 제 발로 내려온다.","지한이 사람들을 안으로 이끈다. 나래는 관제창에 남는다.","Arcana");
            To("빈 갑판을 살핀다","lastThumb");break;
        case "lastThumb":
            VoyagePanel(quay,"미라가 교각을 건너 의자 밑까지 살피고 맨 마지막에 내린다.\n선장이 종이를 편다. 삐뚤어진 첫 줄 아래 스물아홉 사람의 젖은 손도장.","소미   선장님 이름, 오늘은 있죠?","Arcana");
            To("선장 이름을 짚는다","allAshore","rollChecked");break;
        case "allAshore":
            VoyagePanel(quay,"선장   넌 남 얘기 할 때가 아니구나.\n소미가 신발을 벗어 물을 쏟고 엄지를 내민다. 미라가 마지막 동그라미를 친다.\n미라   서른하나. 다 왔어. 이제 물 내려요.","선장이 명부를 접는다.","Arcana");
            To("줄 끝을 본다","slackBell");break;
        case "slackBell":
            VoyagePanel(quay,FerryBell+"\n줄 끝이 늘어진 채다.\n소미   어? 저거 난데.","","Arcana");
            To("미라와 다섯이 돌아간다","emptySpan");break;
        case "emptySpan":
            VoyagePanel(room,"나래가 창을 닦아 텅 빈 교각을 가리킨다. 부두에서 소미가 입을 꼭 다문다.\n"+FerryBell+"\n천장에 맺힌 물이 바닥으로 떨어진다.","나래   아까 여기선 물이 위로 갔죠?","Arcana");
            To("창 아래를 본다","wheelStill");break;
        case "wheelStill":
            VoyagePanel(room,"창 아래 있던 산꼭대기가 눈높이를 지나 올라간다.\n미라   수차가 멎었어.\n도윤   종을 끄면 돼요?       미라   벌써 껐어요.","미라가 주먹을 편다.","Arcana");
            To("손바닥을 본다","bellWeight");break;
        case "bellWeight":
            VoyagePanel(room,"미라의 손바닥에 뽑아 둔 종추가 놓여 있다.\n[미라의 손 안 · 딸꾹]\n유리 너머 소미의 어깨는 가만있다.","본편 10 기록   ·   낙수를 재개한다. 나래가 빈 녹음통을 꺼낸다.","Arcana");
            Choice("제목으로",()=>Switch(View.Title));break;
        default:return false;
        }
        return true;
    }
}
