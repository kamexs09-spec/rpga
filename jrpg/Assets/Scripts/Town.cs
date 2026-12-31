using System;

public sealed partial class Chronicle
{
    int room,errand,tideNote,gold;
    int TownEra { get { return chapter==0?3:era; } }
    bool RuinedPort { get { return chapter==0; } }
    static readonly string[] District={"부두","항구 거리","제비 여관","잡화점","민가","수문","시계탑","해안길"};
    static readonly string[] BellReport={
        "물길을 따라 나무를 두드리는 소리가 울린다.","마법으로 새긴 음표가 종 표면에서 빛난다.",
        "종 아래에 대피 신호를 적은 쪽지가 걸려 있다.","종은 잠잠하다. 창고 사람들은 모두 대피했다.",
        "갈라진 종 안쪽에 오래된 구조 신호가 남아 있다."
    };
    static readonly string[][] Signs={
        DockNames,new[]{"제비 여관","잡화점","민가"},
        new[]{"침대","여관 주인","목각 제비"},new[]{"소모품 진열대","상인","장비 진열대"},
        new[]{"가족 기록","주민","화로"},new[]{"수문 바퀴","수문지기","조작대"},
        new[]{"시계 톱니","관리인","시계 계기"}
    };
    void LoadTown(int[] state) {
        if(state.Length!=3 || (uint)state[0]>7 || (uint)state[1]>3 || (uint)state[2]>3 ||
            (!inHarbor && state[0]!=0) || (state[0]==6 && chapter==0 && !signalFound))
            throw new FormatException();
        room=state[0]; errand=state[1]; tideNote=state[2];
    }
    void ChangeRoom(int id) {
        room=id; footX=438; footY=536; rightward=true; cameraX=CameraGoal();
        Switch(View.Harbor); Save();
    }
    string Sign(int i) {
        if(room==6 && i==2 && chapter==0) return "멈춘 시침";
        if(room==5 && i==2 && errand==1) return "흩어진 명찰";
        if(room==6 && i==0 && tideNote==1) return "조수표 조각";
        return Signs[room][i];
    }
    string TaskHint() {
        if(room==7) return "몬스터를 클릭하거나 가까이 가서 Enter로 도전하세요.";
        if(room==6 && chapter==0) return "오른쪽의 멈춘 시침을 조사하세요.";
        if(room==0 && chapter==0) return signalFound?"시계탑 입구를 조사하세요.":"오른쪽 부두의 구조 신호를 조사하세요.";
        if(room==1) return "건물을 클릭하거나 골목을 따라 뒤편으로 걸어가세요.";
        if(room==2) return "탁자의 목각 제비에 글자가 새겨져 있습니다.";
        if(room==3) return "상인과 이야기하거나 진열대를 조사하세요.";
        if(room==4) return errand==3?"명찰을 가족에게 돌려주었습니다.":"주민에게 가족의 이야기를 들어 보세요.";
        if(room==5) return errand==1?"오른쪽 조작대에서 명찰을 찾으세요.":"수문지기에게 이곳의 물길을 물어보세요.";
        return "방향키로 걷거나 조사 지점을 클릭하세요.";
    }
    void TownAction(int place) {
        if(room==1) { ChangeRoom(place+2); return; }
        if(place==1) {
            rightward=footX<=DockX[1];
            Save(); Switch(View.Talk); return;
        }
        bool left=place==0;
        switch(room) {
            case 2:
                if(left) {
                    foreach(var h in cast) h.Recover();
                    Say("잠시 쉬었습니다. 일행의 HP와 MP가 모두 회복되었습니다.");
                } else if(tideNote==0) {
                    tideNote=1;
                    Say("목각 제비의 조수표가 찢어졌다. 시계탑 톱니 옆에서 나머지를 찾자.");
                } else Say(tideNote==1?"남은 조각은 시계탑에 있다.":"제비의 배에는 산꼭대기 항구의 만조 시각이 적혀 있다.");
                break;
            case 3: Save(); OpenMarket(); return;
            case 4: Say(left?"가족의 이름 옆에 저마다 타야 할 배가 적혀 있다.":"불가에 젖은 뱃사람의 외투가 걸려 있다."); break;
            case 5:
                if(!left && errand==1) {
                    errand=2; Say("낡은 명찰을 찾았습니다. 민가의 주민에게 돌려주세요.");
                } else Say(left?"수문 바퀴에 오래된 물때가 층층이 남아 있다.":"조작대에 남은 경고문   ·   종이 울리면 높은 곳으로");
                break;
            case 6:
                if(!left && chapter==0) { LeaveHarbor(); return; }
                if(left && tideNote==1) {
                    tideNote=2; Say("톱니 옆에서 조수표 조각을 발견했습니다. 여관 주인에게 전하세요.");
                } else Say(left?"커다란 톱니 사이로 바닷바람이 불어온다.":"시계 계기에 여러 시대의 조위가 기록돼 있다.");
                break;
        }
        Save();
    }
    void FinishTalk() {
        Switch(View.Harbor);
        if(room==3) { OpenMarket(); return; }
        if(room==4 && errand==0) {
            errand=1; Say("의뢰 수락   ·   수문의 조작대에서 명찰을 찾으세요.");
        } else if(room==4 && errand==2) {
            errand=3; Reward("잃어버린 명찰",80);
        } else if(room==2 && tideNote==2) {
            tideNote=3; Reward("찢어진 조수표",60);
        }
        Save();
    }
    void Reward(string name,int amount) {
        int paid=Math.Min(amount,GoldLimit-gold);
        gold+=paid; Cue("victory"); Say(name+"   ·   의뢰 완료   +"+paid+" G");
    }
    void TalkPanel() {
        c.Rect(0,0,1280,720,"#020E2355");
        Panel(42,493,1196,201);
        c.Text(ResidentName(room),77,510,754,37,22,Gold,0,true);
        string words=room==2 && tideNote==2?"잃어버린 조각이군요! 여기에 적힌 건 산꼭대기 항구의 만조 시각이에요.\n덕분에 손님들에게 다시 온전한 이야기를 들려줄 수 있겠어요.":ResidentLine(room);
        c.Text(words,78,552,830,103,19,White);
        string action=room==3?"거래하기":room==4 && errand==0?"의뢰 수락":
            room==4 && errand==2?"명찰 전달  +80 G":room==2 && tideNote==2?"조수표 전달  +60 G":"대화 마치기";
        Button(action,934,530,265,52,FinishTalk,true,17);
        if(action!="대화 마치기") Button("다음에",934,600,265,48,()=>Switch(View.Harbor),false,16);
    }
    string QuestSummary() {
        string first=errand==1?"명찰 → 수문":errand==2?"명찰 → 민가":"";
        string second=tideNote==1?"조수표 → 시계탑":tideNote==2?"조수표 → 여관":"";
        return first!="" && second!=""?first+"    /    "+second:first+second;
    }
    bool DebugTown(string key) {
        int index=Array.IndexOf(new[]{"debug-street","debug-inn","debug-shop","debug-house","debug-gate","debug-tower","debug-dialog","debug-market"},key);
        if(index<0) return false;
        Reset(); inHarbor=true; signalFound=true;
        ChangeRoom(index==6?4:index==7?3:index+1);
        if(index==6) { footX=548; footY=484; Switch(View.Talk); }
        if(index==7) OpenMarket();
        return true;
    }
}
