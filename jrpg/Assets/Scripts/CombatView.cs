using System;

public sealed partial class Chronicle
{
    static readonly int[] StageX={809,980,884,1070,300}, StageY={450,452,500,506,485};
    static readonly string[] Sparks={"#FFC868","#85EFFF","#6BFFBD","#FF94CE"};

    void Combat() {
        c.Image(battle.EnemyId==0?"Harbor":battle.EnemyId==1?"Highlands":"Midnight",0,0,1280,720);
        c.Rect(0,0,1280,720,"#05102A26");
        Dust();
        Panel(28,23,407,97);
        c.Text(battle.EnemyName,51,33,270,37,23,White,0,true);
        c.Text(battle.EnemyHp+" / "+battle.EnemyMax,245,39,162,32,18,Gold,2,true);
        Gauge(51,77,357,10,battle.EnemyHp,battle.EnemyMax,"#EE8167");
        c.Text(battle.Intent,51,89,355,27,15,Mist);
        Panel(1031,23,220,58);
        Center("라운드   "+battle.Round.ToString("00"),1031,25,220,51,20,Gold);
        var p=beat==null?0:1-motion/Duration;
        int combo=beat==null?0:Link(beat.Effect);
        if(combo>0) c.Rect(0,0,1280,720,"#01062685");
        for(int i=4;i>=0;i--) {
            bool enemy=i==4;
            bool active=beat==null && view==View.Fight && battle.Turn==i;
            Hero h=enemy?null:battle.Party[i];
            bool acting=beat!=null && (beat.Actor==i || (!enemy && h.Id<combo));
            bool targeted=beat!=null && (beat.Target==i || (beat.Target==5 && !enemy));
            bool hit=targeted && p>.39f && p<.81f && beat.Amount>0;
            float x=StageX[i],y=StageY[i];
            string pose=acting?beat.Pose:hit?"hit":!enemy&&h.Hp==0?"down":"idle";
            if(acting && pose=="attack") x+=(enemy?1:-1)*Math.Min(1,Sin(p*3.14f)*1.25f)*(enemy?235:310);
            if(hit) x+=Sin(p*70)*9;
            if(enemy && view==View.Won) continue;
            c.Shadow(x,y,enemy?123:40,enemy?27:14);
            if(active || (acting&&!enemy)) {
                c.Ring(x,y,47,.24f,Gold,2);
                c.Ring(x,y,53,.24f,"#FFC64D88",1);
                if(active) {
                    float cy=y-134+Sin(time*6)*3;
                    c.Diamond(x,cy,10,"#132334");
                    c.Diamond(x,cy,8,Gold);
                    c.Diamond(x,cy,3,White);
                }
            }
            float t=acting?p:hit?(p-.39f)*2.3f:(time*.8f+i*.12f)%1;
            if(enemy) EnemyArt.Draw(c,battle.EnemyId,x,y,3.15f,pose,t);
            else Actors.Draw(c,h.Id,x,y,2.9f,pose,t);
            if(acting && pose=="cast") {
                string glow=enemy?"#FB96F7":Sparks[h.Id%4];
                for(int k=0;k<14;k++) {
                    float a=k*.449f+p*7;
                    c.Diamond(x+Cos(a)*50,y-26-92*((k*.21f+p*1.8f)%1),3,glow);
                }
                c.Ring(x,y-48,67,.81f,glow,1);
            }
        }
        if(beat!=null) {
            Effects(p,combo);
            Panel(463,37,534,55);
            Center(beat.Text,465,38,530,50,22,combo>0?Gold:White);
        }
        if(view==View.Lost || view==View.Won) { Outcome(); return; }
        Commands();
        for(int i=0;i<4;i++) {
            var h=battle.Party[i];
            JobStats s=h.Stats;
            int x=615+i%2*320,y=525+i/2*88;
            bool turn=beat==null && battle.Turn==i;
            Panel(x,y,310,82);
            if(turn) c.Frame(x,y,310,82,Gold,2);
            c.Text(h.Name,x+17,y+10,86,32,21,h.Hp<=0?"#FD7969":turn?Gold:White,0,true);
            c.Text(Jobs.All[h.JobId].Name,x+17,y+41,94,26,15,Mist);
            c.Text("HP",x+110,y+9,43,22,14,Mint,0,true);
            c.Text(h.Hp+" / "+s.Hp,x+157,y+9,136,22,15,White,2,true);
            Gauge(x+110,y+32,182,6,h.Hp,s.Hp,Mint);
            c.Text("MP",x+110,y+40,43,22,14,"#92B9FF",0,true);
            c.Text(h.Mp+" / "+s.Mp,x+157,y+40,136,22,15,White,2,true);
            Gauge(x+110,y+63,182,6,h.Mp,s.Mp,"#7DA9FA");
        }
    }
    void Gauge(int x,int y,int w,int h,int val,int max,string color) {
        c.Rect(x,y,w,h,"#243951");
        if(val>0) c.Rect(x,y,w*val/(float)max,h,color);
    }
    void Commands() {
        Panel(28,525,574,170);
        if(beat!=null || battle.Turn==4) {
            Center(beat==null?"적의 행동":beat.Text,28,554,574,90,23,Gold);
            return;
        }
        var choices=battle.Options;
        int start=turnPage*8;
        for(int i=start;i<Math.Min(choices.Count,start+8);i++) {
            int index=i, j=i-start;
            var skill=choices[i];
            string cost=skill.Mp==0?"":"  "+(Link(skill.Kind)>0?"각 ":"")+skill.Mp+" MP";
            Button((j+1)+"   "+skill.Name+cost,42+j%2*276,536+j/2*32,270,29,
                ()=>Act(index),Link(skill.Kind)>0,15);
        }
        if(choices.Count>8)
            Button(turnPage==0?"다음 ›":"‹ 이전",490,665,98,23,()=>turnPage=1-turnPage,false,14);
        string hint=focus+start<choices.Count?choices[focus+start].Desc:"보유한 다른 기술을 봅니다.";
        c.Text(hint,48,662,choices.Count>8?430:535,27,14,Mist);
    }

    void Outcome() {
        bool win=view==View.Won;
        Panel(118,526,1044,167);
        c.Text(win?"전투 승리":"일행이 쓰러졌다",159,546,710,44,27,Gold,0,true,true);
        bool linked=Array.TrueForAll(battle.Party,h=>h.Progress("novice")==Jobs.Threshold);
        string reward=!win?"직업과 출전 동료를 바꾸고 재도전할 수 있습니다.":
            !practice && battle.EnemyId==0 ? (linked?"초보자 숙련 완료!   2인 · 3인 · 4인 합격기를 익혔습니다.":
            "직업 숙련 완료! 합격기를 익히려면 참여할 동료의 초보자 직업을 숙련하세요.") :
            "출전 동료의 직업 숙련이 완료되었습니다. 새로운 직업에 도전하세요.";
        c.Text(reward,159,595,730,70,18,White);
        Button(win?"계속":"재도전",912,550,211,51,()=>{
            if(!win) { view=battleOrigin; StartBattle(battle.EnemyId,practice); }
            else if(practice) Switch(View.Atlas);
            else Go(chapter);
        });
        Button("동료 · 전직",912,613,211,49,CrewMenu);
    }

    void Effects(float p,int combo) {
        if(combo>0 && p>.18f && p<.8f) {
            foreach(var h in battle.Party) {
                if(h.Id>=combo) continue;
                int k=Array.IndexOf(battle.Party,h);
                float sx=StageX[k]-25, sy=StageY[k]-55;
                float u=Math.Min(1,(p-.18f)*3.9f);
                for(int i=1;i<=28;i++) {
                    float t=u*i/28, t0=u*(i-1)/28;
                    float rise=100+h.Id*57;
                    c.Line(sx+(300-sx)*t0,sy+(385-sy)*t0-Sin(t0*3.14f)*rise,
                        sx+(300-sx)*t,sy+(385-sy)*t-Sin(t*3.14f)*rise,5,Sparks[h.Id]);
                }
            }
        }
        if(p<.37f) return;
        float q=(p-.37f)/.63f;
        for(int i=0;i<5;i++) {
            if(i!=beat.Target && !(beat.Target==5 && i<4)) continue;
            float x=StageX[i],y=StageY[i]-(i==4?102:60);
            string color=beat.Amount<0?Mint:combo>0?Gold:beat.Actor==4?"#FF85B5":"#96EAFF";
            int count=combo>0?22+combo*7:16;
            if(q<.8f) {
                float r=(combo>0?174:85)*q;
                for(int k=0;k<count;k++) {
                    float a=k*6.283f/count;
                    float dist=r*(k%3+2)*.52f;
                    float dx=Cos(a)*dist,dy=Sin(a)*dist;
                    c.Line(x+dx*.64f,y+dy*.64f,x+dx,y+dy,k%3+1,combo>0?Sparks[k%4]:color);
                    c.Diamond(x+dx,y+dy,3,White);
                }
                if(beat.Effect=="slash") {
                    c.Line(x-74,y+72,x+72,y-72,8,Gold);
                    c.Line(x-74,y+72,x+72,y-72,3,White);
                } else {
                    c.Ring(x,y,r,1,color,4);
                    c.Ring(x,y,r+15,1,White,1);
                    if(combo>0) {
                        c.Line(x,0,x,y+96,28,"#F2CA82B0");
                        c.Line(x,0,x,y+100,7,White);
                    }
                }
            }
            if(beat.Amount!=0 && beat.Target!=5)
                Center((beat.Amount<0?"+":"")+Math.Abs(beat.Amount),x-96,y-57-q*74,192,66,combo>0?56:36,beat.Amount<0?Mint:White);
        }
        if(beat.Target==5 && beat.Amount!=0)
            Center((beat.Amount<0?"전체 회복  +":"전체 피해  ")+Math.Abs(beat.Amount),730,232-q*45,439,55,25,beat.Amount<0?Mint:White);
    }
}
