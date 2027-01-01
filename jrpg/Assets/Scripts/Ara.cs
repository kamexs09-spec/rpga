using System.Linq;

public sealed partial class Chronicle
{
    int Prints {get{return (Has("classPrint")?1:0)+(Has("clinicPrint")?1:0)+(Has("pierPrint")?1:0);}}
    string AraGoal(){
        if(Prints==3)return Has("lowerPier")?"손도장 셋. 순환 통학선으로 학당에 돌아가자.":"손도장 셋. 학당 수조에서 미라가 기다린다.";
        return "귀가표  "+Prints+"/3    "+(Has("classPrint")?"":"분필 묻은 문   ")+(Has("clinicPrint")?"":"약 냄새 나는 문   ")+(Has("pierPrint")?"":"배표 받는 곳");
    }
    void AraPins(bool inspect){
        if(Has("lessonLocked"))return;
        if(Has("lowerPier")){
            RiverSite(inspect,175,420,"통학선","goSchool");
            RiverSite(inspect,480,330,"매표소",Has("pierPrint")?"fanTicket":"wetTicket");
            RiverSite(inspect,795,430,"식당",Has("beanEaten")?"bareFeet":Has("saltPlate")?"apprentice":"saltPlate");
            RiverSite(inspect,1080,330,"오로라호","moorAra");
        }else{
            RiverSite(inspect,190,390,"서쪽 교실",Has("classPrint")?"turnLid":"lunchMap");
            RiverSite(inspect,500,320,"동쪽 진료실",Has("clinicPrint")?"twoBacks":"needle");
            RiverSite(inspect,780,435,"순환 통학선","goPier");
            if(Prints==3)RiverSite(inspect,1070,330,"거울 수조","basinDoor");
        }
    }
    void DrawAra(){
        c.Rect(0,65,1280,178,"#11213AEB");
        if(Has("controlRoom")){DrawLastBoat();return;}
        if(Has("lessonLocked")){
            c.Ring(650,157,205,.29f,Mint,3);
            c.Ring(650,157,168,.29f,Mist,3);
            c.Ring(650,157,126,.29f,Has("ringOpen")?Gold:Mist,5);
            if(Has("inCircle")){
                for(int i=0;i<4;i++){
                    Hero hero=survivors[i];
                    int x=140+i*142;
                    Actors.Draw(c,hero.Id,x,190,1.9f,"idle",0,true);
                    c.Text(hero.Name,x-69,195,138,37,17,hero==NextMirror?Gold:White,1,true);
                }
                c.Rect(886,100,287,99,Ink);
                c.Text("따라 함",891,103,277,40,18,Mist,1,true);
                c.Text(MirrorIcon,891,145,277,42,21,Gold,1,true);
            }else c.Text(Has("drained")?"빈 수조":"거울 수조",500,130,300,50,20,White,1,true);
            return;
        }
        if(Has("metMira")){
            for(int i=0;i<3;i++){
                bool stamped=i==0?Has("classPrint"):i==1?Has("clinicPrint"):Has("pierPrint");
                int x=300+i*340;
                c.Rect(x-130,91,260,126,"#F3E4BD");
                if(stamped){
                    c.Rect(x-15,136,30,19,"#AF4D35");
                    for(int f=0;f<5;f++)c.Rect(x-17+f*7,110+(f-2)*(f-2)*3,5,29,"#AF4D35");
                }
                c.Text(i==0?"교실":i==1?"진료실":"매표소",x-120,161,240,45,18,Ink,1,true);
            }
            return;
        }
        for(int i=0;i<8;i++){
            int x=269+i*106;
            c.Line(x,146,x-36+i*10,241,18,"#54AABF");
            c.Line(x,146,x-32+i*10,241,4,"#B6F7ED");
            int h=24+(i*37)%48;
            c.Rect(x-24,149-h,48,h,"#C48B61");
            c.Diamond(x,149-h,16,Gold);
            c.Rect(x-8,146-h,16,h-6,"#39516D");
        }
        c.Line(197,151,1080,151,12,Gold);
        c.Ring(637,197,39,1,White,4);
        for(int i=0;i<4;i++)c.Line(637+(i%2)*34,163+i*16,637-(i%2)*34,231-i*16,3,White);
        if(Has("coneAfloat"))c.Diamond(Has("sawCity")?692:668,Has("sawCity")?92:209,10,"#DC7F38");
    }

    // A saved turn contains one visible command and the IDs that already moved.
    Hero NextMirror {
        get{
            return survivors.Where(h=>h.Hp>0&&!Has("did"+h.Id))
                .OrderBy(h=>Has("late"+h.Id)?1:0).FirstOrDefault();
        }
    }
    string MirrorIcon {get{return Has("copiedGuard")?"방패":Has("copiedHit")?"무기":Has("copiedHeal")?"회복":"빈 홈";}}
    void ClearMirror(){
        for(int i=0;i<6;i++){facts.Remove("did"+i);facts.Remove("late"+i);}
        Mark("-copiedHit","-copiedHeal","-copiedGuard","-ringOpen");
    }
    void BeginMirror(bool retry){
        ClearMirror();
        if(retry)Mark("mirrorRetry","-helpGuard");
        Mark("inCircle");
        Enter("mirrorTurn");
    }
    void MirrorAct(string action){
        var actor=NextMirror;
        if(actor==null)return;
        Mark("-copiedHit","-copiedHeal","-copiedGuard",action,"did"+actor.Id);
        if(NextMirror!=null){Enter("mirrorTurn");return;}
        if(Has("copiedGuard")){
            Mark("ringOpen");
            Enter("mirrorRing");
        }else if(Has("copiedHit")){
            if(!Has("miraShield")){Mark("miraShield");Enter("miraBlock");}
            else Enter("mirrorThreat");
        }else {Mark("helpGuard");Enter("mirrorHeal");}
    }
    void MirrorTurn(){
        var actor=NextMirror;
        if(actor==null){
            VoyagePanel("실습 원","움직일 수 있는 동료가 없다. 미라가 수조를 멈춘다.","편성을 확인하자.","Arcana");
            Choice("다시 편성한다",()=>Enter("pickFirst"));return;
        }
        int left=survivors.Count(h=>h.Hp>0&&!Has("did"+h.Id));
        string hint=left==1&&Has("helpGuard")?"마지막 행동을 방어로":Has("mirrorRetry")&&left==survivors.Count(h=>h.Hp>0)?"홈에 방패 모양이 비친다. 아직 아무도 움직이지 않았다.":"손은 가장 최근 동작 하나만 남긴다.";
        VoyagePanel("거울 수조  /  따라 하는 수정",actor.Name+" 차례   ·   "+(left==1?"마지막 행동":left+"명 남음")+"\n"+
            (Has("copiedHit")?"투명한 손이 같은 무기를 쥐었다.":Has("copiedHeal")?"손바닥 위에 회복의 빛이 맺혔다.":Has("copiedGuard")?"투명한 손이 방패를 들었다.":"수정 옆에 손 하나가 떠 있다."),
            hint+"    /    수조 옆   "+WaitingCrew,"Arcana");
        Choice("공격",()=>MirrorAct("copiedHit"));
        Choice("방어",()=>MirrorAct("copiedGuard"));
        Choice("회복 동작",()=>MirrorAct("copiedHeal"));
        if(left>1&&!survivors.Any(h=>Has("late"+h.Id)))
            Choice("차례를 끝으로 미룬다",()=>{Mark("late"+actor.Id);Enter("mirrorTurn");});
    }
    bool AraScene(){
        const string city="기원전 5000년  /  공중도시 아라";
        const string ferry="아라  /  통학선";
        const string hall="학당 현관  /  물받이";
        const string school="서쪽 교실";
        const string ward="동쪽 진료실";
        const string pier="아래 부두  /  매표소";
        const string food="매표소 옆 식당";
        const string tank="학당  /  거울 수조";
        switch(scene){
        case "upstream":
            VoyagePanel(city,"다혜가 손가락을 하나씩 편다. 솔방울이 물 위에 선다.\n해주   떨어뜨렸…… 어?\n거꾸로 흐르는 물기둥을 타고 솔방울이 구름 속으로 쑥 들어간다.","다혜의 빈손에서 물방울이 위로 떨어진다.","Arcana");
            To("시선을 올린다","araSky","sawCity");break;
        case "araSky":
            VoyagePanel(city,"구름 위로 여덟 폭포를 치맛자락처럼 두른 도시가 떠 있다.\n도윤   저 밑에 달린 거, 다리인가?\n한참 만에 수차가 한 바퀴 돈다.","오로라호는 아래 부두 옆 바위턱에 묶어 뒀다.","Arcana");
            To("통학선에 오른다","schoolFerry");break;
        case "schoolFerry":
            VoyagePanel(ferry,"배 밑 유리창으로 어선이 지나간다. 난간을 타고 물 한 방울이 오른다.","가만히 앉아 있어도 학당에 닿는다.","Arcana");
            To("아래를 본다","belowGlass","wheelView");To("건너편을 본다","acrossGlass","socks");To("앉아서 간다","thursday");break;
        case "belowGlass":
            VoyagePanel(ferry,"여덟 항구의 물살이 합쳐진다. 수차 날 하나가 해를 가린다.\n그림자가 발등에서 무릎까지 올라오고서야 날 끝이 보인다.","","Arcana");
            To("건너편을 본다","acrossGlass","socks");To("자리에 앉는다","thursday");break;
        case "acrossGlass":
            VoyagePanel(ferry,"여자가 물레를 돌릴 때마다 빨랫줄이 옆집을 거쳐 돌아온다.\n잘못 딸려 온 양말 한 짝을 앞집 아이가 다시 걸어 준다.","","Arcana");
            To("아래를 본다","belowGlass","wheelView");To("자리에 앉는다","thursday");break;
        case "thursday":
            VoyagePanel(ferry,"고래 한 마리가 배와 나란히 오른다. 아이는 도시락 뚜껑에 그림을 그린다.\n해주   얘, 고래.\n아이   알아요. 쟤 목요일마다 와요.","해주가 달려오자 아이가 창가 자리를 비켜 준다.","Arcana");
            To("학당에 내린다",Has("wheelView")&&Has("socks")?"beardDrop":"longPole");break;
        case "beardDrop":
            VoyagePanel(ferry,"건우의 턱 끝에 맺힌 물방울이 위로 달아난다. 해주가 손을 뻗는다.\n건우   쫓아가게. 내 수염은 놔두고.","","Arcana");
            To("현관으로","longPole");break;
        case "longPole":
            VoyagePanel(hall,"머리핀을 입에 문 수석 마법사 미라가 긴 장대로 물받이를 휘젓는다.\n미라   혹시 밑에서 솔방울 던진 분?\n다혜가 천천히 손을 든다.","미라   이게 들어가면 남쪽 섬에 오늘 저녁 내내 솔잎차가 나가요.","Arcana");
            To("장대를 잡고 거름망을 든다","pineReturn","pilotCone","-coneAfloat");break;
        case "pineReturn":
            VoyagePanel(hall,Has("seedHeld")?"다혜   여기 한 칸 비었지? 지한이 씨 챙긴 자리.\n솔방울을 건져 주머니에 넣는다.":"다혜   막내가 준 거다. 씨도 하나 안 빠졌네.\n솔방울을 건져 주머니에 넣는다.","나래가 해도 밑에서 시원지 탁본을 꺼낸다.","Arcana");
            To("천장 수로도에 댄다","ceilingCuts");break;
        case "ceilingCuts":
            VoyagePanel(hall,"미라   이 검은 선 여덟 개. 전부 손으로 찍은 자국이네요. 어디서 났어요?\n나래   여기서 삼천 년 뒤에요. 저희가 본 자리에선 이 도시가 안 보였어요.\n미라가 천장을 올려다보다 작은 종을 두 번 친다.","나래가 쐐기 자국 여덟 개를 다시 말아 넣는다.","Arcana");
            To("복도로","schoolOut");break;
        case "schoolOut":
            VoyagePanel(hall,"미라   오늘 학생 실습은 취소. 수문지기들은 관측소에 연락하세요.\n작은 발들이 달려 나간다. 미라가 발뒤꿈치로 문을 막는다.\n미라   뛰지 말랬지! ……저 애들 어디로 가는지 좀 봐 주실래요?","미라   귀가표엔 다들 집에 갔다고 돼 있는데. 다 보시면 수조에서 뵐게요.","Arcana");
            To("귀가표를 받는다","walk","metMira");break;
        case "lunchMap":
            VoyagePanel(school,"도시락 뚜껑엔 집까지 가는 길. 커다란 책 너머 섬 아이도 지도를 내민다.\n아이   얘네 섬은 걸어서 학교 간대요. 거짓말 같아서 그려 오랬어요.\n건우   난 비 오면 업혀 갔지.     아이   누구한테요?     건우   ……누나한테.","","Arcana");
            To("지도를 종이에 베껴 준다","mapPalm","paperWay");To("밖을 직접 보여 준다","mapPalm","redRoofs");break;
        case "mapPalm":
            VoyagePanel(school,Has("paperWay")?"섬 아이가 고갯길과 샘터를 그려 준다.":"두 아이가 책을 들고 걸으며 빨간 지붕 세 개를 외운다.","아이가 귀가표에 손을 꾹 찍는다.","Arcana");
            To("바람길로","walk","classPrint");break;
        case "turnLid":
            VoyagePanel(school,"건우가 거꾸로 든 뚜껑을 바로 놓아 준다. 아이가 다시 돌린다.\n아이   저쪽에서도 보여야죠.","","Arcana");
            To("바람길로","walk");break;
        case "needle":
            VoyagePanel(ward,"의사가 손을 옮기면 책 너머 바늘이 침대보 위를 달린다. 소녀는 빈손이다.\n지한   저 애한테 바늘 하나 줘 보세요.\n의사   아까 내 소맷단하고 책을 꿰매 놨어요.","","Arcana");
            To("실 끝을 잡아 보인다","knotBack");break;
        case "knotBack":
            VoyagePanel(ward,"마주 보니 매듭이 반대로 풀린다. 지한이 돌아앉는다.\n지한   지금은?    손을 떼도 매듭이 남는다. 소녀가 손바닥을 찍는다.\n의사   나도 뒤돌아서 한 번만 더 해 볼까?","","Arcana");
            To("바람길로","walk","clinicPrint");break;
        case "twoBacks":
            VoyagePanel(ward,"책장을 사이에 두고 두 등이 나란하다.","","Arcana");
            To("바람길로","walk");break;
        case "goPier":
            VoyagePanel(ferry,"학당을 떠난 배가 빨랫줄 아래를 지난다.","","Arcana");
            To("아래 부두에 내린다","walk","lowerPier");break;
        case "goSchool":
            VoyagePanel(ferry,"통학선 난간 위로 물방울이 먼저 학당에 닿는다.","","Arcana");
            To("바람길로","walk","-lowerPier");break;
        case "moorAra":
            VoyagePanel(pier,AraGoal(),"귀가표를 들고 다시 이 부두로 돌아올 수 있다.","Arcana");
            To("해도를 펼친다","wayChart","-inAra");To("부두에 남는다","walk");break;
        case "wetTicket":
            VoyagePanel(pier,"소미가 배표를 두 번 적신다. 유리 명부 숫자는 그대로다.\n소미   두 번 찍으면 간식도 두 개 나오는 줄 알았어요.\n도윤   나도 해 봤어. 우리 동네에서도 안 돼.","배표는 안창 밑에. 선장이 선미에서 빈 종이 명부를 찾는다.","Arcana");
            To("비상함을 연다","firstRow","blankTube","captainList");break;
        case "firstRow":
            VoyagePanel(pier,"도윤이 선장에게 종이 명부를 건넨다. 나래는 빈 녹음통을 챙긴다.\n소미   우리 선장님, 손님 다 쓰시고 맨날 선장님만 빼먹어요.\n해주   첫 줄에 모셔. 내가 아는 애도 그래.","남쪽 섬 끝집에 시간표를 전할 소미가 선장 이름을 쓰고 귀가표에 손을 찍는다.","Arcana");
            To("부두로","walk","pierPrint");break;
        case "fanTicket":
            VoyagePanel(pier,"소미가 맨 윗줄 젖은 글씨에 손부채질을 한다.","","Arcana");
            To("부두로","walk");break;
        case "saltPlate":
            VoyagePanel(food,"주인이 소금을 한 꼬집 남기고 국을 내준다.\n주인   싱겁게 먹죠. 선생님들이 신기하게 배를 빨리 고쳐요.\n해주   나도 배 타고 왔는데.","주인이 해주 그릇에 한 국자 더 뜬다. 떠다니는 접시가 자꾸 창에 부딪힌다.","Arcana");
            To("접시를 받는다","beanPlate","saltPlate");To("밑을 들여다본다","beanPlate","saltPlate","paddle");break;
        case "beanPlate":
            VoyagePanel(food,Has("paddle")?"해주가 작은 노를 본 순간 접시가 엎어진다. 콩 한 알.":"도윤이 두 손을 내밀자 접시가 엎어진다. 콩 한 알.","접시 옆면에 입이 그려져 있다.","Arcana");
            To("입에 콩을 올린다","apprentice");break;
        case "apprentice":
            VoyagePanel(food,"옆 창 아이가 볼을 부풀리고 받아먹는다. 견습이 빈 접시를 들어 보인다.\n주인이 얇은 콩전을 접어 한 장씩 나눠 준다.","접시 그림자가 낮은 배식문 아래로 사라진다.","Arcana");
            To("그릇이 내려오는 곳으로","practiceFeet","beanEaten");To("부두로","walk","beanEaten");break;
        case "practiceFeet":
            VoyagePanel(food,"수차 옆 연습석. 두 발판에 부두 그림이 새겨져 있다.","","Arcana");
            To("왼발부터","footResult","leftFoot");To("두 발을 뗀다","footResult");break;
        case "footResult":
            VoyagePanel(food,(Has("leftFoot")?"접시가 한 바퀴 돈다.":"접시가 창턱에 붙는다.")+"\n다혜   난 저거 배우는 데 사흘 걸렸는데.\n견습   전 사흘째 왼발이 안 떨어져요.","","Arcana");
            To("부두로","walk","pedals");break;
        case "bareFeet":
            VoyagePanel(food,Has("pedals")?"발판 아래 신발만 나란하다. 맨발로 해냈다.":"배식문 안쪽에서 발 구르는 소리가 난다.","","Arcana");
            To("부두로","walk");if(!Has("pedals"))To("연습석으로","practiceFeet");break;
        case "basinDoor":
            VoyagePanel(tank,"미라가 세 손도장을 짚는다. 책 너머엔 아직 매표소에 선 소미.\n미라   시작하면 마지막 배를 보낼 거예요. 더 들를 데 있어요?","실습부터 고지대 대피까지 자유 항해가 멈춘다. 지금의 식당도 문을 닫는다.","Arcana");
            To("저녁 실습을 시작한다","lastFerry","lessonLocked","lastBoat");To("조금 더 둘러본다","dryDoor");break;
        case "dryDoor":
            VoyagePanel(tank,"난간에 귀가표를 세운다. 손가락 사이로 교실과 진료실과 부두가 보인다.\n가장 작은 틈에 어른 허리 높이의 문.","","Arcana");
            To("바람길로","walk");if(!Has("dryPaper"))To("옆으로 들어간다","drySheet");break;
        case "drySheet":
            VoyagePanel(tank,"거꾸로 매달린 두 장의 연습지. 위층 아이의 배 밑에 아래층 아이의 다리.\n「선생님, 자르면 저 집은 못 돌아가요」","","Arcana");
            To("겹쳐서 말린다","dryView","foldRoof");To("나란히 건다","dryView");break;
        case "dryView":
            VoyagePanel(tank,(Has("foldRoof")?"구멍 난 지붕에 굴뚝이 생긴다.":"배가 다리 밑을 지난다.")+"\n다혜   저 집은 지붕에 배를 묶네요.\n해주   아침에 늦으면 이불째 실어 주나 봐.","통학선이 종이 뒤를 가로지른다.","Arcana");
            To("집게를 놓는다","basinDoor","dryPaper");break;
        case "lastFerry":
            VoyagePanel(tank,"[책 너머 · 아래 부두] 매표소 종이 울린다.\n소미가 배에 올라 주머니를 두드리다 신발을 가리킨다. 도윤이 엄지를 세운다.\n남쪽 섬으로 마지막 통학선이 떠난다.","","Arcana");
            To("수차 아래를 본다","ebb");break;
        case "ebb":
            VoyagePanel(tank,"미라가 수차 아래로 물 한 방울을 흘린다. 썰물 표시가 드러난다.","","Arcana");
            To("손잡이를 당긴다","floatHouse");break;
        case "floatHouse":
            VoyagePanel(tank,"물방울이 떨어지고 손바닥만 한 집이 뜬다.","","Arcana");
            To("손을 놓는다","wedgeTalk");To("계속 잡는다","sinkHouse");break;
        case "sinkHouse":
            VoyagePanel(tank,"집이 물속으로 다시 내려앉는다. 미라가 손잡이에 얹힌 손을 가리킨다.","","Arcana");
            To("다음 썰물에 다시","ebb");break;
        case "wedgeTalk":
            VoyagePanel(tank,"미라   끊으면 집이 먼저 떨어져요. 위에서 수문지기들이 쐐기를 들고 있어요.\n미라   그걸 쓰는 날엔 아래 사는 사람부터 살리는 거예요.\n나래   그럼 집이 내려오기 전에 모두 내리면 되잖아요.","","Arcana");
            To("빈 배를 올려 보낸다","circleTeam");break;
        case "circleTeam":
            VoyagePanel(tank,"미라   저게 아까부터 자꾸 내 손을 따라 해요.\n손바닥을 펴고 뒤집는다. 수정은 손등만 내민다.",WaitingCrew+"  ·  미라와 수조 곁에 남는다.","Arcana");
            Choice("네 명이 원에 선다",()=>BeginMirror(false));To("다시 편성한다","pickFirst");break;
        case "miraBlock":
            VoyagePanel(tank,"미라가 먼저 뛰어들어 투명한 손의 일격을 막는다.\n미라   마지막에 보여 준 걸 배워요!","","Arcana");
            Choice("다음 라운드",()=>BeginMirror(false));break;
        case "mirrorThreat":
            VoyagePanel(tank,survivors.First(h=>h.Hp>0).Name+" 쪽으로 같은 무기가 날아든다.","실습 원을 벗어나면 이 라운드부터 다시 시작한다.","Arcana");
            Choice("앞을 막는다",()=>BeginMirror(false));To("원을 벗어난다","mirrorFail","-inCircle");break;
        case "mirrorFail":
            VoyagePanel(tank,"미라가 물살을 멈춘다. 손 모양 홈에 방패가 비친다.","귀가표와 출항은 그대로다.","Arcana");
            Choice("실습 원에서 재도전",()=>BeginMirror(true));break;
        case "mirrorHeal":
            VoyagePanel(tank,"투명한 손이 제 상처를 문지른다. 세 번째 고리는 움직이지 않는다.","","Arcana");
            Choice("다음 라운드",()=>BeginMirror(false));break;
        case "mirrorRing":
            VoyagePanel(tank,"다음 물살에 손이 방패를 내려놓는다. 수정 표면에 세 번째 고리가 비었다.","","Arcana");
            To("셋째 고리를 돌린다","drain","-inCircle","drained","-ringOpen");To("기다린다","missRing");break;
        case "missRing":
            VoyagePanel(tank,"미라   방패를 보여 주고, 따라 할 때 돌려요.","","Arcana");
            Choice("다시 해 본다",()=>BeginMirror(false));break;
        case "drain":
            VoyagePanel(tank,"미라가 수조를 비운다. 빈 수조 위로 손이 물을 한 번 더 따른다.\n투명한 손이 가장자리 물때를 훑는다. 미라가 행주를 든 채 멈춘다.\n미라   저건 내가 매번 끝나고 하던 짓인데.","","Arcana");
            To("한 방울을 본다","afterDrop");break;
        case "afterDrop":
            VoyagePanel(tank,"나래   아직 남았어요.\n미라   배가 뒤집히기 직전 마지막 순간을 비상용 수정에 새겨요. 부두까지요.\n나래   거기서 걸어 나온 사람은요? 돌아왔다는 걸 저게 어떻게 알아요?","","Arcana");
            To("관측소 전표를 받는다","quakePier");break;
        case "quakePier":
            VoyagePanel(tank,"「남쪽 해저 단층 이동. 전 항구 대피 권고.」\n미라   전 항구, 대피하세요!\n귀가표를 뒤집어 세 곳의 인원을 적는다. 첫 종에 수문지기들이 답한다.","통학선들이 빈 배로 올라온다.","Arcana");
            To("아래 부두 관제실로 내려간다","eightReplies","controlRoom");break;
        case "mirrorTurn":MirrorTurn();break;
        default:return LastBoatScene();
        }
        return true;
    }
}
