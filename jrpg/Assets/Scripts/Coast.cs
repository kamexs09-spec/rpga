using System;

public sealed partial class Chronicle
{
    const int Coast=7, RespawnSeconds=20;
    static readonly int[] FoeX={770,1510,2260}, FoeY={487,529,490};

    static readonly int[] Coins={18,26,21,24,29,33},DropChance={45,55,40,40,55,20};
    readonly float[] respawn=new float[75];
    readonly Random loot=new Random();
    string fieldReward;
    bool FieldFight { get { return battle!=null && battle.EnemyId>=3; } }
    string CoastArt { get { return RuinedPort?"Harbor":Land[TownEra]; } }
    float cameraX;
    int Pan { get { return (int)Math.Round(cameraX); } }
    int RightEdge { get { return room==Coast?2640:1180; } }
    int BackEdge { get { return room==1?315:430; } }
    float CameraGoal() {
        if(room==Coast) return Math.Max(0,Math.Min(1480,footX-640));
        return room==1?Math.Max(-250,Math.Min(250,(footX-640)*.57f)):0;
    }
    bool DebugField(string key) {
        if(key!="debug-coast" && key!="debug-mist" && key!="debug-crab" && key!="debug-alley" && key!="debug-occlusion" && key!="debug-loot") return false;
        Reset(); inHarbor=true;
        if(key=="debug-alley" || key=="debug-occlusion") {
            ChangeRoom(1);
            footX=key=="debug-alley"?1140:270;
            footY=key=="debug-alley"?545:343;
        } else {
            ChangeRoom(Coast);
            if(key=="debug-mist") footX=1300;
            if(key=="debug-crab" || key=="debug-loot") {
                StartBattle(3);
                if(key=="debug-loot") { battle.EnemyHp=1; Act(0); Tick(1); }
            }
        }
        cameraX=CameraGoal();
        return true;
    }
    void Retreat() {
        foreach(var h in cast) h.Recover();
        Switch(View.Harbor); Music(); Say("필드로 복귀했습니다."); Save();
    }
    int NearFoe() {
        for(int i=0;i<3;i++)
            if(respawn[TimerIndex(i)]<=0 && Math.Abs(footX-FoeX[i])<=128 && Math.Abs(footY-FoeY[i])<93) return i;
        return -1;
    }
    void Challenge() {
        int n=NearFoe();
        if(n<0) { Say("몬스터 가까이에서 도전하거나 몬스터를 클릭하세요."); return; }
        Save(); FightGroup(n);
    }
    void CoastPoint(float x,float y) {
        StopWalking();
        for(int i=0;i<3;i++) {
            if(Math.Abs(x-FoeX[i])>118 || y<FoeY[i]-170 || y>FoeY[i]+25) continue;
            if(respawn[TimerIndex(i)]>0) { Say("잠시 후 다시 나타납니다."); return; }
            approach=i; following=true; goalX=FoeX[i]+(footX<FoeX[i]?-105:105);
            goalY=FoeY[i]; return;
        }
        if(y>=400) {
            following=true;
            goalX=Math.Max(100,Math.Min(RightEdge,x)); goalY=Math.Max(430,Math.Min(590,y));
        }
    }
    bool ClickFieldMarker(float x,float y) {
        for(int i=0;i<FoeX.Length;i++) {
            float position=FoeX[i]-Pan;
            if(position>=119 && position<=1161) continue;
            int start=position<119?20:1030, row=220+55*i;
            if(x<start || x>start+230 || y<row || y>row+42) continue;
            CoastPoint(FoeX[i],FoeY[i]);
            return true;
        }
        return false;
    }
    void FieldLandmark(int x) {
        if(port==1 || port==2) {
            // Split banners on the outer rampart, gold-trimmed standards in the capital.
            string cloth=port==1?"#982D45":"#275595";
            c.Rect(x-5,286,10,144,"#251B35");
            c.Rect(x-2,284,4,144,"#C18E58");
            c.Diamond(x,279,10,Gold);
            c.Rect(x-33,289,66,6,"#46334A");
            for(int i=0;i<13;i++) {
                int offset=(int)(Sin(i*.31f+time*2)*3);
                int height=port==1?89+Math.Abs(i-6)*4:116-Math.Abs(i-6)*4;
                c.Rect(x-26+i*4,295+offset,4,height,i==1||i==11?Gold:cloth);
                c.Rect(x-26+i*4,292+offset+height,4,4,Gold);
            }
            c.Diamond(x,336,14,Gold); c.Diamond(x,336,8,cloth);
            c.Rect(x-20,410,40,20,"#34334B");
            c.Rect(x-24,407,48,6,"#ABA1A3");
        } else if(port==3) {
            c.Rect(x-4,314,8,115,"#3F3144");
            for(int n=0;n<4;n++) {
                float a=time*1.4f+n*1.5708f;
                for(int r=7;r<=55;r+=3) {
                    int px=x+(int)(Cos(a)*r), py=314+(int)(Sin(a)*r);
                    c.Rect(px-4,py-4,8,8,"#4A3A54");
                    c.Rect(px-2,py-2,5,5,r%4==0?Gold:White);
                }
            }
            c.Diamond(x,314,10,Gold);
        } else {
            int y=336+(int)(Sin(time*2+x)*8);
            c.Rect(x-21,404,42,25,"#291E44");
            c.Rect(x-25,398,50,7,"#8953B0");
            c.Ring(x,y,44,.72f,"#C88FFE",2);
            c.Diamond(x,y,29,"#291F49"); c.Diamond(x,y,23,"#9152CF");
            c.Diamond(x,y,12,"#F4D3FF");
        }
    }
    void DrawCoast() {
        c.Image(CoastArt,-Pan*.13f,0,1480,720);
        c.Rect(0,408,1280,210,"#0A294044");
        for(int i=0;i<52;i++) {
            int x=i*55-Pan;
            if(x < -110 || x>1320) continue;
            int y=402+i*17%25;
            c.Rect(x+(int)(Sin(time*1.3f+i)*9),y,24,2,"#90F4FF99");
            c.Rect(x+14,y+5,32,2,"#A4EFF277");
            if(port==0 && i%3==0) Mooring(x,429,i%2==0);
            if(port!=0 && i%7==0) FieldLandmark(x);
            int v=i*13%17;
            c.Rect(x,596-v,54,25+v,"#15283F");
            c.Rect(x+3,596-v,48,6,"#58617B");
            c.Rect(x+8,596-v,24,2,"#88A6B3");
            c.Rect(x+6,606-v,35,7,"#273A5A");
        }
        for(int i=0;i<3;i++) {
            float x=FoeX[i]-Pan,y=FoeY[i];
            if(x<119 || x>1161) {
                bool left=x<119;
                float start=left?20:1030;
                int row=220+55*i;
                Panel(start,row,230,42);
                Center((left?"‹  ":"")+MonsterLabel(i)+(respawn[TimerIndex(i)]>0?"  "+Math.Ceiling(respawn[TimerIndex(i)])+"초":"")+(left?"":"  ›"),start,row,230,42,15,White);
                continue;
            }
            bool resting=respawn[TimerIndex(i)]>0;
            Panel(x-117,y-166,234,38);
            Center(MonsterLabel(i)+(resting?"  "+Math.Ceiling(respawn[TimerIndex(i)])+"초":"  ·  도전"),x-117,y-166,234,38,16,resting?Mist:Gold);
            if(resting) continue;
            c.Shadow(x,y,62,17);
            var group=Encounter(i);
            for(int j=group.Length-1;j>=0;j--) {
                float offset=j==0?0:j==1?-73:73;
                FieldArt.Draw(c,group[j],x+offset,y-(j==0?0:26),group.Length==1?1.65f:1.15f,"idle",(time*.8f+i*.4f+j*.2f)%1);
            }
        }
    }
}
