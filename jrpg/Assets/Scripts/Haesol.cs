using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

// Standalone scenario stage. It never calls the demo's Save, Load or Reset.
public sealed partial class Chronicle {
    static readonly string[] CrewNames={"도윤","나래","지한","해주","건우","다혜","서우","한결"};
    readonly HashSet<string> facts=new HashSet<string>();
    string scene, caption, place, backdrop, hint, saveWarning;
    string VoyagePath {get{return String.IsNullOrEmpty(path)?null:path+(campaign?".haesol-main-10":".haesol");}}
    string ResumePath {
        get {
            var current=VoyagePath;
            if(!campaign||current==null||File.Exists(current))return current;
            var ninth=path+".haesol-main-09";
            if(File.Exists(ninth))return ninth;
            var eighth=path+".haesol-main-08";
            if(File.Exists(eighth))return eighth;
            var seventh=path+".haesol-main-07";
            if(File.Exists(seventh))return seventh;
            var sixth=path+".haesol-main-06";
            if(File.Exists(sixth))return sixth;
            var fifth=path+".haesol-main-05";
            if(File.Exists(fifth))return fifth;
            var fourth=path+".haesol-main-04";
            if(File.Exists(fourth))return fourth;
            var third=path+".haesol-main-03";
            if(File.Exists(third))return third;
            var second=path+".haesol-main-02";
            return File.Exists(second)?second:path+".haesol-main";
        }
    }
    int actionCount;
    float remaining;
    Battle duel;
    int potions;
    string missed;
    int crossing;
    bool Has(string key){return facts.Contains(key);}
    void Mark(params string[] changes){
        foreach(var key in changes) if(key.StartsWith("-"))facts.Remove(key.Substring(1));else facts.Add(key);
    }
    void OpenVoyage(){
        campaign=false;
        Switch(View.Haesol); scene="menu"; saveWarning=null; remaining=0;
    }
    void WriteVoyage(){
        if(VoyagePath==null)return;
        try {
            string file=VoyagePath;
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(file)));
            var header=campaign?CampaignHeader():new[]{"HAESOL-1",scene};
            File.WriteAllLines(file+".tmp",header.Concat(facts.OrderBy(x=>x)));
            if(!File.Exists(file))File.Move(file+".tmp",file);
            else for(int attempt=0;;attempt++){
                try{ File.Replace(file+".tmp",file,null);break; }
                catch(IOException ex) when(attempt<3 && ((ex.HResult&65535)==32 || (ex.HResult&65535)==33 ||
                    (campaign && (ex.HResult&65535)==1175 && File.Exists(file+".tmp") && File.Exists(file)))){
                    System.Threading.Thread.Sleep(10*(attempt+1));
                }
            }
            saveWarning=null;
        } catch(IOException ex){saveWarning="저장 실패 · 기록을 확인해 주세요 ("+(ex.HResult&65535)+")";}
          catch(UnauthorizedAccessException){saveWarning="저장 실패 · 권한 확인";}
    }
    void ResumeVoyage(){
        try {
            var a=File.ReadAllLines(ResumePath);
            if(campaign){LoadCampaign(a);return;}
            if(a.Length<2 || a[0]!="HAESOL-1")throw new IOException();
            facts.Clear(); Mark(a.Skip(2).ToArray()); missed=null;
            Enter(a[1],false);
        } catch(FormatException){saveWarning="본편 기록 형식을 확인해 주세요.";}
          catch(IOException){saveWarning="해솔항 기록을 읽을 수 없습니다.";}
          catch(UnauthorizedAccessException){saveWarning="해솔항 기록 접근 불가";}
    }
    void Enter(string next,bool save=true){
        if(campaign)PrepareCampaign(ref next,save);
        scene=next; focus=0; buttons.Clear(); remaining=0;
        if(next=="rail"){
            if(save)for(int i=1;i<8;i++)facts.Remove("step"+i);
            crossing=Enumerable.Range(1,7).FirstOrDefault(i=>Has("step"+i));
        }
        if(next=="stairs"||next=="tunnel")crossing=8;
        if(next=="fight" || next=="boss"){
            var party=Enumerable.Range(0,4).Select(i=>new Hero(i){Name=CrewNames[i]}).ToArray();
            if(next=="boss")foreach(var h in party){h.Train(Jobs.Threshold);h.Recover();}
            duel=new Battle(party,next=="boss"?2:0,true){Difficulty=0};
            potions=Has("used")?0:1;
            if(campaign){combatPack.Load(mainPack.Data);potions=combatPack.Count(Inventory.Health);}
        }
        if(next=="credits" || next=="kitchen" || next=="lineup") remaining=4;
        if(next=="schoolFerry")remaining=12;
        if(save && next!="menu" && next!="confirm" && next!="lost")WriteVoyage();
    }
    void VoyageTick(float dt){
        if(OnFoot){WalkCampaign(dt);return;}
        if(remaining<=0)return;
        remaining-=dt;
        if(remaining<=0)Enter(scene=="schoolFerry"?"thursday":scene=="lineup"?"bell":scene=="credits"?"kitchen":"end");
    }
    void VoyagePanel(string title,string body,string guide="",string image="Harbor"){
        place=title;caption=body;hint=guide;backdrop=image;
    }
    void Choice(string label,Action a){
        int n=actionCount++;
        Button(label,65+389*(n%3),490+61*(n/3),372,50,a,n==0,17);
    }
    void To(string label,string next,params string[] changes){
        Choice(label,()=>{Mark(changes);Enter(next);});
    }
    void VoyageDraw(){
        if(OnFoot){DrawWalk();return;}
        actionCount=0;
        c.Rect(0,0,1280,720,"#061525");
        DescribeVoyage();
        // Buttons occupy the lower strip. Art and text occupy only the upper panel.
        if(backdrop!="")c.Image(backdrop,0,0,1280,469);
        c.Rect(0,0,1280,469,backdrop==""?"#000000":"#02152568");
        if(campaign&&Has("east"))DrawEastBackdrop();
        if(scene=="fight" || scene=="boss"){
            EnemyArt.Draw(c,scene=="boss"?2:0,942,228,1,"idle",0);
            for(int i=0;i<4;i++){
                float x=175+i*118;
                var h=duel.Party[i];
                if(h.Hp<=0)continue;
                if(duel.Intent.Contains(h.Name)||duel.Intent.Contains("아군 전체")){
                    c.Line(886,155,x,227,2,Gold);
                    c.Diamond(x,230,6,Gold);
                }
                Actors.Draw(c,i,x,226,1,"idle",0,true);
            }
        }
        if(scene=="lineup" || scene=="bell"){
            for(int i=0;i<8;i++)Actors.Draw(c,i,150+i*138,221,1,"idle",0,true);
        }
        if(scene=="orders" || scene=="drum"){
            for(int r=0;r<3;r++)for(int i=0;i<14;i++)c.Diamond(320+i*48,104+44*r,10,i==0?Gold:Mint);
        }
        if(scene=="tunnel" || scene=="stairs" || scene=="rail"){
            for(int i=0;i<9;i++)c.Rect(297+i*75,206-(Has("steps")?i*12:0),73,12,Gold);
            Actors.Draw(c,0,328+crossing*75,206-(Has("steps")?crossing*12:0),1,"idle",0,true);
        }
        c.Rect(0,0,1280,64,Ink);
        c.Text(place,62,6,925,52,23,Gold,0,true);
        c.Text("Esc  제목으로",1030,9,180,45,15,Mist,2);
        Panel(54,246,1172,205);
        var lines=caption.Split('\n');
        for(int i=0;i<lines.Length;i++)c.Text(lines[i],88,264+i*42,1100,40,22,White);
        c.Text(hint,88,397,1100,37,18,Mint);
        c.Text(saveWarning??((campaign?"해솔항  /  본편":"해솔항  /  장면 리허설")+"     ·     방향키  선택     Enter  확인     M  소리"),65,676,1150,36,15,saveWarning==null?Mist:Gold);
    }
    void MoveDuel(int index){
        if(index<0&&!campaign){
            var h=duel.Party[duel.Turn];
            h.Hp=Math.Min(h.Stats.Hp,h.Hp+25);potions--;
            index=duel.Options.Count-1;
        }
        var danger=duel.Intent;
        if(index<0){
            if(duel.UseItem(combatPack,Inventory.Health,duel.Turn)==null)return;
            potions=combatPack.Count(Inventory.Health);
        }else if(duel.Act(index)==null)return;
        while(!duel.Won && !duel.Lost && duel.Turn==4)duel.Act(0);
        if(duel.Lost){
            missed=Has("retry")?null:danger.Split('→')[0].Trim();
            if(scene=="boss")Mark("bossRetry");
            Enter("lost",false);
        } else if(duel.Won){
            if(campaign){survivors=duel.Party;mainPack.Load(combatPack.Data);}
            else if(potions==0)Mark("used");
            Mark("-retry","-bossRetry");
            Enter(scene=="boss"?"drum":"victory");
        }
    }
    void FightPage(){
        var h=duel.Party[duel.Turn];
        var intent=duel.Intent;
        var pose=intent.Contains("시간 정지")?"물방울이 허공에 멎는다.":intent.Contains("주먹")?
            (duel.Party[3].Hp>0 && duel.Round==1?"해주   어깨가 돌아갔지? 저쪽으로 친다는 뜻이야!":"어깨가 돌아간 쪽으로 주먹 그림자가 뻗는다."):
            intent.Contains("강타")?"손이 물속으로 잠긴다.":"네 사람의 발밑이 들썩인다.";
        if(scene=="boss")pose="문 안 넷이 버틴다. 밖에서 건우가 종줄을 당긴다.";
        bool warn=missed!=null && intent.StartsWith(missed);
        VoyagePanel((scene=="boss"?"재하":"침수된 파수기")+"   ·   "+duel.EnemyHp+" HP     /     "+duel.Round+" 라운드",
            (warn?"!  ":"")+intent+"\n"+pose+"\n"+String.Join("      ",duel.Party.Select(x=>x.Name+" "+x.Hp+" HP")),
            h.Name+"   "+h.Mp+" MP   ·   약 "+potions+"병"+(Has("guide")?"     "+(intent.Contains(h.Name)?"방어하면 피해가 절반으로 줄어듭니다.":"공격은 MP를 쓰지 않습니다."):""),scene=="fight"?"Harbor":"Midnight");
        Action<int> move=i=>{if(warn)missed=null; MoveDuel(i);};
        Choice("공격",()=>move(0));
        Choice("방어",()=>move(duel.Options.Count-1));
        if(h.Mp>=duel.Options[1].Mp)Choice(h.Talent,()=>move(1));
        if(potions>0 && h.Hp<h.Stats.Hp)Choice(campaign?"회복약을 쓴다":"약을 쓰고 방어",()=>move(-1));

        Choice(Has("guide")?"안내 끄기":"안내 켜기",()=>{Mark(Has("guide")?"-guide":"guide");WriteVoyage();});
    }
    void DescribeVoyage(){
        if(campaign && CampaignPage())return;
        switch(scene){
        case "menu":
            VoyagePanel("잔향의 연대기   /   해솔항","두 번이면 돼\n오프닝과 선택 이야기, 마지막 밤을 잇는 축약 공연입니다.","시연판과 별도로 자동 저장합니다. 중간 장은 건너뜁니다.","Morning");
            if(File.Exists(VoyagePath))Choice("해솔항 이어하기",ResumeVoyage);
            To("첫 장면부터","confirm");break;
        case "confirm":
            VoyagePanel("새로운 항해","해솔항 리허설 기록만 새로 씁니다.\n기존 시연판 기록은 유지됩니다.");
            Choice("시작한다",()=>{facts.Clear();missed=null;Enter("dark");});To("돌아간다","menu");break;
        case "dark":
            VoyagePanel("","아이   땡, 땡, 땡. 때앵, 때앵. 이렇게요?\n여자   응. 그러면 누가 들으러 올 거야.\n아이   내가 듣는 쪽이면요?","여자   그땐 두 번이면 돼.","");To("문틈을 본다","door");break;
        case "door":
            VoyagePanel("쇠문 안쪽으로 한 번   ·   다시 한 번","문 너머 목소리   거기 셋! 문 좀 잡아!\n도윤이 어깨로 문을 떠받친다.\n해주   이 줄 놓으면 저 주먹이 바로 날아와. 솔직히 말해 봐. 싸울 줄 알아?");
            To("저 녀석 버릇부터 알려 줘.  ·  안내 켜기","rope","guide");To("내가 앞을 맡을게.  ·  안내 끄기","rope");break;
        case "rope":
            VoyagePanel("문턱", "해주   "+(Has("guide")?"좋아. 주먹 말고 어깨를 봐.":"그럼 등은 나한테 맡겨.")+"\n나래   줄 잡은 애! 이쪽으로 한 발만!\n해주   해주야! 나 지금 양손 다 쓰거든?","도윤   해주, 난 도윤이야. 내 쪽 봐. 팽팽해지면 놔.");To("줄을 당긴다","join");break;
        case "join":
            VoyagePanel("잠수부 해주가 합류했다","해주   도윤, 줄 놓는다!\n지한이 쓸린 손을 눌러 준다. 해주가 서명하자 발밑에 네 번째 선이 붙는다.");To("검을 뽑는다","fight");break;
        case "fight":case "boss":FightPage();break;
        case "lost":
            VoyagePanel("전멸","문 앞에서 다시 숨을 고른다.","전투 시작 때의 체력과 소지품으로 돌아갑니다.","Midnight");To("전투부터 다시",Has("bossRetry")?"boss":"fight","retry");break;
        case "victory":
            VoyagePanel("04:17    /    창고에서 짧게 셋, 길게 둘","붕대 한쪽 끝을 해주가 쥔다. 수문 손잡이에서 쇠손가락이 풀린다.\n해주   두 번만 치면 돼.\n도윤   알아.","국자가 허공에 멎는다. 여자   그다음엔 데리러 가야지.");To("잔향의 연대기  ·  사라진 예언자","roof");break;
        case "roof":
            VoyagePanel("서기 1000년  ·  해솔항     04:17","나래   아직. ……됐어, 잡았어.\n도윤   지한, 쇠붙이 좀. 소리 큰 걸로.","도윤  ·  나래  ·  지한");To("빈 솥을 조사한다","pot");To("마른 쪽부터 읽는다","note");break;
        case "note":
            VoyagePanel("여행 수첩","물에 빠진 사람한테 제일 먼저 물어볼 것. 이름.\n도윤   내 이름도 대 줘야지.",Has("sent")?"종이 울리면 지붕 위 쇠줄도 떤다. 시계탑까지 따라가자.":"해솔항. 난간에 빈 솥이 있다. 답을 보내자.");To("덮는다",Has("sent")?"roofline":"roof");break;
        case "pot":case "tap":
            VoyagePanel("난간 옆 빈 솥",scene=="pot"?"지한이 흠 없는 쪽으로 국자를 돌려 준다.":"한 번. 도윤이 국자를 들어 올린 채 기다린다.");
            if(scene=="pot")To("두 번 두드려 응답한다","tap");else To("두 번째로 친다","roofline","sent");break;
        case "roofline":
            VoyagePanel("솥을 두드리는 소리 두 번","손잡이가 튄다. 지한이 솥을 잡아 세 번째 소리를 막는다.","떨리는 쇠줄을 따라가자.");To("간판을 내려 시계탑으로","tower");To("수첩","note");break;
        case "tower":
            VoyagePanel("시계탑","목각 제비의 날개가 시침의 녹슬지 않은 부분과 겹친다.");To("날개를 시침에 맞춘다","sign");break;
        case "sign":
            VoyagePanel("승강기","서린, 승객 한 사람.\n나래   서명한 승객은 같은 선으로 돌아옵니다.");To("이름을 쓴다","wind");break;
        case "wind":case "pause":
            VoyagePanel("세 줄의 귀환선",scene=="pause"?"손을 떼자 숫자가 750에서 멎었다.":"지붕까지 선이 그어진다.");To("태엽을 감는다",scene=="wind"?"pause":"glass");break;
        case "glass":
            VoyagePanel("500","창밖의 굴뚝에 벽돌이 한 장씩 붙는다.");To("창에 손을 댄다","impact");break;
        case "impact":
            VoyagePanel("해솔항 첫 수문  ·  준공 당일    04:10","작살 줄이 들어온다. 쇠문이 한 번, 두 번 찌그러진다.\n문 너머 목소리   거기 셋! 문 좀 잡아!");To("다음","reply");break;
        case "reply":
            VoyagePanel("서기 500년  ·  해솔항 수문 관리소    04:17","솥을 두드리는 소리 두 번. 국자와 난간 사이로 빛이 샌다.\n야간조원   아휴, 들었구나! 여기서 기다리면 되죠?","도윤  ·  나래  ·  지한  ·  해주     /     덧창으로 가 보자.");To("덧창으로 걷는다","window");break;
        case "window":
            VoyagePanel("첫 매듭","도윤   거기 창고지기 윤 씨는요?\n야간조원   여긴 제가 처음 맡았는데요. 어제 지붕 올렸어요!\n도윤   그럼, 지금부터 한 분씩 이름 불러 주세요!","첫 물결이 닿기 전에 수문을 닫을 것.");To("2장  ·  수문으로","gate");break;
        case "gate":
            VoyagePanel("수문 앞",Has("closed")?"동판 아래 잠긴 집을 보고 돌아왔다.":"대피종 밧줄이 흔들린다.");
            To("대피종을 울리고 연다","boat");if(!Has("closed"))To("닫고 동판을 읽고 돌아온다","gate","closed");break;
        case "boat":
            VoyagePanel("구조선","돛줄이 당겨지고 갑판이 기운다.","다음 리허설 장면은 9장 왕도입니다.");
            To("돛줄을 끊는다","city");To("수송선을 붙든다","city","hold");break;
        default:TravelPage();break;
        }
    }
    void TravelPage(){
        switch(scene){
        case "city":
            VoyagePanel("9장  /  왕도 702회   ·   세 행동 뒤","서우가 탁본과 수첩, 사본을 배달함에 넣는다.");To("성 밖에 남긴다","box","rubbingBox","bookBox","copyBox");break;
        case "box":
            VoyagePanel("703회  /  배달함","서우   필체는 내 건데, 종이가 어제보다 한 장 두꺼워요.");To("탁본과 수첩을 꺼낸다","stop","-rubbingBox","-bookBox","rubbing","book");break;
        case "stop":
            VoyagePanel("17:56  /  성 안 정지","배달함에는 사본 한 장만 남았다.\n소라가 ‘일’ 활자를 건넨다.");To("사본 회수  ·  10장 종 반환 뒤로","sea","proof","-copyBox","type");break;
        case "sea":
            VoyagePanel("오로라호   /   자유 항해","도윤   닻을 내리기 전에, 들를 데 있어?\n"+(Has("proof")&&Has("book")&&Has("rubbing")&&Has("type")?"탁본 · 수첩 · 사본 각 하나   /   소라의 ‘일’":""),
                Has("away")?"동원 쪽지는 도윤의 손에 있다.":"여덟 종은 제자리로 돌아갔다.","Atlas");
            To("미래 선창","wall");To("세공과 제작","work");To("석공 조합","stone");To("조타실과 당직","cabin");
            To("강 어귀의 자매","shell");To("지도공과 남매","map");To("해솔의 가족들","home");
            if(Has("wall"))To(Has("away")?"남문 계류 기록으로 복귀":"11장  ·  남문에 닻을 건다","dock","-away");
            break;
        case "wall":
            VoyagePanel("2000년  /  미래 선창","해주   지난번엔 저 문 여느라 벽을 못 봤네.\n종루 덧문이 열려 있다. 경첩이 뜯겼다.","수압문 안쪽으로.","Midnight");To("수압문을 지난다","hatch");break;
        case "hatch":
            VoyagePanel("벽 안쪽 점검구","물은 빠졌다. 도시에는 아무도 없다.","","Midnight");To("점검구를 열고 돌아간다","sea","wall");To("수압문으로 되짚는다","wall");break;
        case "home":
            VoyagePanel("해솔항   /   밤 식당","밧줄 다리 너머로 자매의 등불이 움직인다.",Has("diary")?"구조일지   세 번 가리면 잘 돌아왔다는 뜻.":"");
            if(!Has("diary"))To("어머니의 구조일지를 읽는다","home","diary");
            if(!Has("sword"))To("일곱 집 확인 후 조수검을 만든다","home","sword");
            if(!Has("cloth")&&!Has("label")){To("담에게 포대기를 돌려준다","home","cloth");To("새 표지를 남긴다","home","label");}
            if(!Has("family"))To("작업동에서 줄자를 내민다","home","family");
            To("남은 마을로","villages");To("출항","sea");break;
        case "villages":
            VoyagePanel("오로라호  /  마을에 남긴 것들",
                (Has("keys")?"연이 제빵사와 약 이름을 맞춰 읽는다.":"연   제가 잠들면 누가 약장을 열죠?")+"\n"+
                (Has("staff")?"샘 옆에 세운 연륜의 지팡이.":"지한   씨앗이 물을 찾을 때까지만 있자.")+"\n"+
                (Has("harpoon")?"고래등 작살의 자루에 어머니의 매듭이 남았다.":"해주   저 배, 방향을 틀 수 있겠는데?"),
                Has("weight")?"새벽의 종추. 한결이 누나 곁에 먼저 앉는다.":"한결   큰종 말고 내 손종 좀 꺼내 줘.");
            if(!Has("keys"))To("연과 약을 나누고 열쇠 규약을 베낀다","villages","keys");
            if(!Has("seed"))To("시원지에 심고 500년에 가지 인계","villages","seed");
            else if(!Has("heart")&&!Has("staff"))To("현대 계단을 돌려 미래 심재 회수","villages","heart");
            else if(Has("heart"))To("심재로 지팡이를 만든다","villages","-heart","staff");
            if(!Has("buoy"))To("현대 부표와 아라 고리를 고정한다","villages","buoy");
            else if(!Has("harpoon"))To("미래 광각을 가져와 작살을 잇는다","villages","harpoon");
            if(!Has("mould"))To("검종소에서 시원지 신 본으로","villages","mould");
            else if(!Has("stone"))To("아라 방울로 겹울림 돌을 찾는다","villages","stone");
            else if(!Has("weight"))To("500년 손종을 맞추고 더 앉는다","villages","weight");
            To("밤 식당으로","home");break;
        case "work":
            VoyagePanel("오로라호  /  작업대","서우   맡긴 물건이랑 받은 물건, 따로 적었어요.","완성한 물건은 다시 만들 수 없다.","Atlas");
            To("241번 벽장","pen");To("약함과 손목 고리","ring");To("제방 방패","scale");To("출항","sea");break;
        case "pen":
            VoyagePanel("성 밖  /  241번",Has("nib")?"어제의 펜촉 한 자루. 틀과 표본은 벽장에 남았다.":Has("ink")?"펜대 하나와 먹빛 결정 하나. 작업대로.":Has("deposit")?"241번을 등지고 돌자. 성 밖 반대편 손잡이에 밀랍이 묻었다.":Has("sample")?"펜대는 유리 너머에 있다. 검종소에 먹을 맡길 수 있을까.":"서우   내일 처음 하는 일. 이 제목으로 갈까요?","소라의 ‘일’은 그대로.");
            if(!Has("sample"))To("호외 게시 후 견본을 본다","pen","sample");
            else if(!Has("deposit"))To("500년 황동 틀에 먹을 맡긴다","pen","deposit");
            else if(!Has("ink")&&!Has("nib"))To("현대 반대편에서 회수","pen","ink");
            else if(!Has("nib"))To("작업대에서 펜촉 제작","pen","-ink","nib");
            To("작업대로","work");break;
        case "ring":
            VoyagePanel("나래  /  두 고리",Has("watch")?"열두 겹의 회중시계 하나. 손목의 짝도 풀어 넣었다.":Has("pair")?"손목 하나와 겹시각환 하나.":Has("door")?"돌문은 열려 있다. 손목의 짝 하나.":Has("box")?"하나는 약함에, 하나는 손목에.":"아라의 고리 한 쌍.","벽화의 손은 지워진 채다.","Arcana");
            if(!Has("box"))To("아라 약함에 하나 맡긴다","ring","box");
            else if(!Has("door"))To("시원지 돌문을 연다","ring","door");
            else if(!Has("watch")&&!Has("pair"))To("열린 문 안쪽 턱에서 회수","ring","pair");
            else if(Has("pair"))To("그늘 약속  ·  산성 열두 번째 자리","ring","-pair","watch");
            To("작업대로","work");break;
        case "scale":
            VoyagePanel("건우  /  제방 방패",Has("armor")?"유성 갑옷 한 벌. 들것 손잡이에 새 고리 두 개.":Has("scale")?"유성 비늘은 한 장. 작업대에서 대장님 갑옷을 펴 보자.":Has("hunter")?"사냥꾼이 나왔다. 들것 공방에 불이 켜진다.":"아라 관측대에서 500년 망루까지 별자리를 맞춘다.","방패 가운데 별은 남는다.","Highlands");
            if(!Has("hunter"))To("시원지 사냥꾼을 밖으로 옮긴다","scale","hunter");
            else if(!Has("scale")&&!Has("armor"))To("비늘을 받는다","scale","scale");
            else if(Has("scale"))To("선실에서 갑옷을 편다","scale","armor","-scale");
            To("작업대로","work");break;
        case "stone":
            VoyagePanel("500년  /  배수구",Has("water")?"물이 옆 구멍으로 빨려 들어간다. 바꿀 수 있는 건 사본뿐이다.":"석공   물을 좀 부어 주실래요? 빈 구멍이 먼저 울어요.","승선부에 미래 탁본 두 장.","Highlands");
            if(!Has("water"))To("흙손으로 물을 붓는다","stone","water");
            else{To("터널 사본을 준다","rail","-steps");To("뜨는 계단 사본을 준다","rail","steps");}
            To("출항","sea");break;
        case "rail":case "stairs":case "tunnel":
            bool rail=scene=="rail";
            VoyagePanel("현대  /  "+(rail?"공용 난간":Has("steps")?"뜨는 계단":"터널"),Has("steps")?"수리공 미주가 계단을 고친다.":"길잡이 미주와 은. "+(Has("met")?"나래의 빈손에 등잔이 얹힌다.":"늘 받던 등잔이 걸려 있다."),"승선부의 탁본 두 장.","Highlands");
            hint+="     /     "+crossing+"칸  ·  "+(Has("steps")?"계단":"터널");
            Choice("앞으로 한 칸",()=>StepAcross(1));
            Choice("뒤로 한 칸",()=>StepAcross(-1));
            if(!rail && Has("steps")&&!Has("met"))To("모녀를 만난다","stairs","met");
            To("미래 부조를 본다","relief");To("출항","sea");break;
        case "relief":
            VoyagePanel("2000년  /  부조",Has("steps")?"물 위로 층층이 솟은 발판.":"암벽을 꿰뚫는 긴 길.");To("현대 난간으로","rail");break;
        case "cabin":
            VoyagePanel("오로라호  /  조종석",Has("compass")?"무명의 나침반 하나. 빈 이름 칸.":Has("ray")?"표지가 남은 기둥. 굴뚝 아래 등판으로.":"다혜가 늦은 당직을 선다.",(Has("family")&&Has("compass")?"뒷면에 야간반 이름. ":"")+(Has("alarm")?"알람 구멍 하나.":"")+"배의 나침반은 제자리.","Atlas");
            if(!Has("duty"))To("다혜와 당직을 선다","duty","duty");
            if(!Has("moored")&&!Has("ray"))To("해안 시험 뒤 가오리를 보낸다","cabin","ray");
            else if(!Has("moored"))To("아라 굴뚝 아래 등판으로","helm");
            if(!Has("alarm"))To("약장 알람을 켠다","cabin","alarm");
            To(Has("moored")?"문으로":"출항",Has("moored")?"dock":"sea");break;
        case "duty":VoyagePanel("조종석 당직","다혜   등받이 좀 잡아 줘. 오늘만큼은 나도 창밖 좀 보게.");To("등받이를 잡는다","cabin");break;
        case "helm":
            VoyagePanel("뒤집힌 선체  /  조타실",Has("compass")?"빈 이름 칸.":"귀항침이 고요해진다.","","Arcana");
            if(!Has("compass"))To("귀항침을 조립한다","helm","compass");To("등판을 지나 돌아간다","cabin");break;
        case "shell":
            VoyagePanel("강 어귀  /  매듭 길",Has("tow")?"자매가 걸어 나왔다.":Has("found")?"수색대가 부두 줄 두 가닥으로 버틴다. 배의 줄은 갑판에 있다.":"수색대   한쪽만 놓아 보세요. 안에서 답이 와요.");
            if(!Has("found"))To("천 끝을 잡는다","shade");else if(!Has("tow"))To("줄을 하나 더 걸자","shell","tow");
            To("출항","sea");break;
        case "shade":case "light":
            VoyagePanel("조개  /  도윤 · 나래 · 지한 · 해주",scene=="shade"?"돛 그림자 아래 살이 느슨해진다.":"한쪽에 그림자가 걸렸다.");
            To("방어",scene=="shade"?"light":"wash");To("빛 보내기",scene=="light"?"shell":"wash",scene=="light"?"found":"-found");break;
        case "wash":VoyagePanel("물결에 밀렸다","여긴 가리고, 저긴 비춰요!");To("천 끝부터 다시","shade");break;
        case "map":
            VoyagePanel("지도공의 종이",Has("address")?"접은 종이 끝에 작은 배가 남았다.":"500년 지도공이 갯길을 접어 건넨다.",Has("look")?(Has("address")?"두 사람의 일터와 글씨가 남았다.":"현대 남매에게 주소를 보여 주자."):"미래 전망대의 물금 두 줄.");
            if(!Has("look"))To("두 높이를 맞춘다","look","look");
            if(!Has("address"))To("받침을 마저 그려 본다","address","address");To("출항","sea");break;
        case "look":VoyagePanel("미래 전망대","물 빠진 보행로 밑으로 납작한 문이 나타난다.");To("지도로","map");break;
        case "address":VoyagePanel("현대 남매","동생   이거 제가 쓴 거예요. ‘산’의 받침을 꼭 저렇게 그렸거든요.");To("지도로","map");break;
        default:FinalPage();break;
        }
    }
    void StepAcross(int offset){
        int dest=crossing+offset;
        if(dest<0||dest>8)return;
        facts.Remove("step"+crossing);
        crossing=dest;
        if(dest==8)Enter(Has("steps")?"stairs":"tunnel");
        else if(dest==0)Enter("rail");
        else {scene="rail";focus=0;Mark("step"+dest);WriteVoyage();}
    }
    void FinalPage(){
        switch(scene){
        case "dock":
            VoyagePanel("왕도 남문 바깥   /   17:56 정지","깃발이 펄럭인다. 유리 너머 물고기 등은 멎었다.\n배달함에 동원 쪽지 한 장. 아직 발송하지 않았다.","선실을 다녀와도 닻은 그대로다.","Midnight");
            To("선실로","cabin","moored");To("아직 갈 곳이 있다","sea","away","-moored");
            To("여덟 명을 확인하고 들어간다","orders","-moored","dispatch");break;
        case "orders":
            VoyagePanel("남문  /  발송 한 번   ·   조장 포함 14명씩 세 줄","일곱 사람이 동시에   너.\n도윤   여덟.\n부관은 대열 밖으로 나온다. 배의 접이식 들것은 맨 옆에 세운다.","금빛은 조장. 부관이 동원 쪽지를 접어 넣는다.","Midnight");To("문 안으로","clock");break;
        case "clock":
            VoyagePanel("문 안 넷   /   밖 넷","왼쪽은 멈춘 왕도. 오른쪽 유리 안에는 작은 손자국.\n"+(Has("wrong")?"병원 창이 떨린다. 도윤   오른쪽에 손자국!":"재하   딱 한 번만 더."),"건우   그쪽을 떼어 내!","Midnight");
            To("17:56",Has("wrong")?"again":"clock","wrong");To("최초의 18:11","boss");break;
        case "again":VoyagePanel("유리 안의 기록","바늘이 제자리로 돌아간다.");To("17:56","again");To("최초의 18:11","boss");break;
        case "drum":
            VoyagePanel("17:56  /  성 안 · 장구 첫 타","빵 봉지를 펼친 재하가 병원 약도를 짚는다.\n"+(Has("tow")?"언니가 물때 줄을 보고 배를 돌린다.":Has("found")?"수색대가 부두 줄 두 가닥을 잡고 버틴다.":""),"조장 포함 마흔둘. 성 안팎의 시계가 함께 움직인다.");To("층계참으로","landing");break;
        case "landing":
            VoyagePanel("17:57  /  층계참","병실 조에서 계단 조로. 옆문 밖 부관이 "+(Has("armor")?"새 고리 두 개":"기존 손잡이")+"를 잡는다.\n천막 앞 인계 후 흰 선으로 돌아온다.");To("뒤창으로","back");break;
        case "back":
            VoyagePanel("17:58  /  뒤창","다혜가 배의 접이식 들것을 뒤창에 붙인다. 병실 조는 옆문으로 간다.");To("안쪽 병실부터","curtain");To("창가부터","curtain","window");break;
        case "curtain":
            VoyagePanel("17:59  /  가림막 안 · 덜컥",Has("window")?"해주가 창틀의 침대를 민다. 재하가 안쪽 환자를 발견한다.":"도윤이 모퉁이의 환자를 발견한다. 해주가 창틀을 넘는다.","딸이 침대 밑으로 굴러간 종이 모자를 줍는다.");To("모자를 펴서 흔든다","signal");To("할머니와 같이 부른다","signal","call");break;
        case "signal":
            VoyagePanel("17:59  /  복도",Has("call")?"가림막 안 · 할머니   여기!\n한결   두 분이요!":"사락. 종이 끝이 다시 펼쳐진다.\n한결   여기요! 침대 뒤에 둘 더 있어요!");To("두 사람을 옮긴다","collapse");break;
        case "collapse":VoyagePanel("18:00  /  병원 붕괴","딸이 귀를 막는다. 할머니의 손이 종이 모자를 붙든다.");To("광장으로","square");break;
        case "square":VoyagePanel("18:11  /  지금 · 남문 광장","모자가 까딱인다. 부관은 동원 쪽지 대신 봉지 약도를 건넨다.\n재하가 제 손목을 움켜쥔다. 아이가 봉지 밑을 두 번 접어 준다.");To("여덟 종으로","lineup");break;
        case "lineup":VoyagePanel("23:59   /   옛 기록 · 서기 1000년 마지막 밤","서린   사람 소리가 안 나도 돼요. 뭐든…… 두 번만.","","Midnight");break;
        case "bell":VoyagePanel("지금 · 해솔항","도윤의 손바닥에 팽팽한 줄 자국이 팬다.","","Midnight");To("종줄을 당긴다","farewell");break;
        case "farewell":VoyagePanel("열세 번째 울림","서린이 자기 귀환선을 지운다.\n나래   선생님?","","");To("다음","future");break;
        case "future":VoyagePanel("서기 2000년   /   해솔호","아이   저까지 열일곱이요!\n"+(Has("closed")?"마지막 승객이 매듭을 보낸다.":"발판의 낮은 등 둘이 켜진다."),"","Morning");To("첫 아침으로","morning");break;
        case "morning":VoyagePanel("서기 1001년   /   해솔항", (Has("hold")?"수제비":"맑은 생선국")+" 냄새가 난다.\n"+(Has("sword")?(Has("diary")?"도윤이 칼등으로 세 번 불빛을 가린다.":"도윤이 윤 씨의 계단을 비춘다."):"두 사람이 식당에서 손을 흔든다."),"","Morning");To("창가로","bowl");break;
        case "bowl":VoyagePanel("해솔항 여관","해주가 손을 놓는다. 도윤은 그릇을 두 손으로 받친다.\n스카프 너머로 빈자리가 들어온다.","","Morning");To("아홉 번째 그릇을 놓는다","credits");break;
        case "credits":VoyagePanel("그릇 닿는 소리. 숟가락 닿는 소리.","여덟 사람이 고개를 돌린다. 빈 의자에 햇빛이 든다.\n"+(Has("family")?"조선소에서 지한이 소매를 건넨다.":"소매는 지한의 가방에 남았다."),"도윤   나래   지한   해주   건우   다혜   서우   한결","Morning");break;
        case "kitchen":VoyagePanel("새벽   /   부엌","엎어 둔 그릇 여덟 개. 국솥 옆 아홉 번째 그릇"+(Has("cloth")?" 밑에 천 무늬 받침이 보인다.":".")+"\n첫 야간조를 마친 낯선 손님이 문 앞에 선다.","","Morning");break;
        case "end":VoyagePanel("","주인   돈은 나중에 주세요. 이름이 어떻게 돼요?","","");Choice("제목으로",()=>Switch(View.Title));break;
        default:VoyagePanel("기록 오류","이 기록의 장면을 읽을 수 없습니다.");Choice("돌아가기",OpenVoyage);break;
        }
    }
}
