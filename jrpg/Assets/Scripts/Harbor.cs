using System;

public sealed partial class Chronicle
{
    readonly Inventory bag=new Inventory();
    View bagOrigin;
    static readonly int[] DockX={240,620,1040};
    static readonly string[] DockNames={"시계탑 입구","보급 상자","구조 신호"};
    float footX,footY,goalX,goalY,stride;
    int held,approach;
    bool inHarbor,signalFound,supplyTaken,walking,rightward,following;

    void ResetHarbor() {
        bag.Reset();
        inHarbor=signalFound=supplyTaken=false;
        footX=438; footY=536; stride=0; rightward=true;
        StopWalking();
    }
    string HarborData() {
        return string.Join(",",inHarbor?1:0,signalFound?1:0,supplyTaken?1:0,
            (int)Math.Round(footX),(int)Math.Round(footY));
    }
    void LoadHarbor(int[] state) {
        if(state.Length!=5 || state[3]<100 || state[3]>RightEdge || state[4]<BackEdge || state[4]>590 ||
            Blocked(state[3],state[4]))
            throw new FormatException();
        for(int i=0;i<3;i++) if((uint)state[i]>1) throw new FormatException();
        inHarbor=state[0]==1; signalFound=state[1]==1; supplyTaken=state[2]==1;
        if(inHarbor && ((chapter==0 && port!=0) || (chapter!=0 && (Story[chapter].Action!="map" || (port!=0 && room!=Coast)))))
            throw new FormatException();
        footX=state[3]; footY=state[4];
    }
    void EnterHarbor() {
        inHarbor=true; ChangeRoom(0);
    }
    void LeaveHarbor() {
        inHarbor=false; room=0;
        if(chapter==0) { Go(1); return; }
        Switch(View.Visit); Save();
    }
    void TakeSupplies() {
        if(supplyTaken) { Say("이미 보급품을 챙겼습니다."); return; }
        if(bag.Count(0)>97 || bag.Count(1)>98 || bag.Count(2)>98) {
            Say("소지품에 여유가 없습니다."); return;
        }
        supplyTaken=true;
        bag.Add(0,2); bag.Add(1,1); bag.Add(2,1);
        Cue("select"); Say("회복약 2개   ·   마나약 1개   ·   부활약 1개 획득"); Save();
    }
    int Nearby() {
        if(room==Coast) return NearFoe();
        if(footY<430) return -1;
        for(int i=0;i<DockX.Length;i++)
            if(Math.Abs(footX-DockX[i])<90 && footY<=510) return i;
        return -1;
    }
    void Investigate() {
        int place=Nearby();
        StopWalking();
        if(room==Coast) { Challenge(); return; }
        if(place>=0 && room!=0) { TownAction(place); return; }
        if(place==0) {
            if(signalFound || chapter!=0) { ChangeRoom(6); return; }
            Say("먼저 오른쪽 부두에서 구조 신호를 확인하세요.");
        } else if(place==1) { TakeSupplies(); }
        else if(place==2) {
            Cue("select");
            signalFound=true;
            Say(chapter==0?"짧게 세 번, 길게 두 번… 시계탑 아래 창고에서 온 신호다.":BellReport[TownEra]);
        } else Say("표식 가까이 다가가거나 조사할 장소를 클릭하세요.");
        Save();
    }
    public void StopWalking() {
        held=0; approach=-1; following=walking=false;
    }
    static int Direction(string key) {
        return key=="left"?1:key=="right"?2:key=="up"?4:key=="down"?8:0;
    }
    public void Release(string key) { held &= ~Direction(key); }
    bool HarborKey(string key) {
        int direction=Direction(key);
        if(direction!=0) {
            following=false; approach=-1; held|=direction; return true;
        }
        if(key=="ok") Investigate();
        else if(key=="i") OpenBag();
        else if(key=="back") {
            if(room==Coast && port!=0) LeaveHarbor();
            else if(room!=0) ChangeRoom(room>=2 && room<=4?1:0);
            else if(chapter!=0) LeaveHarbor();
            else { Save(); Switch(View.Title); }
        } else return false;
        return true;
    }
    void PointWalk(float x,float y) {
        if(room==Coast && ClickFieldMarker(x,y)) return;
        if(y<225 || y>615) return;
        x+=Pan;
        if(room==Coast) { CoastPoint(x,y); return; }
        int place=-1;
        for(int i=0;i<3;i++)
            if(Math.Abs(x-DockX[i])<=85 && y<=445) place=i;
        if(place<0 && y<425 && room!=1) return;
        StopWalking();
        following=true; approach=place;
        goalX=place<0?Math.Max(100,Math.Min(1180,x)):DockX[place];
        goalY=place<0?Math.Max(BackEdge,Math.Min(590,y)):484;
        if(Blocked(goalX,goalY)) goalY=430;
        // Approach beside a resident so the lead sprite does not cover their face.
        if(room>=2 && place==1) {
            rightward=footX<=DockX[1];
            goalX+=rightward?-72:72;
        }
    }
    bool Blocked(float x,float y) {
        if(room!=1 || y<=380 || y>=430) return false;
        foreach(int door in DockX) if(Math.Abs(x-door)<=155) return true;
        return false;
    }
    void Walk(float dt) {
        // Route clicks through one of the two alleys when crossing the building line.
        if(following && room==1 && ((footY<430 && goalY>=430) || (footY>380 && goalY<=380))) {
            float alley=footX<630?430:830;
            float stepLeft=dt*285;
            float horizontal=Math.Min(stepLeft,Math.Abs(alley-footX));
            footX+=Math.Sign(alley-footX)*horizontal;
            stepLeft-=horizontal;
            float across=goalY>=430?430:380;
            float vertical=Math.Min(stepLeft,Math.Abs(across-footY));
            footY+=Math.Sign(across-footY)*vertical;
            stride=(stride+(horizontal+vertical)/74)%1;
            walking=true;
            dt=(stepLeft-vertical)/285;
            if(dt<=0) return;
        }
        float dx=following?goalX-footX:((held&2)/2-(held&1));
        float dy=following?goalY-footY:((held&8)/8-(held&4)/4);
        float length=(float)Math.Sqrt(dx*dx+dy*dy);
        float step=dt*285;
        bool arrived=following && length<=step;
        if(arrived) step=length;
        float x=footX,y=footY;
        if(length>0) {
            float nextX=Math.Max(100,Math.Min(RightEdge,x+step*dx/length));
            float nextY=Math.Max(BackEdge,Math.Min(590,y+step*dy/length));
            if(!Blocked(nextX,y)) footX=nextX;
            if(room==1 && Blocked(footX,405)) {
                if(y>=430) nextY=Math.Max(430,nextY);
                if(y<=380) nextY=Math.Min(380,nextY);
            }
            if(!Blocked(footX,nextY)) footY=nextY;
            if(dx!=0) rightward=dx>0;
        }
        bool changed=x!=footX || y!=footY;
        if(changed) stride=(stride+step/74)%1;
        if(arrived) {
            following=false;
            if(approach>=0) { Investigate(); return; }
        }
        if((walking && !changed) || arrived) Save();
        walking=changed && !arrived;
    }
    void DrawHarbor() {
        if(room==0) HarborBackdrop(); else if(room==Coast) DrawCoast(); else TownBackdrop(room);
        Dust();
        int near=Nearby();
        if(room>=2 && room!=Coast) DrawResident(room,620,429);
        bool behind=room==1 && footY<=380;
        if(behind) DrawWalker(false);
        if(room==1) DrawStreetHouses();
        if(!behind || Blocked(footX,405)) DrawWalker(behind);
        for(int i=0;room!=Coast && i<3;i++) {
            if(behind && Math.Abs(footX-DockX[i])<155) continue;
            int x=DockX[i]-Pan, top=room==0?255:228;
            bool done=room==0 && (i==1?supplyTaken:i==2 && signalFound);
            bool objective=chapter==0 && (room==0 && i==(signalFound?0:2) || room==6 && i==2);
            bool task=room==5 && errand==1 && i==2 || room==4 && errand==2 && i==1 ||
                room==6 && tideNote==1 && i==0 || room==2 && tideNote==2 && i==1;
            Panel(x-90,top,180,38);
            Center(Sign(i)+(done?"  ·  완료":""),x-89,top,178,38,16,done||task?Mint:objective?Gold:White);
            c.Diamond(x,top+46+Sin(time*4+i)*3,7,objective?Gold:Mint);
        }
        Panel(24,22,548,80);
        c.Text(Years[TownEra]+"년   /   "+Ports[port]+"   ·   "+(room==Coast?FieldNames[port]:District[room]),46,28,500,34,21,Gold,0,true);
        c.Text(TaskHint(),46,62,511,30,16,White);
        Panel(1030,22,220,46);
        Center(gold+" G",1030,22,220,46,20,Gold);
        string quests=QuestSummary();
        if(quests!="") {
            Panel(825,78,425,47);
            Center(quests,825,78,425,47,16,Mint);
        }
        if(view==View.Talk) { TalkPanel(); return; }
        Panel(25,619,1230,81);
        c.Text("방향키 이동  ·  Enter 조사",46,633,255,26,16,White);
        c.Text("표식을 클릭하면 자동 이동",46,660,255,24,14,Mist);
        Button(near<0?"1  주변 조사":"1  "+(room==Coast?MonsterLabel(near):Sign(near)),278,636,190,46,Investigate,near>=0,16);
        if(port!=0) {
            Button("동료 · 전직",480,636,195,46,CrewMenu,false,16);
            Button("소지품  I",687,636,150,46,OpenBag,false,16);
            Button("탐색 화면으로  Esc",859,636,358,46,LeaveHarbor,false,16);
            return;
        }
        Button("2  마을 거리",476,636,148,46,()=>ChangeRoom(1),room==1,16);
        Button("3  수문",632,636,120,46,()=>ChangeRoom(5),room==5,16);
        Button("4  부두",760,636,120,46,()=>ChangeRoom(0),room==0,16);
        Button(room==Coast?"5  부두 귀환":"5  해안길 전투",595,24,208,42,()=>ChangeRoom(room==Coast?0:Coast),true,17);
        Button("소지품  I",888,636,130,46,OpenBag,false,16);
        Button(room!=0?"이전 구역  Esc":chapter==0?"저장 후 제목으로":"탐험 마치기",1026,636,205,46,()=>HarborKey("back"),false,16);
    }
    void DrawWalker(bool silhouette) {
        if(!silhouette) c.Shadow(footX-Pan,footY,42,14);
        Actors.Draw(c,line[0],footX-Pan,footY,2.85f,walking?"walk":"idle",walking?stride:time%1,rightward,silhouette);
    }
    void OpenBag() {
        bagOrigin=view;
        if(view==View.Harbor) Save();
        Switch(View.Bag);
    }
    void DrawBag() {
        c.Image("Atlas",0,0,1280,720);
        c.Rect(0,0,1280,720,"#020A20A8");
        Panel(175,105,930,506);
        c.Text("일행의 소지품",225,139,620,45,29,Gold,0,true,true);
        c.Text(gold+" G",780,139,267,45,22,Gold,2,true);
        for(int i=0;i<Inventory.Names.Length;i++) {
            float y=211+i*93;
            c.Rect(216,y,848,78,"#15334AD0");
            string hue=i==0?"#FC877B":i==1?"#75CFFF":Gold;
            c.Diamond(259,y+42,17,hue);
            c.Rect(252,y+18,14,12,hue); c.Rect(250,y+16,18,6,White);
            c.Rect(251,y+36,6,6,White);
            c.Text(Inventory.Names[i],301,y,148,78,21,White,0,true);
            c.Text(Inventory.Descriptions[i],452,y,478,78,18,Mist);
            c.Text("× "+bag.Count(i),921,y,111,78,21,bag.Count(i)>0?Mint:Mist,2,true);
        }
        c.Text("전투에서 4번 아이템을 선택한 뒤 동료에게 사용하세요.",220,516,625,55,17,Mist);
        Button("돌아가기",860,516,202,55,()=>Switch(bagOrigin));
    }
}
