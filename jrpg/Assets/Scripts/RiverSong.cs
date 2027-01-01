public sealed partial class Chronicle
{
    bool MetBoth {get{return Has("whiteHome")&&Has("reedHome");}}
    bool ReadBanks {get{return Has("blackBank")&&Has("whiteBank")&&Has("seaBank");}}
    bool BothJobs {get{return Has("cutSill")&&Has("hungGate");}}
    bool SourceBank {get{return !Has("portAra")&&!Has("port500")&&!Has("port1000")&&!Has("port2000");}}
    string RiverPort {get{return Has("portAra")?"기원전 5000년 · 아라":Has("port500")?"서기 500년 · 해솔항":Has("port1000")?"서기 1000년 · 동벽":Has("port2000")?"서기 2000년 · 동벽":"기원전 2000년 · 시원지";}}
    bool FreeSail {get{return Has("wedgePrint")&&Has("chartOpen")&&Has("pilotCone")&&!Has("lessonLocked");}}
    string RiverGoal(){
        if(Has("metMira"))return "귀가표는 가지고 있다. 오로라호로 아라 아래 부두에 돌아가자.";
        if(FreeSail)return "다음 항로는 오로라호에서. 관을 끊은 까닭을 물으러 아라 아래 부두로.";
        if(Has("wedgePrint"))return "여덟 줄 중에 비스듬한 자국까지 떴다. 승선부를 아래에 받쳐 보자.";
        if(Has("tideDone"))return "두 집이 약속을 새긴다. 물 빠진 갯바위로 가자.";
        if(BothJobs)return "양쪽에서 손이 올라왔다. 문 앞에서 첫 밀물을 기다리자.";
        if(Has("cutSill"))return "첫 동이가 찼다. 문 쪽 사람들과 합류하자.";
        if(Has("hungGate"))return "문이 움직인다. 이제 지류를 파는 쪽으로.";
        if(Has("herdGone"))return "어느 일손부터 보탤까? 둑 가운데서 둘의 말을 듣자.";
        if(ReadBanks)return "관 그늘에서 여울 쪽으로 큰 발자국이 난다.";
        if(MetBoth)return Has("blackBank")||Has("whiteBank")||Has("seaBank")?
            "젖은 높이를 손으로 쟀다. 아직 손자국 안 남긴 바위가 있다.":"잠자리부터 옮길지 물부터 돌릴지 두 집 말이 다르다. 물이 어디까지 왔는지 같이 걷자.";
        if(Has("whiteHome"))return "돌자귀는 빌렸다. 아래 갈대집에서 오늘 밤 잘 자리를 묻자.";
        if(Has("reedHome"))return "갈대 끈은 빌렸다. 흰돌 쪽의 빈 동이를 보러 가자.";
        return "강 굽이에서 길이 갈린다. 두 집 말을 다 듣고 삽을 들자.";
    }
    void RiverSite(bool inspect,int x,int y,string label,string next,string seen=null){
        if(!inspect){DrawPin(x,y,label);return;}
        if(!Near(x,y))return;
        if(seen!=null)fieldMessage=seen;
        else Enter(next);
    }
    void RiverPins(bool inspect){
        if(Has("wedgePrint")&&!FreeSail){
            RiverSite(inspect,970,400,"승선부","skyPoint");return;
        }
        if(Has("tideDone")){
            RiverSite(inspect,210,400,"갈대 자리","cooked",Has("matBack")?"빈 껍질 아래 물소리가 난다.":null);
            RiverSite(inspect,465,400,"흰 돌","herdBack",Has("herdSeen")?"물동이 끈이 높은 가지에 걸려 있다.":null);
            if(FreeSail){
                RiverSite(inspect,735,400,"막내","seedBank");
                RiverSite(inspect,1010,400,"오로라호","wayChart");
            }else RiverSite(inspect,920,400,"갯바위","pact");
            return;
        }
        if(Has("herdGone")){
            if(!Has("cutSill")&&!Has("hungGate"))RiverSite(inspect,640,400,"일손","jobs");
            else{
                RiverSite(inspect,240,400,"왼쪽 턱","joinLeft",Has("cutSill")?"물이 턱을 넘는다. 돌자귀는 하늬 손에 있다.":null);
                RiverSite(inspect,1040,400,"오른쪽 문","joinRight",Has("hungGate")?"마루가 매듭을 다듬는다. 문 아래는 움직인다.":null);
                if(BothJobs)RiverSite(inspect,640,400,"첫 밀물","tideHands");
            }
            return;
        }
        if(!MetBoth){
            RiverSite(inspect,235,400,"흰돌","whiteJar",Has("whiteHome")?"막내가 끈을 반 바퀴 비튼다.":null);
            RiverSite(inspect,625,330,"갈대 자리","acorn",Has("matSeen")?"망 위에 자갈 하나가 더 놓였다.":null);
            RiverSite(inspect,1030,400,"갈대집","reedBeds",Has("reedHome")?"작은 배 한 척만큼 자리가 길어졌다.":null);
            return;
        }
        const string done="다혜가 살핀 쪽을 접어 젖힌다. 남은 자국만 바위 쪽으로 향한다.";
        RiverSite(inspect,225,400,"검은 바위","blackLevel",Has("blackBank")?done:null);
        RiverSite(inspect,640,320,"흰 바위","whiteSand",Has("whiteBank")?done:null);
        RiverSite(inspect,1055,400,"돌무더기","ebbRocks",Has("seaBank")?done:null);
        if(ReadBanks)RiverSite(inspect,640,475,"관 그늘","hoof");
    }
    void DrawRiver(){
        if(Has("inAra")){DrawAra();return;}
        c.Rect(0,66,1280,178,"#123843EE");
        if(scene=="araPier"||scene=="beforeAra"){
            DrawAirship(595,152,3);
            c.Diamond(842,162,17,"#BA7544");
            return;
        }
        if(Has("wedgePrint")){
            c.Rect(230,80,820,147,"#ECD8AF");
            for(int i=0;i<8;i++){
                int x=290+100*i;
                c.Line(x,205,640,98,3,"#39777D");
                c.Line(x-9,193,x+9,177,6,Ink);
            }
            if(Has("chartOpen")){
                c.Rect(500,82,280,40,"#ECD8AF");
                c.Text("아라  ·  아래 부두",500,82,280,40,20,Ink,1,true);
            }
            return;
        }
        if(Has("atFord")&&!Has("herdGone")){
            for(int i=0;i<4;i++){
                int x=185+i*153;
                Actors.Draw(c,survivors[i].Id,x,192,2,"idle",0,true);
                c.Text(survivors[i].Name,x-65,194,130,38,18,White,1,true);
            }
            int y=scene=="lowHorn"?190:145;
            c.Diamond(984,y,40,"#9C6743");
            for(int d=-1;d<=1;d+=2){
                c.Line(984+20*d,y-10,984+80*d,y-26,14,Gold);
                c.Line(984+80*d,y-26,984+90*d,y-58,10,White);
                c.Diamond(984+d*12,y,4,Ink);
            }
            if(!Has("ropeOff"))c.Line(1060,y-41,1160,216,4,Mint);
            if(Has("jarBroken"))c.Ring(1140,203,12,1,Gold,4);
            return;
        }
        c.Line(0,214,605,119,37,"#64B3B4");c.Line(605,119,1280,201,37,"#64B3B4");
        for(int x=180;x<=1040;x+=860){
            c.Rect(x-64,139,128,69,"#A87548");
            for(int i=0;i<14;i++)c.Rect(x-12-i*6,88+i*4,24+i*12,5,i%2==0?"#D4B26A":"#B58F52");
            c.Rect(x-15,161,30,47,Ink);
        }
        if(Has("hungGate"))c.Line(843,116,Has("tideDone")?898:843,185,17,Gold);
        if(Has("cutSill"))c.Line(436,142,260,94,17,Mint);
    }
    string FordInfo(){return "여울   "+ActiveCrew+"     /     아이들과 둑 위   "+WaitingCrew;}
    void FordStart(){
        Mark("atFord","-tiredHorn");
        Enter(Has("adze")?"rush":"lowHorn");
    }
    void HornResult(){
        if(Has("tiredHorn")){
            Mark("exhausted","ropeOff");
            Enter("loosenAfter");
        }else{
            Mark("tiredHorn");
            MissCord();
        }
    }
    void MissCord(){
        if(Has("jarBroken")){Enter("rush");return;}
        Mark("jarBroken");Enter("shards");
    }
    bool RiverScene(){
        const string song="기원전 2000년  /  시원지";
        const string high="흰돌 마을  /  마른 샛강";
        const string low="갈대 마을  /  움집";
        const string bank="시원지  /  물이 올라온 쪽";
        const string ford="소금 여울  /  큰뿔짐승";
        const string job="첫 밀물 전  /  두 작업조";
        const string stone="물 빠진 갯바위  /  여덟 갈래";
        const string chart="오로라호  /  자유 항해";
        switch(scene){
        case "threeCones":
            VoyagePanel(song,"아이가 뺨을 부풀린다. 관에 솔방울이 셋이나 쌓였다.\n아이들   셋을 다 먹으면…….     손이 떨어진다. 타닥, 탁!\n지한   아야!     아이들   산이 떨어진다!","솔방울 세 알이 정강이를 맞히고 튄다.","Origins");
            To("유리관 단면을 닦는다","glassCut");To("아이들을 한 번 더 본다","tallTree");break;
        case "tallTree":
            VoyagePanel(song,"다혜가 굵은 나무줄기를 따라 위를 올려다본다.\n다혜   우리 배 밑으로 저런 게 지나갔어요?\n지한이 정강이를 문지르며 솔방울을 가리킨다.     지한   이만했을 때 봤으면 좋았겠네요.","","Origins");
            To("단면을 닦는다","glassCut");break;
        case "glassCut":
            VoyagePanel(song,"나래   금실보다 가는 글씨가 몇천 줄이나…… 끝에 쐐기 자국도 있어요. 뭘로 깨셨어요?\n노인   우리 할머니의 할머니도 깨진 채로 봤다더라. 너희도 저걸 맞춰 놓으러 왔니?\n빈 동이 셋이 굴러온다. 뒤따라온 여자가 둑을 막으라고 손짓한다.","도윤   좀 거들까 하는데.     노인   그럼 아래에 먼저 물어. 오늘 밤 어디서 잘 거냐고.","Origins");
            To("강을 따라 걷는다","cloudPin");break;
        case "cloudPin":
            VoyagePanel(song,"움집 너머로 배 그림자가 지난다. 아이들이 양팔을 벌리고 따라 뛴다. 구름 한 조각이다.\n해주   네 배인 줄 알았지?     다혜   아뇨. 고정핀 몇 개 꽂았나 세어 봤어요.\n모래에 뾰족밑 토기가 서 있다. 갈대 자리 위로 도토리가 널렸다.","도윤   한 집 얘기만 듣고 삽 들었다간 또 혼나겠는데.","Origins");
            To("강 굽이로","walk");break;
        case "acorn":
            VoyagePanel(song,"갈대 자리 밑 물살에 도토리 망이 눌렸다. 아이가 두 뺨을 오므린다.\n해주   떫어?     아이   어제 먹어 본 어른도 그렇게 물어봤어.","","Origins");
            To("도로 담근다","sinkNut","matSeen");To("하나만 깨문다","biteNut","matSeen");break;
        case "sinkNut":
            VoyagePanel(song,"아이가 망 위에 자갈을 하나 더 얹는다.","","Origins");
            To("굽이로","walk");break;
        case "biteNut":
            VoyagePanel(song,"해주의 뺨도 쏙 들어간다. 지한이 말없이 물동이를 기울여 준다.","","Origins");
            To("굽이로","walk");break;
        case "whiteJar":
            VoyagePanel(high,"하늬가 마른 진흙에서 물고기 뼈를 꺼낸다. 홍수에 강바닥이 패여 샛강 입구만 물 위로 솟았다.\n하늬   둑을 막아야 저 턱까지 차. 한 동이 뜨러 내려갔다 오면 한나절이야.\n　　　 오늘 막내는 오는 길에 다 엎었어.","","Origins");
            To("예비 물동이를 든다","jarShoulder");break;
        case "jarShoulder":
            VoyagePanel(high,"하늬가 동이 바닥의 구멍을 막는다.     하늬   이러면 왼손 하나로 바위를 타야 해.\n하늬   내가 애한테 그걸 시켰더라.\n막내가 동이 목에서 한쪽만 움푹 팬 돌을 빼 보인다.","","Origins");
            To("어깨에 메 본다","jarCord");break;
        case "jarCord":
            VoyagePanel(high,"막내가 도윤의 어깨에서 끈을 반 바퀴 비튼다.\n막내   이렇게. 그냥 메면 집에 갈 때쯤 귀가 두 개 더 나.\n하늬가 아이 어깨의 굳은살 두 개를 본다.",Has("reedHome")?"도윤이 빌려 온 갈대 끈을 마른 턱까지 늘인다.":"하늬가 검은 돌자귀를 자루 쪽부터 내민다.","Origins");
            if(Has("reedHome"))To("바위로","walk","whiteHome");else To("돌자귀를 빌린다","walk","whiteHome","adze");break;
        case "reedBeds":
            VoyagePanel(low,"움집에 잠자리 여섯 개가 말려 있다. 아이 하나가 장난감 배로 발등을 긁는다.\n마루   둑이 한 단 높아질 때마다 바닥에서 물이 솟아. 강 밑에도 길이 있는 건 처음 알았어.","","Origins");
            To("잠자리를 밖으로 옮긴다","reedMeasure");break;
        case "reedMeasure":
            VoyagePanel(low,"해주가 깔개에 붙은 은빛 모래를 맛보고 뱉는다.     해주   짜. 산에서 내려온 물 아니야.\n배 한 척 길이마다 갈대를 맺어 잠자리를 짠다. 마루가 끝 한 칸을 늘인다.\n마루   저번에 잴 때는 발가락을 오므렸더라고.","다혜가 줄자를 펴다 말고 아이에게 배를 돌려준다.","Origins");
            if(Has("whiteHome"))To("돌자귀를 들고 바위로","walk","reedHome");else To("마루의 갈대 끈을 빌린다","walk","reedHome","reedLine");break;
        case "blackLevel":
            VoyagePanel(bank,"검은 바위에 지금 수면을 긋는다. 마른 이끼 밑에 옛 물금이 있다.\n도윤   샛강 턱보다 손가락 두 마디나 높아.","","Origins");
            To("물금을 그린다","walk","blackBank");break;
        case "whiteSand":
            VoyagePanel(bank,"은빛 모래를 털자 깨진 관이 나온다. 마루가 끈 한쪽을 잡는다.\n해주   갈대 끝 좀 봐. 밀물이 들면 움집으로 누워.","","Origins");
            To("방향을 그린다","walk","whiteBank");break;
        case "ebbRocks":
            VoyagePanel(bank,"파도가 빠질 때만 돌 틈으로 강물이 샌다. 맞은편 관과 같은 쐐기 자국이다.\n나래   오른쪽 출구가 낙석에 막혔어요.","","Origins");
            To("출구를 그린다","walk","seaBank");break;
        case "hoof":
            VoyagePanel(bank,"관 그늘에 등 높이가 다른 진흙 두 줄. 갈대 끈이 팽팽해졌다 풀린다.\n소금 밴 여울에서 둑 바깥까지 발굽이 이어진다. 하늬가 돌 하나를 뺀다.\n마루가 물줄기를 몸으로 막는다.     마루   그 돌 내가 쌓았어! 파도가 저기로 들어와서!","","Origins");
            To("건우가 방패를 세운다","shieldWater");break;
        case "shieldWater":
            VoyagePanel(bank,"하늬   왜 여태 말 안 했어?     마루   네가 오자마자 우리 둑부터 찍었잖아!\n썰물에 방패가 뒤집힌다. 둘이 손잡이를 붙든다. 마루 다리에 깔개 갈대가 잔뜩 붙었다.\n하늬   저걸 밤마다 다 걷어 냈어?     마루   아침마다 도로 폈지. 너흰 하루 몇 번 가?","하늬   세 번. 애들까지 치면…….     건우   마저 셀 동안 내 쪽도 좀 잡아 주겠나?","Origins");
            To("하늬가 팔을 넣고 마루가 당긴다","leafTest");break;
        case "leafTest":
            VoyagePanel(bank,"다혜   ……저거, 매달면 안 돼요?\n나뭇잎을 띄워 위쪽 잎자루만 잡는다. 바닷물이 들면 돌에 붙고 강물이 빠지면 들린다.\n하늬   오른쪽에 이렇게 문을 달면?     마루   왼쪽 턱도 깎자. 둑을 안 높여도 물이 들게.","","Origins");
            To("첫 통나무를 베러 간다","herdRush");break;
        case "herdRush":
            VoyagePanel(ford,"나무가 쓰러진다. 여울에서 길을 잃은 큰뿔 무리가 아이들 쪽으로 내달린다.\n하늬   뿔에 저거, 막내가 아침에 들고 나간 물동이 끈인데…… 엎었다더니?\n지한   애한테 물어봐요. 물을 엎고 온 건지, 저걸 따돌리고 온 건지.","새끼가 어미 그늘을 따라 달린다. 발굽 아래 마른 소금이 부서진다.","Origins");
            To("아이들을 둑 위로","fordTeam");break;
        case "fordTeam":
            VoyagePanel(ford,Has("adze")?"하늬가 검은 돌자귀를 받아 쓰러진 통나무 옆에 선다.":"마루가 갈대 끈으로 물속 돌기둥을 표시한다. 처음부터 뿔의 끈이 보인다.",FordInfo(),"Origins");
            Choice("네 명이 여울로",FordStart);To("둑 위 두 사람을 다시 고른다","pickFirst");break;
        case "rush":
            VoyagePanel(ford,(Has("adze")&&!Has("jarBroken")?"하늬가 통나무를 쳐서 첫 돌진을 옆으로 흘린다.\n":"")+"앞발 구르기 · 뿔이 "+survivors[0].Name+" 쪽으로 향한다. 흰 돌까지 한 발.\n막내   옆으로 와. 거긴 네 엄마도 못 돌아!",FordInfo(),"Origins");
            To("방어해 둑으로 유도한다","lowHorn");To("정면에서 길을 막는다","fordLost");break;
        case "fordLost":
            VoyagePanel(ford,"네 사람이 자갈 위로 밀려난다. 둑 위에서 아이들이 길을 가리킨다.\n막내   흰 돌 옆에 서면 고개를 못 돌려!","아이들과 두 사람은 둑 위에 남는다.","Origins");
            To("같은 자리에서 다시 선다","fordTeam");break;
        case "lowHorn":
            VoyagePanel(ford,(Has("jarBroken")?"깨진 손잡이가 끈 끝에서 흔들린다.":"뿔이 낮아진다. 물동이 끈에 풀이 딸려 올라온다.")+"\n뿔 털기 · 지금 한 번, 누구든 끈에 손이 닿는다.",FordInfo(),"Origins");
            To("뿔에 감긴 끈 · 풀기","freeCord","ropeOff");Choice("우두머리",HornResult);Choice(Has("jarBroken")?"손잡이만 붙든다":"물동이만 붙든다",MissCord);break;
        case "shards":
            VoyagePanel(ford,"물동이가 깨진다. 손잡이가 끈을 타고 뿔까지 튀어 오른다.","막내   손잡이 말고 그 위에!","Origins");
            To("다음 돌진을 본다","rush");break;
        case "freeCord":
            VoyagePanel(ford,"끈이 빠지자 어미가 고개를 돌린다. 새끼와 나란히 빈 여울로 달려간다.\n막내가 물동이 끈을 받아 쥔다.","","Origins");
            To("하늬가 아이 앞에 앉는다","mother","herdGone");break;
        case "loosenAfter":
            VoyagePanel(ford, "기력이 다한 어미가 무릎을 꿇는다.\n"+(ByCrewId()[2].Hp>0?"일행과 합류한 지한이 뿔에서 끈을 벗겨 막내에게 건넨다.":"막내가 하늬와 함께 뿔에서 끈을 벗겨 직접 쥔다.")+"\n무리가 빈 여울로 빠져나간다.","","Origins");
            To("하늬가 아이 앞에 앉는다","mother","herdGone");break;
        case "mother":
            VoyagePanel(ford,"하늬   아까 소리 질러서 미안해. 네가 안 잡혀서 다행이다.\n막내   근데 어제 엎은 건 진짜 내 잘못이야.\n하늬   어젠 엄마도 쏟았어. 자, 여기 잡아. 우리 이제 저 바위 안 올라가도 돼.","","Origins");
            To("둑 가운데로","walk");break;
        case "jobs":
            VoyagePanel(job,"막내가 하늬의 손바닥을 편다. 마루가 끈이 쓸린 자리에 갈대를 둘러 준다.\n마루   하늬! 너희 쪽 끝나면 이 끈 좀 잡아 줘!\n하늬   네가 먼저 끝나면 이 돌 좀 들어 주고!","해가 바위 끝에 닿기 전 한쪽부터 돕는다. 건너편도 일하는 중이다.","Origins");
            To("하늬와 왼쪽 턱부터 깎는다","firstLeft","leftFirst");To("마루와 오른쪽 문부터 단다","firstRight","rightFirst");break;
        case "firstLeft":
            VoyagePanel(job,"돌자귀가 박힐 때마다 하얀 가루 밑으로 검게 그을린 층이 나온다.\n하늬가 첫 동이를 들고 간다. 마루가 그 물로 진흙에 빠진 하늬의 발을 씻긴다.","마루가 건너편에서 끈 끝을 던진다. “받아! 아까 말한 거!”","Origins");
            To("오른쪽으로","walk","cutSill");break;
        case "firstRight":
            VoyagePanel(job,"위쪽만 묶고 아래는 풀어 둔다. 강물 한 바가지를 붓자 문이 들리며 물을 뱉는다.\n마루가 마른 첫 잠자리를 막내에게 깔아 준다. 어른들이 다투던 자리에 아이가 잠들었다.","하늬가 바위 밑에 손을 넣고 턱짓한다. “하나, 둘에 들어.”","Origins");
            To("왼쪽으로","walk","hungGate");break;
        case "joinLeft":
            VoyagePanel(job,"마루와 함께 돌을 든다. 하늬가 그을린 층을 깎자 샛강을 따라 물이 들어온다.","하늬   조용히. 이제 막 잠들었잖아.","Origins");
            To("턱을 다듬는다","walk","cutSill");break;
        case "joinRight":
            VoyagePanel(job,"하늬가 줄을 잡는다. 마루가 위쪽 매듭을 감는다. 물 한 바가지를 부으면 아래만 열린다.","","Origins");
            To("마지막 매듭을 조인다","walk","hungGate");break;
        case "tideHands":
            VoyagePanel(job,"첫 밀물이 온다. 마루가 움집 문턱에 앉아 두 손을 등 뒤에 감춘다.\n하늬도 따라 한다. 문에 얹은 도윤의 손만 남았다.","","Origins");
            To("손을 뗀다","dryBed");break;
        case "dryBed":
            VoyagePanel(bank,"바닷물이 문을 닫는다. 마른 바닥에 은빛 모래 한 알이 굴러간다. 아무도 먼저 발을 떼지 않는다.\n마루   오늘은…… 여기 자고 가도 돼.\n하늬   그럼 너희 내일 아침에 우리 집에 와. 물 뜨러.","썰물이 들자 문이 열린다.","Origins");
            To("선실 벽의 도면을 펼친다","oneCircle");break;
        case "oneCircle":
            VoyagePanel(bank,"다혜가 조선소 옆문 밖에 여닫이판을 그리고 바다까지 선을 긋는다.\n다혜   줄자 아저씨가 이걸 봐야 하는데. 물에 뜨는 문 만든댔더니 문짝이 어디 놀러 가냐고…….\n시원지의 원만 문질러 지운다. 조선소 원은 남는다.","도면을 벽에 돌려놓는다.","Origins");
            To("갯바위로 돌아간다","walk","tideDone","riverCircleErased");break;
        case "cooked":
            VoyagePanel(bank,Has("matSeen")?"아이가 익힌 도토리를 해주의 손바닥에 꾹 눌러 준다.\n아이   이젠 어른도 먹어.":"갈대 자리에는 빈 도토리 껍질만 남았다.","","Origins");
            To("돌아간다","walk","matBack");break;
        case "herdBack":
            VoyagePanel(bank,(Has("exhausted")?"어미와 새끼가 건너편에 남았다. 막내가 흰 돌에서 물러난다.\n막내   기다리면 와. 나도 처음엔 그랬어.":"새끼가 어미 뒤에 딱 붙어 진흙을 핥는다.")+"\n물동이 끈은 뿔보다 높은 가지에 걸렸다. 사람들이 빈 여울로 물을 길으러 간다.","","Origins");
            To("돌아간다","walk","herdSeen");break;
        case "pact":
            VoyagePanel(stone,"하늬   위에서 물을 막을 때는 아래에서 한 사람이 올라온다.\n마루   아래에서 돌을 쌓을 때는 위에서 한 사람이 내려간다.\n건우   이건 내가 낄 자리가 아니군.     마루   거기 말고 여기. 문 잡아 줬잖아.","막내가 돌 든 바구니를 끌어당긴다.","Origins");
            To("방패를 건넨다","shieldMark");To("작은 징검돌을 들어 본다","stepStone");break;
        case "stepStone":
            VoyagePanel(stone,"막내   그렇게 들면 내 발이 안 닿잖아!\n물을 건너는 돌 가운데 마지막 두 개만 멀다.","","Origins");
            To("가운데 놓는다","shortStep","wetStep");To("위쪽 턱에 받친다","shortStep");break;
        case "shortStep":
            VoyagePanel(stone, (Has("wetStep")?"물동이가 지나가자 발등이 젖는다.":"짧은 다리가 두 번 밟고 올라간다.")+"\n막내가 제 발로 돌을 밀어 자리를 정한다.\n하늬   한 번만 더 건너 봐. 엄마도 좀 보게.","","Origins");
            To("방패를 건넨다","shieldMark");break;
        case "shieldMark":
            VoyagePanel(stone,"마루가 약속 밑에 방패 가장자리 모양을 새긴다. 건우가 장갑을 벗고 홈을 짚는다.\n새 출구 옆에 같은 관이 일곱 개 더 묻혔다. 아이들이 고랑마다 솔방울 한 알씩을 놓는다.\n마지막 한 알이 걸린 모래 밑에 제비를 새긴 납작한 돌이 있다.","","Origins");
            To("관 위의 모래에 물을 붓는다","oldGroove");break;
        case "oldGroove":
            VoyagePanel(stone,"새 문이 먼저 움직인다. 씻겨 나간 모래 아래로 유리관의 대각선 절단면이 드러난다.","","Origins");
            To("맞은편 홈을 더듬는다","twoLayers");break;
        case "twoLayers":
            VoyagePanel(stone,"흙을 판 자귀 자국은 얕고 거칠다. 그 밑의 깊은 홈 여덟은 각도가 같다.\n하늬   우린 여기서 저 바위까지만 팠어.     마루   밑엔 손도 못 댔지. 돌자귀 세 개나 버렸어.\n나래가 새 문과 샛강을 그린다. 다혜가 아래 종이만 빛에 댄다. 땅속 관 여덟이 남는다.","새 문은 조선소 도면에, 관은 건우의 지도에 맞춘다.","Origins");
            To("돌 옆 발자국을 본다","shoeTracks");break;
        case "shoeTracks":
            VoyagePanel(stone,"해주   들어온 사람은 맨발. 나갈 땐 신을 신었어.\n노인   내 신이야. 빌려 간 거야. 돌에다 새나 그려 놓고, 갚으러 온댔는데.\n나래   혹시 손가락을…….     노인   열 개 다 있더라.","다혜가 웃음을 참는다.","Origins");
            To("젖은 종이를 대고 숯으로 문지른다","eightCuts","wedgePrint");break;
        case "eightCuts":
            VoyagePanel(stone,"나래가 돌과 관 끝에서 종이를 뗀다. 끊긴 자리마다 비스듬한 쐐기 자국이 남았다.","시원지 탁본 · 쐐기 여덟","Origins");
            To("수문 지도에 여덟 홈을 맞춘다","underSky");break;
        case "underSky":
            VoyagePanel(stone,"여덟 항구에서 온 관이 여기서 하늘로 꺾였다. 고랑은 남은 관 끝을 따라 뻗었다.\n다혜   하나쯤은 부러졌다고 쳐요. 여덟 군데 다 같은 자리에 쐐기 자국이 났으면……. \n건우   누가 끊으라고 한 거지.","","Origins");
            To("승선부를 가져온 나래에게","walk");break;
        case "skyPoint":
            VoyagePanel(stone,"다혜가 탁본을 뒤집어 하늘에 비춘다. 나래가 승선부를 아래에 받친다.\n여덟 선이 산꼭대기보다 높은 한 점에서 만난다. 빈 원에 그 점을 얹자 글씨가 바로 선다.","「기원전 5000년 · 아라 학당 · 아래 부두」","Origins");
            To("막내를 돌아본다","giftCone","chartOpen");break;
        case "giftCone":
            VoyagePanel(stone,"도윤   우리한테 필요한 건 물을 빼는 법이야. 저걸 끊은 사람한테 물어보자.\n막내가 다혜 손에 솔방울 하나를 쥐여 준다.     막내   저 위에 가면 이게 어디로 가는지 봐 줘.\n배에 오른 나래가 책을 받침에 놓는다. 다혜가 탁본을 해도 밑에 편다.","","Origins");
            To("해도를 펼친다","wayChart","pilotCone");break;
        case "wayChart":
            VoyagePanel(chart, "현재   "+RiverPort+"     /     다음 항로   기원전 5000년 · 아라 아래 부두\n해도의 여덟 구멍 아래로 탁본의 여덟 쐐기 자국이 보인다.","막내가 건넨 솔방울은 다혜에게 있다.","Highlands");
            if(FreeSail){To("아라 아래 부두로","araReady");To("다른 물길을 본다","otherWaters");}break;
        case "otherWaters":
            VoyagePanel(chart, "현재   "+RiverPort+"\n선실 벽에 조선소 원이 하나 남았다. 같은 시대에서는 조타륜만 돌린다.","승선부에 열린 길만 태엽을 감을 수 있다.","Highlands");
            To("다음 항로","wayChart");
            To(SourceBank?"조타륜 · 강가로":"태엽 · 시원지 강가로","bankReturn","-portAra","-port500","-port1000","-port2000");
            To("벽의 조선소 원을 짚는다","yardCircle");
            if(!Has("port1000"))To("태엽 · 1000년 동벽 상공","wallSky","-portAra","-port500","-port2000","port1000","leftSource");
            if(!Has("port2000"))To("태엽 · 2000년 동벽 상공","reefSky","-portAra","-port500","-port1000","port2000","leftSource");
            break;
        case "wallSky":
            VoyagePanel(RiverPort,"산성에서 해솔항까지, 레일 한가운데가 끊겨 있다.\n건우   여기서 보니 우리가 붙든 게 얼마나 작은지 보이는군.\n다혜   전 저기 사람이 걸어가는 게 보여서 좋은데요.","조타륜을 돌려 동벽을 한 바퀴 돈다.","Highlands");
            To("해도로","wayChart");break;
        case "reefSky":
            VoyagePanel(RiverPort,"같은 능선. 전화 부스를 덮은 산호가 보인다.\n해주가 키를 무릎 위에 올린다. 다혜가 묻지 않고 한 바퀴 더 돈다.","수화기는 받침 위에 있다.","Midnight");
            To("해도로","wayChart");break;
        case "bankReturn":
            VoyagePanel(chart,"오로라호가 자갈톱으로 돌아온다. 아이들 발자국이 오른쪽 문까지 이어진다.","","Highlands");
            To("강가로","walk");break;
        case "seedBank":
            VoyagePanel(song,"막내가 오른쪽 문 곁에서 흙을 옮긴다.\n막내   엄마가 밤마다 문을 지키는데, 여기 그늘 한 조각도 없어.",Has("seedHeld")?"씨 한 알은 지한에게, 솔방울은 다혜 주머니에 있다.":"다혜가 주머니 속 솔방울을 만진다.","Origins");
            To("강가에 남는다","walk");if(!Has("seedHeld"))To("솔방울을 내민다","oneSeed","seedHeld");break;
        case "oneSeed":
            VoyagePanel(song,"막내가 안쪽 비늘 사이에서 씨 하나를 털어 지한의 손바닥에 올린다.\n빈 솔방울은 다혜 주머니에 도로 넣어 준다.","씨 심기는 다음 탐험에서 이어진다.","Origins");
            To("강가로","walk");break;
        case "yardCircle":
            VoyagePanel(chart,"다혜   이쪽 원은 남겨 놨죠? 문을 맨 처음 단 사람들한테 물어보려고요.\n다혜가 줄자를 챙긴다. 해도 위에 오백 년 해솔항이 보인다.","","Highlands");
            To(Has("port500")?"조타륜 · 조선소로":"태엽 · 오백 년 해솔항으로","oldYard","-portAra","port500","-port1000","-port2000","leftSource");
            To("해도로","wayChart");break;
        case "oldYard":
            VoyagePanel("서기 500년  /  해솔항","서기 500년 해솔항. 톱질 소리가 나는 쪽으로 조선소 길이 뻗어 있다.\n다혜가 옆문 자리에 줄자 끝을 얹는다.","목수와 설계를 고르는 일은 다음 탐험에서 이어진다.","Origins");
            To("해도로","wayChart");break;
        case "araReady":
            VoyagePanel(chart, "아라 학당 아래 부두까지 열린 항로다.\n"+(Has("seedHeld")?"다혜가 씨를 턴 솔방울을 쥔다.":"다혜가 막내의 솔방울을 쥔다."),"","Highlands");
            if(Has("metMira"))To("아라 아래 부두로 복귀","walk","inAra","lowerPier","portAra","-port500","-port1000","-port2000");
            else To("출항을 확정한다","beforeAra","araBound");
            To("해도로 돌아간다","wayChart");break;
        case "beforeAra":
            VoyagePanel(Has("leftSource")?"시원지에서 헤어질 때  /  회상":"시원지  /  강가","다혜   올라가는 데까지 보고 올게. 내려오면 어디서 기다릴래?\n막내   여기. 오늘은 잠자리 안 걷어도 된대.\n막내가 마루네 움집의 마른 바닥에 등을 대고 눕는다.","다혜의 손에 같은 솔방울이 있다.","Origins");
            To("조타륜을 돌리고 태엽을 감는다","araPier");break;
        case "araPier":
            VoyagePanel("기원전 5000년  /  아라 아래 부두","창밖의 강이 구름 속으로 솟는다. 다혜가 솔방울을 쥔 손을 아직 펴지 않았다.","오로라호는 부두 옆 높은 바위턱에 묶었다.","Arcana");
            To("물 위에서 손을 편다","upstream","inAra","portAra","-port500","-port1000","-port2000","coneAfloat","-pilotCone");break;
        default:return AraScene();
        }
        return true;
    }
}
