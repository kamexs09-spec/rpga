using System;

public sealed partial class Chronicle
{
    static readonly int[] StageX={809,980,884,1070,300}, StageY={450,452,500,506,485};
    static readonly string[] Sparks={"#FFC868","#85EFFF","#6BFFBD","#FF94CE"};

    int EnemyX(int i) { return battle.EnemyCount==1?300:battle.EnemyCount==2?175+265*i:130+210*i; }
    int EnemyY(int i) { return battle.EnemyCount==1?485:i==1?415:480; }
    bool PickFoe(float x,float y) {
        if(battle.EnemyCount<2) return false;
        for(int i=0;i<battle.EnemyCount;i++)
            if(Math.Abs(x-EnemyX(i))<100 && y>=EnemyY(i)-225 && y<=EnemyY(i)+12 && battle.SelectEnemy(i)) {
                Cue("select"); return true;
            }
        return false;
    }
    void CycleFoe() {
        for(int i=1;i<battle.EnemyCount;i++)
            if(battle.SelectEnemy((battle.SelectedEnemy+i)%battle.EnemyCount)) { Cue("select"); return; }
    }
    void Squad(float p) {
        if(beat==null && view==View.Fight) {
            Panel(454,32,540,62);
            Center("Tab 또는 적 클릭으로 대상 변경     ·     불  ›  번개  ›  물  ›  불",455,33,538,60,16,White);
        }
        for(int i=0;i<battle.EnemyCount;i++) {
            bool acting=beat!=null && beat.Actor==4 && beat.Foe==i;
            bool hit=beat!=null && beat.Actor!=4 && beat.Target==4 && (beat.Hits!=null?beat.Hits[i]>0:beat.Foe==i);
            if(battle.HpAt(i)<=0 && !(hit && p<.79f) && !acting) continue;
            int id=battle.IdAt(i);
            float x=EnemyX(i),y=EnemyY(i);
            bool chosen=battle.SelectedEnemy==i;
            Panel(x-97,y-224,194,55);
            if(chosen) c.Frame(x-97,y-224,194,55,Gold,2);
            Center(Monsters.Name(id)+"  ·  "+ElementLabel[Monsters.Element(id)],x-95,y-222,190,34,16,chosen?Gold:White);
            Gauge((int)x-79,(int)y-187,158,7,battle.HpAt(i),battle.MaxAt(i),"#F58C70");
            if(acting && beat.Pose=="attack") x+=140*Sin(p*3.14f);
            if(hit && p>.39f) x+=Sin(p*70)*6;
            c.Shadow(x,y,78,15);
            if(chosen) c.Ring(x,y,84,.2f,Gold,2);
            FieldArt.Draw(c,id,x,y,2.3f,acting?beat.Pose:hit && p>.39f?"hit":"idle",acting||hit?p:(time*.8f+i*.19f)%1);
        }
    }

    void Combat() {
        c.Image(FieldFight?CoastArt:battle.EnemyId==0?"Harbor":battle.EnemyId==1?"Highlands":"Midnight",0,0,1280,720);
        c.Rect(0,0,1280,720,"#05102A26");
        Dust();
        Panel(28,23,407,97);
        c.Text(battle.EnemyName,51,33,270,37,23,White,0,true);
        if(FieldFight) c.Text(ElementLabel[Monsters.Element(battle.EnemyId)],212,33,61,37,15,Gold,1,true);
        c.Text(battle.EnemyHp+" / "+battle.EnemyMax,245,39,162,32,18,Gold,2,true);
        Gauge(51,77,357,10,battle.EnemyHp,battle.EnemyMax,"#EE8167");
        c.Text(battle.Intent,51,89,355,27,15,Mist);
        Panel(1031,23,220,58);
        Center("라운드   "+battle.Round.ToString("00"),1031,25,220,51,20,Gold);
        var p=beat==null?0:1-motion/Duration;
        int combo=beat==null?0:Link(beat.Effect);
        if(combo>0) c.Rect(0,0,1280,720,"#01062685");
        if(battle.EnemyCount>1) Squad(p);
        for(int i=4;i>=0;i--) {
            bool enemy=i==4;
            if(enemy && battle.EnemyCount>1) continue;
            if(!enemy && i>=battle.Party.Length) continue;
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
            if(enemy && FieldFight) FieldArt.Draw(c,battle.EnemyId,x,y,3.35f,pose,t);
            else if(enemy) EnemyArt.Draw(c,battle.EnemyId,x,y,3.15f,pose,t);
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
        if(FieldFight && battle.Party.Length==3) {
            Panel(935,613,310,82);
            Center("선택 대상   ·   승리 보상",935,620,310,30,16,Gold);
            int n=battle.EnemyId-3;
            Center(Coins[n]+" G   ·   "+Inventory.Names[PrizeItem[n]]+" "+DropChance[n]+"%",935,651,310,32,16,Mist);
        }
        for(int i=0;i<battle.Party.Length;i++) {
            var h=battle.Party[i];
            JobStats s=h.Stats;
            int x=615+i%2*320,y=525+i/2*88;
            bool turn=beat==null && battle.Turn==i;
            Panel(x,y,310,82);
            if(turn) c.Frame(x,y,310,82,Gold,2);
            c.Text(h.Name+" Lv."+h.Level,x+13,y+10,96,32,16,h.Hp<=0?"#FD7969":turn?Gold:White,0,true);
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
    enum CommandMenu { Main, Techniques, Magic, Items }
    CommandMenu menu;
    int selectedItem=-1;
    int numberedCommands;
    static readonly string[] CommandNames={"공격","특기","마법","아이템","방어하기","도주하기"};
    static readonly string[] CommandHints={
        "무기로 적을 공격합니다.","고유 기술과 물리 기술, 합격기를 사용합니다.",
        "직업으로 배운 공격·회복 마법을 사용합니다.","소지한 아이템을 사용합니다.",
        "이번 라운드에 받는 피해를 절반으로 줄입니다.","성공률 50%  ·  파티당 라운드 1회  ·  실패 시 행동 소모"
    };
    void OpenCommands(CommandMenu next,int page=0) {
        selectedItem=-1;
        menu=next; turnPage=page; focus=numberedCommands=0;
        buttons.Clear(); noticeTime=0;
    }
    void Commands() {
        Panel(28,525,574,170);
        numberedCommands=0;
        if(beat!=null || battle.Turn==4) {
            Center(beat==null?"적의 행동":beat.Text,28,554,574,90,21,Gold);
            return;
        }
        if(menu==CommandMenu.Main) {
            numberedCommands=6;
            for(int j=0;j<6;j++) {
                int command=j;
                bool locked=j==5 && !battle.CanEscape;
                float x=42+j%2*276,y=537+j/2*38;
                string label=(j+1)+"   "+CommandNames[j];
                if(locked) {
                    bool hot=Zone(x,y,270,34,()=>Say(battle.EscapeReason));
                    c.Frame(x,y,270,34,hot?Gold:"#53657B");
                    c.Text(label+"   ·   불가",x,y,270,34,15,"#91A0AE",1,true);
                } else Button(label,x,y,270,34,()=>Choose(command),false,17);
            }
            string hint=focus==5 && !battle.CanEscape?battle.EscapeReason:
                focus<6?CommandHints[focus]:"난이도를 변경합니다.";
            c.Text(hint,46,653,540,33,15,Mist);
            return;
        }
        string title=menu==CommandMenu.Techniques?"특기":menu==CommandMenu.Magic?"마법":"아이템";
        string desc="";
        if(menu==CommandMenu.Items) {
            desc=ItemCommands();
        } else {
            var options=battle.Options;
            bool magic=menu==CommandMenu.Magic;
            var list=new System.Collections.Generic.List<int>();
            for(int i=1;i<options.Count-1;i++)
                if(Jobs.IsMagic(options[i])==magic) list.Add(i);
            int start=turnPage*6;
            numberedCommands=Math.Min(6,list.Count-start);
            if(list.Count==0) Center("배운 마법이 없습니다.",42,565,542,44,19,Mist);
            for(int j=0;j<numberedCommands;j++) {
                int index=list[start+j];
                var skill=options[index];
                bool combo=Link(skill.Kind)>0;
                string cost=(combo?"  각 ":"  ")+skill.Mp+" MP";
                Button((j+1)+"   "+skill.Name+cost,42+j%2*276,537+j/2*36,270,32,
                    ()=>Act(index),combo,15);
                if(focus==j) desc=skill.Desc;
            }
            if(list.Count>6)
                Button(turnPage==0?"다음 ›":"‹ 이전",385,653,86,30,()=>OpenCommands(menu,1-turnPage),false,14);
        }
        c.Text(title,44,650,64,36,16,Gold,0,true);
        c.Text(desc,109,648,numberedCommands==6 || turnPage>0?268:351,40,13,Mist);
        Button("돌아가기",480,653,104,30,()=>{
            if(!CancelItemTarget()) OpenCommands(CommandMenu.Main);
        },false,15);
    }
    bool CancelItemTarget() {
        if(menu!=CommandMenu.Items || selectedItem<0) return false;
        OpenCommands(CommandMenu.Items);
        return true;
    }
    string ItemCommands() {
        if(selectedItem<0) {
            string hint="";
            for(int i=0;i<Inventory.Names.Length;i++) {
                if(bag.Count(i)==0) continue;
                int id=i, j=numberedCommands++;
                Button((j+1)+"   "+Inventory.Names[id]+"   × "+bag.Count(id),
                    42+j%2*276,537+j/2*38,270,34,()=>{selectedItem=id; noticeTime=0;},false,16);
                if(focus==j) hint=Inventory.Descriptions[id];
            }
            if(numberedCommands==0) Center("사용할 수 있는 아이템이 없습니다.",42,565,542,44,19,Mist);
            return hint;
        }
        int item=selectedItem;
        numberedCommands=battle.Party.Length;
        for(int i=0;i<numberedCommands;i++) {
            int target=i;
            var ally=battle.Party[target];
            int recovery=bag.Recovery(item,ally);
            string amount=recovery==0 ? "사용 불가" : (item==Inventory.Mana?"MP +":"HP +")+recovery;
            Button((i+1)+"   "+ally.Name+"   ·   "+amount,42+i%2*276,537+i/2*38,270,34,()=>{
                var action=battle.UseItem(bag,item,target);
                Animate(action,"이 동료에게는 사용할 수 없습니다.");
                if(action!=null) Save();
            },recovery>0,16);
        }
        return Inventory.Names[item]+"   ·   사용할 동료를 선택하세요.";
    }
    void Choose(int command) {
        switch(command) {
            case 0: Act(0); break;
            case 1: OpenCommands(CommandMenu.Techniques); break;
            case 2: OpenCommands(CommandMenu.Magic); break;
            case 3: OpenCommands(CommandMenu.Items); break;
            case 4: Act(battle.Options.Count-1); break;
            case 5: Animate(battle.TryEscape(),battle.EscapeReason); break;
        }
    }
    void Outcome() {
        bool win=view==View.Won;
        Panel(118,526,1044,167);
        c.Text(win?"전투 승리":"일행이 쓰러졌다",159,546,710,44,27,Gold,0,true,true);
        if(win) c.Text(xpReport,338,547,565,42,15,Mint);
        if(FieldFight) {
            c.Text(win?fieldReward:"전투 보상 없이 필드로 돌아갈 수 있습니다.",159,595,735,65,17,White);
            Button(win?"필드로":"재도전",912,550,211,51,()=>{
                if(win) Switch(View.Harbor);
                else { view=View.Harbor; FightGroup(fieldSpot); }
            });
            if(!win) Button("물러나기",912,613,211,49,Retreat);
            return;
        }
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
                    float tx=EnemyX(beat.Foe),ty=EnemyY(beat.Foe)-100;
                    c.Line(sx+(tx-sx)*t0,sy+(ty-sy)*t0-Sin(t0*3.14f)*rise,
                        sx+(tx-sx)*t,sy+(ty-sy)*t-Sin(t*3.14f)*rise,5,Sparks[h.Id]);
                }
            }
        }
        if(p<.37f) return;
        float q=(p-.37f)/.63f;
        for(int i=0;i<5;i++) {
            if(i!=beat.Target && !(beat.Target==5 && i<battle.Party.Length)) continue;
            if(i==4 && beat.Hits!=null) {
                for(int n=0;n<beat.Hits.Length;n++) if(beat.Hits[n]>0) {
                    float cx=EnemyX(n),cy=EnemyY(n)-84;
                    c.Ring(cx,cy,88*q,.7f,Mint,4);
                    Center(beat.Hits[n].ToString(),cx-72,cy-58-q*60,144,50,32,White);
                }
                continue;
            }
            float x=i==4?EnemyX(beat.Foe):StageX[i],y=i==4?EnemyY(beat.Foe)-102:StageY[i]-60;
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
