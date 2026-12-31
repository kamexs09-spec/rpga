using System;
using System.Collections.Generic;

// Draw once into a foot-relative grid. Shared poses are replayed as opaque runs.
public static class FieldArt
{
    struct Run { public int x,y,w,color; }
    static readonly Run[][] Cache=new Run[6*24][];
    static readonly string[] Ink={
        null,"#10132B","#273157","#465A86","#84A1C8","#D5E8FF",
        "#572138","#922F41","#D44839","#F77A42","#FFBC64","#FFF2B2",
        "#113760","#11638A","#169EB8","#36E8DE","#AEFFED","#FCFFFD",
        "#302166","#56409D","#7760D5","#B592F6","#F0C9FF",
        "#A3317F","#FF65BA","#FFCBEE"
    };
    public static void Draw(ArtCanvas c,int id,float x,float y,float scale,string pose,float progress)
    {
        if(id<3 || id>8 || scale<=0) return;
        int a=pose=="attack" || pose=="cast"?1:pose=="hit"?2:0;
        int f=Math.Max(0,Math.Min(7,(int)(progress*8)));
        int key=(id-3)*24+a*8+f;
        var runs=Cache[key] ?? (Cache[key]=new Grid().Compose(id,a,f));
        c.BeginActor(x,y);
        foreach(var r in runs)
            c.Rect(x+r.x*scale,y-r.y*scale,r.w*scale,scale,Ink[r.color]);
        c.EndActor();
    }
    sealed class Grid
    {
        const int W=128,H=80;
        readonly byte[,] pixels=new byte[H,W];
        static int Round(double v) { return (int)Math.Round(v); }
        void Dot(int x,int y,int k)
        {
            if((uint)(x+56)<W && y>0 && y<H) pixels[y,x+56]=(byte)k;
        }
        void Oval(int x,int y,int w,int h,int k)
        {
            for(int j=-h;j<=h;j++) {
                int u=Round(w*Math.Sqrt(1.0-j*j/(double)(h*h)));
                for(int i=-u;i<=u;i++) Dot(x+i,y+j,k);
            }
        }
        void Stroke(int x,int y,int u,int v,int width,int k)
        {
            int n=Math.Max(1,Math.Max(Math.Abs(x-u),Math.Abs(y-v)));
            for(int i=0;i<=n;i++) {
                int a=x+(u-x)*i/n,b=y+(v-y)*i/n;
                if(width==0) Dot(a,b,k); else Oval(a,b,width,width,k);
            }
        }
        void Jewel(int x,int y,int r)
        {
            for(int i=-r;i<=r;i++) {
                int a=r-Math.Abs(i);
                for(int j=-a;j<=a;j++)
                    Dot(x+j,y+i,Math.Abs(j)==a?1:Math.Abs(j)==a-1?10:i<0?13:j>0?14:16);
            }
            Stroke(x,y-1,x,y+2,0,17);
            Stroke(x-1,y+1,x+1,y+1,0,17);
        }
        int hit,attack;
        double phase;
        void Crab()
        {
            int x=attack-2*hit,y=23+Round(1.5*Math.Sin(phase))-hit;
            for(int s=-1;s<=1;s+=2) {
                for(int i=0;i<3;i++) {
                    int knee=s*(31-i*5),h=17-i*4,foot=knee+s*6;
                    Stroke(x+s*10,y-4,knee,h,4,1);
                    Stroke(knee,h,foot,3,3,1);
                    Stroke(x+s*10,y-4,knee,h,3,7);
                    Stroke(knee,h,foot,3,2,6);
                    Stroke(knee+s,h,foot,4,0,9);
                    Oval(knee,h,3,3,1); Oval(knee,h,2,2,8);
                    Dot(knee-1,h+1,11); Stroke(foot,3,foot+s*3,1,0,1);
                }
                int claw=x+s*(29+(s>0?attack:0)),z=y+13+Round(3*Math.Sin(phase+s))-attack;
                Stroke(x+s*14,y,claw,z-7,5,1);
                Stroke(x+s*14,y,claw,z-7,3,8);
                Stroke(x+s*13,y+2,claw,z-5,1,10);
                for(int j=-1;j<=1;j+=2) {
                    int a=claw+j*6,b=a-j*(attack>2?5:2);
                    Stroke(a,z,a+j,z+10,4,1); Stroke(a+j,z+10,b,z+16,2,1);
                    Stroke(a,z,a+j,z+10,3,8); Stroke(a+j,z+10,b,z+16,1,10);
                    Stroke(a-1,z+5,a-1,z+11,0,11);
                    Dot(b,z+16,17);
                }
                Oval(claw,z,11,10,1); Oval(claw,z,9,9,6);
                Oval(claw,z+2,9,7,8); Oval(claw-2,z+4,6,4,9);
                Stroke(claw-6,z+5,claw-2,z+7,1,11);
                Jewel(claw,z-2,4);
            }
            Oval(x,y-3,19,13,1); Oval(x,y-4,17,11,7);
            for(int i=0;i<3;i++) {
                Oval(x,y-10+i*4,8+i*3,3,6);
                Oval(x,y-9+i*4,7+i*3,2,10);
            }
            for(int i=-2;i<=2;i++) {
                int a=x+i*7,b=y+27-Math.Abs(i)*4;
                Stroke(a,y+9,a+i*2,b,3,1);
                Stroke(a,y+9,a+i*2,b,2,13);
                Stroke(a-1,y+11,a+i*2-1,b,0,16);
            }
            Oval(x,y+5,22,15,1); Oval(x,y+6,20,13,12);
            Oval(x,y+8,19,11,13); Oval(x-2,y+10,16,8,14);
            for(int i=-17;i<=17;i++) {
                int h=y+10+Round(2*Math.Sin(i*.55));
                Stroke(x+i,h,x+i,h+1,0,15);
                if(i%4==0) Dot(x+i,h+3,16);
            }
            Stroke(x-13,y+14,x-8,y+16,1,16);
            for(int s=-1;s<=1;s+=2) {
                int a=x+s*10;
                Oval(a,y,8,6,1); Oval(a,y,5,4,8);
                if(hit==0) {
                    Oval(a+1,y,3,3,11); Oval(a+2,y,1,2,1); Dot(a+2,y+1,17);
                } else Stroke(a-3,y,a+3,y,0,1);
                Stroke(a-s*6,y+3,a+s*6,y+6,1,10);
                Stroke(a-s*6,y+5,a+s*6,y+8,0,11);
            }
            Jewel(x,y+12,6);
            Stroke(x-3,y-6,x+3,y-6,0,1);
        }
        void Jelly()
        {
            int x=attack-hit*2,y=30+Round(2*Math.Sin(phase))-hit;
            int w=30+Round(2*Math.Cos(phase))+hit;
            for(int i=-4;i<=4;i++) {
                int n=24-Math.Abs(i)*2+Round(3*Math.Cos(phase+i));
                int last=x+i*6;
                for(int t=0;t<=n;t++) {
                    int a=x+i*6+Round((3+t*.14)*Math.Sin(phase+i+t*.25)+i*t*.085+attack*t*.14);
                    int b=y-t;
                    Stroke(last,b+1,a,b,2,1);
                    Stroke(last,b+1,a,b,1,i%2==0?19:13);
                    Dot(a-1,b,i%2==0?21:15);
                    last=a;
                }
                Oval(last,y-n,3,3,1); Oval(last,y-n,2,2,i%2==0?24:15);
                Dot(last-1,y-n+1,17);
            }
            int h=25+attack-hit*2;
            for(int j=0;j<=h;j++) {
                int a=Round(w*Math.Sqrt(1-j*j/(double)(h*h)));
                for(int i=-a;i<=a;i++) {
                    double u=i/(double)Math.Max(1,a);
                    double ripple=Math.Cos(u*10+phase*.25);
                    int k=j<4?18:j<8?19:j<14?20:j<20?14:15;
                    if(ripple<-.55) k=j<11?19:13;
                    if(ripple>.76) k=j<11?21:15;
                    if(j==6+Round(2*ripple)) k=22;
                    if(j>h-4) k=16;
                    if(Math.Abs(i)>=a-1 || j==h) k=1;
                    Dot(x+i,y+j,k);
                }
            }
            for(int i=-3;i<=3;i++) {
                int a=x+i*9,b=y+Round(1.5*Math.Cos(phase+i));
                Oval(a,b,6,4,1); Oval(a,b+1,5,3,20); Oval(a,b+2,4,2,21);
                Dot(a-1,b+2,17);
            }
            Oval(x-10,y+h-6,5,2,17);
            Oval(x-17,y+h-10,2,1,16);
            Jewel(x,y+h+1,5);
            for(int s=-1;s<=1;s+=2) {
                int a=x+s*8;
                Oval(a,y+8,4,5,1);
                if(hit==0) { Oval(a+1,y+8,2,3,24); Dot(a,y+10,17); }
                else Stroke(a-2,y+8,a+2,y+8,0,22);
                Jewel(x+s*21,y+10,4);
                for(int i=0;i<3;i++) {
                    int b=x+s*(32+i*3),v=y+6+(i*8+Round(phase*3))%22;
                    Oval(b,v,2,2,13); Oval(b,v,1,1,15); Dot(b-1,v+1,17);
                }
            }
        }
        void Plate(int x,int y,int w,int h,int shade,int mid,int shine)
        {
            Oval(x,y,w,h,1);
            Oval(x,y,w-1,h-1,shade);
            Oval(x,y+1,w-2,h-2,mid);
            Oval(x-w/4,y+h/3,Math.Max(1,w/2),Math.Max(1,h/4),shine);
            Dot(x-w/3,y+h/2,17);
        }
        void Joint(int x,int y,int u,int v,int r,int shade,int shine)
        {
            Stroke(x,y,u,v,r,1);
            Stroke(x,y,u,v,r-1,shade);
            Stroke(x-1,y+1,u-1,v+1,r-2,shine);
        }
        void Ember(int x,int y,int h)
        {
            for(int j=0;j<h;j++) {
                int w=(h-j+2)/4;
                int a=x-j/4+Round(Math.Sin(phase+x*.3+j*.39)*j*.18);
                for(int i=-w;i<=w;i++) {
                    int d=w-Math.Abs(i);
                    Dot(a+i,y+j,d==0?7:d==1?8:d==2?9:d==3?10:11);
                }
            }
            Dot(x-4,y+h+2,10);
        }
        void Fang()
        {
            int x=attack-2*hit,y=23+Round(Math.Sin(phase))-hit;
            Joint(x-12,y,-32,y+6,5,6,8);
            Joint(-32,y+6,-38,y+13,4,7,9);
            Ember(-38,y+12,15+Round(Math.Sin(phase)*3));
            for(int i=-1;i<=1;i+=2) {
                int hip=x+i*13;
                for(int s=-1;s<=1;s+=2) {
                    int foot=i*15+s*6+(i==1?attack:0);
                    Joint(hip,y,foot,7,5,6,s<0?7:8);
                    Plate(foot+1,5,6,4,6,7,9);
                    for(int j=0;j<3;j++) Stroke(foot+j*3,4,foot+j*3+1,2,0,11);
                }
            }
            Plate(x,y,24,13,6,7,8);
            Plate(x-13,y+1,11,10,6,7,9);
            for(int i=0;i<3;i++) Stroke(x-20+i*4,y+6,x-16+i*4,y+1,1,6);
            for(int i=-2;i<=2;i++) Ember(x+7+i*6,y+7,25-4*Math.Abs(i)+Round(Math.Sin(phase+i)*3));
            Plate(x+9,y+4,14,15,6,8,9);
            for(int i=-1;i<=1;i++) Joint(x+6+i*4,y+4,x+1+i*5,y-8,3,8,10);
            int a=x+19+attack,b=y+10+attack;
            for(int i=-1;i<=1;i+=2) {
                Joint(a+i*6,b+5,a+i*12,b+15,4,6,9);
                Stroke(a+i*11,b+14,a+i*13,b+19,1,11);
            }
            Plate(a,b,13,11,6,7,9);
            Plate(a+7,b-9-attack,9,4,6,7,8);
            Plate(a+10,b-4,9,5,6,9,10);
            Oval(a+16,b-2,3,2,1);
            for(int i=0;i<2;i++) {
                int u=a+6+i*7;
                Stroke(u,b-6,u-1,b-12,1,1);
                Stroke(u,b-6,u-1,b-11,0,11);
            }
            Stroke(a-6,b+5,a+3,b+1,2,1);
            Stroke(a-6,b+7,a+4,b+3,1,10);
            if(hit==0) { Oval(a,b+1,2,2,11); Dot(a+1,b+1,1); }
            if(attack>2) Ember(a+22,b-13,11+attack);
        }
        void Bolt(int x,int y,int u,int v)
        {
            int a=(x+u)/2,b=(y+v)/2;
            int bend=3+Round(2*Math.Sin(phase+x));
            for(int i=1;i>=0;i--) {
                int k=i==1?20:11;
                Stroke(x,y,a-bend,b,i,k); Stroke(a-bend,b,a+bend,b+2,i,k); Stroke(a+bend,b+2,u,v,i,k);
            }
        }
        void Sprite()
        {
            int x=attack-hit*2,y=32+Round(3*Math.Sin(phase))-hit;
            for(int s=-1;s<=1;s+=2) {
                for(int i=0;i<3;i++) {
                    int a=x+s*(36-i*6),b=y+23-i*13+Round(4*Math.Sin(phase+i));
                    Joint(x+s*6,y-4,a,b,4,18,20);
                    Stroke(a,b,a+s*4,b+6,1,21);
                    Stroke(x+s*10,y,a,b,0,22);
                    Jewel(a,b,4);
                }
                int hand=x+s*(24+attack),lift=y-11+attack+Round(Math.Sin(phase+s)*4);
                Bolt(x+s*10,y,hand,lift);
                Plate(hand,lift,7,7,18,20,21);
                Jewel(hand,lift,5);
                Bolt(hand,lift-5,hand+s*5,lift-14);
                if(attack>2) Bolt(hand,lift+6,hand+s*8,lift+25);
            }
            for(int i=0;i<3;i++) {
                int a=x+Round(4*Math.Sin(phase+i));
                Plate(a,y-24+i*6,4+i*3,4,18,19,21);
            }
            Plate(x,y,16,17,18,19,20);
            Oval(x,y,12,11,1);
            for(int s=-1;s<=1;s+=2) {
                Stroke(x+s*3,y+1,x+s*9,y+4,1,hit>0?23:11);
                if(hit==0) Dot(x+s*5,y,17);
            }
            Jewel(x,y-10,6);
            for(int i=-1;i<=1;i++) {
                int h=y+27-5*Math.Abs(i);
                Joint(x+i*8,y+10,x+i*14,h,3,9,10);
                Jewel(x+i*14,h,4);
            }
            Stroke(x-12,y+11,x+12,y+11,1,10);
            Jewel(x,y+12,5);
        }
        void Guard()
        {
            int x=attack-hit*2,y=26+Round(Math.Sin(phase))-hit;
            for(int s=-1;s<=1;s+=2) {
                int u=s*10+attack;
                Joint(x+s*6,y-5,u,7,6,12,13);
                Plate(u+1,5,8,5,2,3,4);
                Plate(u,12,6,5,12,14,16);
            }
            Plate(x,y,16,16,12,13,14);
            for(int j=-2;j<=2;j++) {
                int band=y+j*4;
                Stroke(x-10,band+2,x,band-1,1,12); Stroke(x,band-1,x+10,band+2,1,12);
                Stroke(x-10,band+3,x,band,0,15); Stroke(x,band,x+10,band+3,0,15);
            }
            for(int s=-1;s<=1;s+=2) Plate(x+s*15,y+6,10,8,2,3,5);
            int z=y+18+attack/2;
            for(int i=0;i<4;i++) Plate(x-i*5,z+11-i*i/2,6,4,12,14,15);
            Plate(x,z,13,12,2,3,4);
            Stroke(x,z+10,x,z+4,1,10);
            Stroke(x-9,z+1,x+11,z+1,3,1);
            if(hit==0) for(int s=-1;s<=1;s+=2) Stroke(x+2+s*3,z,x+2+s*7,z+1,0,15);
            for(int j=-2;j<=2;j++) Stroke(x+j*3,z-4,x+j*3,z-7,0,1);
            Jewel(x,z+6,4);
            int a=x-21,b=y-hit;
            Plate(a,b,15,18,2,10,11);
            Plate(a,b,13,16,12,13,14);
            for(int j=0;j<3;j++) {
                Stroke(a-9,b+j*5,a,b+j*5-5,1,15);
                Stroke(a,b+j*5-5,a+9,b+j*5,1,15);
            }
            Jewel(a,b,7);
            int hand=x+23,tip=hand+9+attack*3;
            Joint(x+14,y+6,hand,y,5,3,4);
            Joint(hand-6,y-20,tip,y+22-attack*2,2,9,10);
            Joint(tip-2,y+17-attack*2,tip+2,y+27-attack*2,4,13,15);
            Stroke(tip,y+22-attack*2,tip+5,y+33-attack*2,1,16);
            Plate(hand,y,6,5,2,3,5);
        }
        void Furnace()
        {
            int x=attack-2*hit,y=27+Round(Math.Sin(phase))-hit;
            for(int s=-1;s<=1;s+=2) {
                int u=s*19;
                Joint(x+s*11,y,u,9,8,2,3);
                Plate(u,8,12,8,1,2,3);
                for(int j=-2;j<=2;j++) {
                    Plate(u+j*4,7,3,4,1,3,4);
                    Dot(u+j*4,7,10);
                }
                Joint(x+s*10,y+7,x+s*18,y+23,5,2,3);
                Ember(x+s*18,y+23,17+Round(4*Math.Sin(phase+s)));
                Stroke(x+s*18-5,y+23,x+s*18+5,y+23,2,1);
                Stroke(x+s*18-5,y+24,x+s*18+5,y+24,1,8);
            }
            Plate(x,y+2,24,18,1,2,3);
            for(int i=-2;i<=2;i++) {
                int u=x+i*8;
                Stroke(u,y+9,u+4,y+15,2,1);
                Stroke(u,y+9,u+4,y+15,1,9);
            }
            Plate(x,y,15,15,6,8,10);
            Oval(x,y,11,11,1);
            for(int j=0;j<8;j++) {
                double angle=phase*.5+j*Math.PI/4;
                int u=x+Round(9*Math.Cos(angle)),v=y+Round(9*Math.Sin(angle));
                Stroke(u,v,u+Round(4*Math.Sin(angle)),v-Round(4*Math.Cos(angle)),1,8);
                Dot(u,v,11);
            }
            Oval(x,y,6,6,hit>0?6:9); Oval(x,y,4,4,11); Oval(x,y,2,2,17);
            Plate(x,y+20,12,8,2,3,4);
            Stroke(x-8,y+20,x+8,y+20,2,1);
            if(hit==0) Stroke(x+1,y+20,x+7,y+20,1,9);
            for(int s=-1;s<=1;s+=2) {
                int u=x+s*23,v=y+3+s*3;
                Plate(u,v,10,11,2,3,4);
                Joint(u,v,u+s*(12+attack),v,6,1,3);
                int edge=u+s*(12+attack);
                Plate(edge,v,5,8,1,7,9);
                Oval(edge,v,3,5,1);
                Oval(edge,v,2,3,10);
                if(s>0 && attack>2) {
                    Stroke(edge+2,v,edge+attack*2,v,3,8);
                    Stroke(edge+2,v,edge+attack*2+3,v,1,11);
                }
            }
        }
        public Run[] Compose(int id,int action,int frame)
        {
            phase=frame*Math.PI/4;
            int pulse=Round(Math.Sin(frame*Math.PI/7)*6);
            attack=action==1?pulse:0;
            hit=action==2?pulse/2:0;
            switch(id) {
                case 3: Crab(); break;
                case 4: Jelly(); break;
                case 5: Fang(); break;
                case 6: Sprite(); break;
                case 7: Guard(); break;
                case 8: Furnace(); break;
            }
            var runs=new List<Run>();
            for(int y=1;y<H;y++) for(int x=0;x<W;) {
                int first=x,k=pixels[y,x++];
                if(k==0) continue;
                while(x<W && pixels[y,x]==k) x++;
                runs.Add(new Run{x=first-56,y=y,w=x-first,color=k});
            }
            return runs.ToArray();
        }
    }
}
