using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
#if !UNITY_5_3_OR_NEWER
using System.Drawing;
#endif

static class HaesolTests {
    sealed class Screen : ArtCanvas {
        public Dictionary<string,Action> buttons=new Dictionary<string,Action>();
        public string text="";
        public override void Text(string v,float x,float y,float w,float h,int size,string color,int align,bool bold,bool serif){
            text+=v+"\n";
            if(h==50 || v.StartsWith("해솔항  ·  본편"))buttons.Add(v,()=>game.Click(x+w/2,y+h/2));
        }
        public override void Rect(float x,float y,float w,float h,string color){}
        public override void Image(string asset,float x,float y,float w,float h){}
        public override void Line(float x,float y,float x2,float y2,float width,string color){}
    }
    static Chronicle game;
    static string file,folder;
    static Screen Page(){var s=new Screen();game.Draw(s);return s;}
    static void See(string yes,string no=null){
        var text=Page().text;
        if(!text.Contains(yes)||(no!=null&&text.Contains(no)))throw new Exception(yes+" / "+no+"\n"+text);
    }
    static void Go(string labels){
        foreach(var label in labels.Split('|')){
            var s=Page();
            var a=s.buttons.Where(p=>p.Key.StartsWith(label,StringComparison.Ordinal)).ToArray();
            if(a.Length!=1)throw new Exception(label+"\n"+s.text);
#if UNITY_STANDALONE && !UNITY_EDITOR
            frames.Add(new Frame{label=label,text=s.text});
#endif
            a[0].Value();
        }
    }
    static void Reload(){
        string before=Page().text;
#if UNITY_STANDALONE && !UNITY_EDITOR
        frames.Add(new Frame{restart=true});
#endif
        game=new Chronicle(file,s=>{});game.Key("m");Go("해솔항  ·|해솔항 이어");
        if(Page().text!=before)throw new Exception("Resume: "+before+" != "+Page().text);
    }
    static void SaveSteps(string labels){
        foreach(var label in labels.Split('|')){Go(label);Reload();}
    }
    static void Shot(string name){
#if !UNITY_5_3_OR_NEWER
        using(var bitmap=new Bitmap(1280,720))
        using(var g=Graphics.FromImage(bitmap))
        using(var canvas=new DesktopCanvas()){
            canvas.Paint(g,game,1,0,0);
            bitmap.Save(Path.Combine(folder,name+".png"),System.Drawing.Imaging.ImageFormat.Png);
        }
#endif
    }
    static void Duel(string cmd){
        int n=0;
        while(Page().buttons.ContainsKey("공격") && n++<280)Go(cmd);
        if(n>=280)throw new Exception("stalled battle");
    }
    static void Run(int route){
        bool full=route==1,partial=route>=2,late=route==3;
        file=Path.Combine(folder,"demo"+route+".sav");
#if UNITY_STANDALONE && !UNITY_EDITOR
        frames.Add(new Frame{restart=true,label="route"+route});
#endif
        File.WriteAllText(file,"KEEP");
        game=new Chronicle(file,s=>{});
        game.Key("m");Go("해솔항  ·|첫 장면|시작한다");See("그땐 두 번이면 돼","서린");
        Go("문틈|"+(full?"저 녀석":"내가 앞")+"|줄을|검을");
        See("강철 주먹",full?null:"피해가 절반");
        if(route==0){
            Shot("fight");See("약 1병","약을 쓰고");
            for(int i=0;i<12&&!Page().text.Contains("약을 쓰고");i++)Go("방어");
            Go("약을");See("약 0병");Duel("방어");See("전멸");Go("전투부터");See("약 1병","안내 끄기");Duel("방어");Go("전투부터");
        }
        Duel("공격");See("국자가 허공");Reload();Go("잔향의");
        if(!full){Go("마른");See("난간에 빈 솥");Go("덮는다");}
        Go("빈 솥|두 번");game.Tick(5);See("한 번. 도윤");Go("두 번째");
        if(partial){Go("수첩");See("쇠줄","난간에 빈 솥");Go("덮는다");}
        Go("간판|날개|이름을|태엽|태엽|창에|다음");Reload();See("04:17","검을 뽑는다");Go("덧창");See("윤 씨는요");Go("2장");
        if(full)Go("닫고");
        Go("대피종|"+(full?"수송선":"돛줄")+"|성 밖");
        SaveSteps("탁본");See("사본 한 장만","탁본과 수첩을");
        SaveSteps("사본|미래 선창|수압문|수압문|수압문|점검구");See("사본 각 하나");
        var bag=File.ReadAllLines(file+".haesol").Skip(2).ToArray();
        if(bag.Any(x=>x.EndsWith("Box"))||bag.Distinct().Count()!=bag.Length)throw new Exception("duplicate delivery");
        if(full||partial){
            SaveSteps("세공|241|호외|작업대로|241");See("유리 너머","반대편에서 회수");
            SaveSteps("500년|작업대로|241");See("밀랍","작업대에서 펜촉");
            SaveSteps("현대 반대|작업대로|241");
            See("펜대 하나","맡긴다");
            if(full){SaveSteps("작업대에서|작업대로|241");See("어제의 펜촉","회수");}
            SaveSteps("작업대로|약함|아라 약함|시원지|작업대로|약함|열린 문");
            See("겹시각환 하나","돌문을 연다");
            if(full){SaveSteps("그늘");See("회중시계","겹시각환");}
            SaveSteps("작업대로|제방|시원지|비늘");
            if(full){SaveSteps("선실에서");See("갑옷 한 벌","비늘을 받는다");}
            Go("작업대로|출항|석공|흙손|터널|뒤로");See("0칸");
            for(int i=0;i<9;i++)Go("앞으로");
            See("8칸");Go("미래 부조");See("암벽");Go("현대 난간");
            for(int i=0;i<8;i++)Go("앞으로");
            if(partial){
                SaveSteps("출항|석공|뜨는|앞으로|앞으로");
                for(int i=0;i<6;i++)Go("앞으로");
                if(!late)SaveSteps("모녀");
                SaveSteps("출항|석공|터널");
                See(late?"늘 받던":"빈손에 등잔","수리공");Shot("rail");
                for(int i=0;i<8;i++)Go("앞으로");
                for(int i=0;i<9;i++)Go("뒤로");
                See("0칸");
            }
            Go("출항|조타실|다혜와|등받이|해안|출항|조타실|아라 굴뚝");
            if(full){SaveSteps("귀항침");See("빈 이름 칸");}
            Go("등판|출항|강 어귀|천 끝|빛 보내기");See("밀렸다");SaveSteps("천 끝|방어|빛 보내기");
            See("두 가닥");
            if(full)Go("줄을");
            Go("출항|지도공");
            if(partial){SaveSteps("두 높이|지도로");See("주소를","제가 쓴");Go("받침|지도로");}
            else Go("받침|지도로|두 높이|지도로");
            See("두 사람의 일터","제가 쓴");
            Go("출항|해솔의|일곱");
            if(full){
                SaveSteps("어머니|담에게|작업동|남은 마을|연과|시원지에|현대 계단|심재로|현대 부표|미래 광각|검종소|아라 방울|500년 손종");
                See("새벽의 종추");See("연륜의 지팡이");See("고래등 작살");Go("밤 식당|출항");
            }else Go("새 표지|출항");
        }
        Go("11장");
        if(route!=0){
            Go("선실로");See("약장","다혜와");Go("약장|문으로|아직");See("도윤의 손");
            if(partial)Go("조타실|아라 굴뚝|귀항침|등판|출항");
            if(late)SaveSteps("강 어귀|줄을|출항|해솔의|작업동|출항");
            SaveSteps("남문 계류|선실로");See("구멍 하나","약장 알람");Go("문으로");
        }
        Go("여덟");See("14명씩");Go("문 안|17:56");See("창이 떨린다");Go("17:56");See("제자리","창이 떨린다");Go("최초");
        Duel("공격");See("장구 첫 타");Shot("drum"+route);
        if(partial&&!late)See("두 가닥","언니가");
        if(full||late)See("물때 줄");
        Go("층계참");See(full?"새 고리":"기존 손잡이");Go("뒤창");See("17:58");
        Go(full?"창가|할머니":"안쪽|모자");See(full?"두 분이요":"둘 더");Go("두 사람|광장");See("지금 · 남문 광장");
        Go("여덟 종");See("두 번만","종줄을 당긴다");WaitCredits();Go("종줄");See("선생님?");Go("다음");See(full?"매듭":"낮은 등");
        Go("첫 아침");See(full?"수제비":"맑은 생선국");if(partial)See("계단","세 번");if(full)See("세 번");
        Go("창가|아홉");See(full||late?"건넨다":"가방");WaitCredits();See("아홉 번째",full?null:"천 무늬");if(full)See("천 무늬");
        WaitCredits();See("이름이 어떻게","서린");
        var saved=File.ReadAllLines(file+".haesol");
        if(full && !new[]{"nib","staff","harpoon","weight","sword","compass","armor","watch","keys","family","cloth","address","look","tow","water"}.All(saved.Contains))
            throw new Exception("missing completed story");
        if(partial && (!saved.Contains("scale")||!saved.Contains("pair")||saved.Contains("watch")||saved.Contains("armor")))
            throw new Exception("pending parts were consumed");
        if(File.ReadAllText(file)!="KEEP")throw new Exception("demo save changed");
        Console.WriteLine("PASS "+route+" to last guest, demo sentinel unchanged");
    }
    static void WaitCredits(){
#if UNITY_STANDALONE && !UNITY_EDITOR
        frames.Add(new Frame{text=Page().text});
#endif
        game.Tick(4.1f);
    }
#if UNITY_STANDALONE && !UNITY_EDITOR
    sealed class Frame {public string text,label; public bool restart;}
    static readonly List<Frame> frames=new List<Frame>();
    public static System.Collections.IEnumerator Play(Action<Chronicle> show){
        if(Main()!=0){UnityEngine.Application.Quit(1);yield break;}
        var end=new UnityEngine.WaitForEndOfFrame();
        string save=null;
        int num=0;
        UnityEngine.Debug.Log("Haesol captures "+folder);
        foreach(var frame in frames){
            if(frame.restart){
                if(frame.label!=null){
                    save=Path.Combine(folder,frame.label+".sav");
                    File.WriteAllText(save,"KEEP");
                }
                game=new Chronicle(save,s=>{});game.Key("m");show(game);
                continue;
            }
            if(num==0)yield return new UnityEngine.WaitForSecondsRealtime(1f);
            yield return null;
            yield return end;
            var page=Page();
            if(page.text!=frame.text){
                UnityEngine.Debug.LogError("Frame "+num+" expected "+frame.text+" got "+page.text);
                UnityEngine.Application.Quit(2);yield break;
            }
            if(num%60==0 || frame.label==null || frame.label=="층계참" || frame.label=="아홉" || frame.label=="최초" || frame.label=="종줄" || frame.label=="두 사람" || frame.label=="미래 부조" || frame.label=="약을"){
                var img=UnityEngine.ScreenCapture.CaptureScreenshotAsTexture();
                if(!img || img.GetPixel(80,20).a==0){
                    UnityEngine.Debug.LogError("No rendered picture on "+num);
                    UnityEngine.Application.Quit(3);yield break;
                }
                File.WriteAllBytes(Path.Combine(folder,num+".png"),UnityEngine.ImageConversion.EncodeToPNG(img));
                UnityEngine.Object.Destroy(img);
            }
            if(frame.label==null)game.Tick(4.1f);
            else page.buttons.Single(p=>p.Key.StartsWith(frame.label,StringComparison.Ordinal)).Value();
            num++;
        }
        yield return end;
        See("이름이 어떻게","서린");
        UnityEngine.Debug.Log("HAESOL PLAYER PASS "+num);
        UnityEngine.Application.Quit(0);
    }
#endif
#if UNITY_EDITOR
    public static void RunEditor(){
        if(Main()!=0)throw new Exception("Haesol rehearsal failed");
        UnityEngine.Debug.Log("HAESOL PASS 4 runs");
    }
#endif
    public static int Main(){
        folder=Path.Combine(Path.GetTempPath(),"haesol-"+Guid.NewGuid());
        Directory.CreateDirectory(folder);Console.WriteLine(folder);
        try{for(int i=0;i<4;i++)Run(i);return 0;}
        catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
}
