public sealed partial class Chronicle
{
    const string Beam="#362334",Oak="#734137",Sill="#C88249",Ivory="#FFE3AC",Slate="#303D5B";
    static readonly string[] RoofTile={"#9E4041","#247478","#51658D"};
    static readonly string[] RoofLight={"#EE8151","#60B5A5","#9CADC0"};
    static readonly string[] Glass={"#FFA957","#78D8E2","#FC7777","#9DDD8C","#B69DEF"};

    void TownBackdrop(int room) {
        int border=room==1?45:0;
        c.Image(RuinedPort?"Harbor":Land[TownEra],-border-Pan*.16f,0,1280+2*border,720);
        if(room==1) {
            for(int i=0;i<4;i++) Mooring(40+i*400-Pan,428,true);
        } else if(room==5) GateWorks();
        else TownInterior(room);
        if(RuinedPort) c.Rect(0,0,1280,720,"#152C5C26");
        else if(TownEra==1) c.Rect(0,0,1280,720,"#7320BD19");
        else if(TownEra==4) c.Rect(0,0,1280,720,"#19425826");
        for(int k=0;k<2;k++) Mooring(50+1180*k-Pan,613,true);
    }

    void Timber(int x,int top,int width,int height) {
        c.Rect(x,top,width,height,Beam);
        c.Rect(x+3,top+2,width-7,height-4,Oak);
        if(width>height) c.Rect(x+3,top+2,width-7,3,Sill);
        else c.Rect(x+3,top+2,3,height-4,Sill);
    }

    // World coordinates use the facade as the unit plane; positive Z goes inland.
    struct StreetPoint {
        public float x,y;
        public StreetPoint(float x,float y) { this.x=x; this.y=y; }
    }
    StreetPoint StreetProject(float x,float y,float z) {
        float eye=640, scale=900/(900+z);
        return new StreetPoint(eye+(x-eye)*scale,95+(y-95)*scale);
    }
    static void StreetEdge(StreetPoint a,StreetPoint b,float y,ref float left,ref float right) {
        if((a.y>y)==(b.y>y)) return;
        float x=a.x+(b.x-a.x)*(y-a.y)/(b.y-a.y);
        if(x<left) left=x;
        if(x>right) right=x;
    }
    // Sample convex faces every two screen rows for a consistent pixel edge on both hosts.
    void StreetFace(StreetPoint a,StreetPoint b,StreetPoint d,StreetPoint e,string color) {
        float low=System.Math.Min(System.Math.Min(a.y,b.y),System.Math.Min(d.y,e.y));
        float high=System.Math.Max(System.Math.Max(a.y,b.y),System.Math.Max(d.y,e.y));
        for(int y=(int)low&~1;y<high;y+=2) {
            float left=float.MaxValue,right=float.MinValue;
            StreetEdge(a,b,y+1,ref left,ref right);
            StreetEdge(b,d,y+1,ref left,ref right);
            StreetEdge(d,e,y+1,ref left,ref right);
            StreetEdge(e,a,y+1,ref left,ref right);
            if(left<right) c.Rect((int)left,y,(int)right-(int)left+1,2,color);
        }
    }
    void StreetBeam(StreetPoint a,StreetPoint b,float width,string color) {
        c.Line(a.x,a.y,b.x,b.y,width,color);
    }
    void DrawStreetHouses() {
        // Project the roof corners onto the paving along a single evening sun direction.
        for(int i=0;i<3;i++) {
            int x=DockX[i]-Pan;
            int h=430-(i==0?175:i==1?204:158);
            StreetPoint ShadowCorner(int dx,int z) {
                return StreetProject(x+dx+h*.25f,430,z-h*.34f);
            }
            StreetFace(StreetProject(x-150,430,0),StreetProject(x+150,430,144),
                ShadowCorner(150,144),ShadowCorner(150,0),"#09143372");
            StreetFace(StreetProject(x-150,430,0),ShadowCorner(150,0),
                ShadowCorner(-150,0),ShadowCorner(-150,0),"#09143372");
            c.Shadow(x,425,174,30);
        }
        TownHouse(240-Pan,0,175);
        TownHouse(1040-Pan,2,158);
        TownHouse(620-Pan,1,204);
    }
    void TownHouse(int x,int kind,int top) {
        int side=640>x+150?1:640<x-150?-1:0;
        int edge=x+side*150, eave=top+86;
        StreetPoint Wall(int y,int z) { return StreetProject(edge,y,z); }
        if(side!=0) {
            StreetFace(Wall(eave,0),Wall(eave,144),Wall(422,144),Wall(422,0),
                side==1?"#724951":"#B68462");
            StreetFace(Wall(eave,0),Wall(eave,144),Wall(eave+26,144),Wall(eave+26,0),"#311B395F");
            for(int j=0;j<3;j++) {
                int z=144-j*48;
                StreetBeam(Wall(eave,z),Wall(421,z),7,Beam);
                StreetBeam(Wall(eave,z),Wall(421,z),2,Oak);
                if(System.Math.Abs(640-edge)<180) continue;
                StreetFace(Wall(315,z-39),Wall(315,z-9),Wall(366,z-9),Wall(366,z-39),Beam);
                StreetFace(Wall(320,z-34),Wall(320,z-14),Wall(360,z-14),Wall(360,z-34),Glass[kind]);
                StreetBeam(Wall(342,z-36),Wall(342,z-12),3,Beam);
            }
            StreetBeam(Wall(406,0),Wall(406,144),10,Beam);
            StreetBeam(Wall(417,0),Wall(417,144),9,Slate);
        }
        c.Rect(x-150,top+40,300,379-top,DockInk);
        c.Rect(x-145,top+50,290,359-top,kind==1?"#C99462":"#CFAD88");
        c.Rect(x+70,top+50,74,359-top,"#401D4050");
        for(int i=0;i<4;i++) Timber(x-147+i*93,top+42,16,371-top);
        Timber(x-154,top+75,308,19);
        Timber(x-153,390,306,20);
        for(int k=0;k<2;k++) {
            int px=x-94+188*k;
            TownPane(px,311,52,64);
            Timber(px-36,375,72,13);
            for(int j=0;j<6;j++) c.Rect(px-29+j*10,365+j%3*2,8,7,j%2==0?"#46786C":"#7FA551");
            for(int j=0;j<4;j++) c.Rect(px-24+j*14,361+j%2*3,6,6,j%2==0?Ivory:"#FB7460");
        }
        // Both hips connect the front eaves and the rear eaves to a shared ridge.
        for(int s=-1;s<=1;s+=2) {
            var a=StreetProject(x+s*176,eave,0);
            var b=StreetProject(x+s*176,eave,144);
            var ridge=StreetProject(x+s*102,top-12,72);
            StreetFace(a,b,ridge,ridge,s==1?"#352C4B":RoofTile[kind]);
            StreetBeam(a,b,9,Beam);
            StreetBeam(a,b,3,Oak);
            for(int j=1;j<11;j++) {
                float t=j/11f, u=x+s*(102+74*t), v=top-12+98*t;
                StreetBeam(StreetProject(u,v,72-72*t),StreetProject(u,v,72+72*t),
                    2,s==1?"#625372":RoofLight[kind]);
            }
        }
        var chimney=StreetProject(x+103,top-38,100);
        int cx=(int)chimney.x,cy=(int)chimney.y;
        c.Rect(cx-17,cy,34,93,Beam);
        c.Rect(cx-13,cy+4,26,85,"#864546");
        Timber(cx-23,cy,46,13);
        for(int i=0;i<11;i++) {
            StreetPoint Tile(int row,int s) {
                float t=row/11f;
                return StreetProject(x+s*(102+74*t),top-12+98*t,72-72*t);
            }
            var l=Tile(i,-1); var r=Tile(i,1);
            var bl=Tile(i+1,-1); var br=Tile(i+1,1);
            StreetFace(l,r,br,bl,RoofTile[kind]);
            StreetBeam(l,r,3,DockInk);
            c.Rect(l.x,l.y+1,r.x-l.x,2,RoofLight[kind]);
            float step=(r.x-l.x)/(9+i*.6f);
            for(float j=l.x+5+i%2*12;j<r.x-5;j+=step) {
                c.Rect(j,l.y+3,4,bl.y-l.y-3,"#251C3957");
                c.Rect(j+4,l.y+3,3,bl.y-l.y-4,"#FFEDB130");
            }
            StreetBeam(l,bl,4,DockInk);
            StreetBeam(r,br,4,DockInk);
        }
        Timber(x-177,top+84,354,14);
        c.Rect(x-39,306,78,104,DockInk);
        for(int i=0;i<6;i++) c.Rect(x-35+i*12,312,10,96,i%2==0?Oak:"#8A4F3D");
        c.Diamond(x,336,17,DockBrass); c.Diamond(x,336,12,Glass[kind]);
        c.Rect(x-28,369,9,9,Ivory);
        Timber(x-59,409,118,10);
        Timber(x-66,419,132,9);
        for(int i=0;i<10;i++) {
            int px=x-80+i*16;
            c.Rect(px,279,16,27,i%2==0?RoofTile[kind]:Ivory);
            c.Rect(px,279,16,6,"#261C3C55");
            c.Rect(px+2,305,12,6,i%2==0?RoofLight[kind]:"#DCA471");
        }
        c.Rect(x-150,408,82,14,Slate);
        c.Rect(x+68,408,82,14,Slate);
    }

    void TownPane(int x,int y,int w,int h) {
        int l=x-w/2;
        c.Rect(l-5,y-5,w+10,h+10,DockInk);
        c.Rect(l,y,w,h,RuinedPort?"#A8503D":"#528B9A");
        c.Rect(l+3,y+3,w-6,h-6,RuinedPort?"#FFB35F":"#F6D79B");
        c.Rect(l+3,y+3,w-6,h/3,RuinedPort?"#FA7949":"#91CED3");
        for(int i=0;i<4;i++) c.Rect(l+5+i*5,y+h/3-i*5,8,5,"#FFF6C399");
        c.Rect(x-3,y,6,h,Beam);
        c.Rect(l,y+h/2,w,5,Beam);
    }

    void TownInterior(int room) {
        bool clock=room==6;
        c.Rect(0,0,1280,720,clock?DockInk:Beam);
        for(int j=0;j<15;j++)
            for(int i=0;i<13;i++) {
                int x=i*110-j%2*55,y=j*28;
                c.Rect(x,y,108,26,clock?Slate:(i+j)%3==0?"#885342":"#734539");
                c.Rect(x,y,108,4,"#FFD7A023");
                c.Rect(x+((i*17+j*9)%51),y+11,32,3,"#211A3026");
            }
        for(int j=0;j<14;j++) {
            int y=420+j*22;
            c.Rect(0,y,1280,20,clock?"#394161":j%2==0?Oak:"#673C36");
            c.Rect(0,y,1280,3,"#FDDCA634");
            for(int i=0;i<7;i++) {
                int x=i*206+(j*83)%206;
                c.Rect(x,y,4,20,Beam);
                c.Rect(x+8,y+6,4,4,"#F5C28660");
                c.Rect(x-68,y+10,51,2,"#1B1C383F");
            }
        }
        // Woven runner with a hand-set brass border.
        string rug=room==2?"#8B3640":room==3?"#265768":room==4?"#665067":"#283762";
        for(int i=0;i<18;i++) {
            int w=128+6*i,y=419+12*i;
            c.Rect(620-w,y,w*2,12,rug);
            for(int side=-1;side<=1;side+=2) {
                c.Rect(618+side*(w-6),y,5,12,Sill);
                c.Rect(618+side*(w-22),y,4,12,"#EDA66391");
                c.Diamond(620+side*(w-14),y+6,4,Ivory);
            }
        }
        Timber(0,390,1280,28);
        Timber(0,102,1280,26);
        for(int i=0;i<4;i++) {
            int x=31+i*400;
            Timber(x-16,0,34,419);
            for(int j=0;j<3;j++) Timber(x-23,113+j*132,48,17);
            Mooring(x,312,true);
        }
        for(int i=0;i<3;i++) {
            int x=i==0?240:i==1?620:1040;
            TownPane(x,153,130,129);
            Timber(x-80,284,160,16);
            c.Rect(x-59,300,118,85,"#FFD68111");
        }
        if(clock) {
            Clockwork(240,335,67,1);
            Clockwork(1040,335,67,-1);
            Clockwork(620,175,105,1);
            c.Line(620,175,601,110,6,Ivory);
            c.Line(620,175,672,183,7,Ivory);
            c.Diamond(620,175,10,DockBrass);
        } else {
            if(room==2) {
                Timber(136,356,213,55);
                Timber(136,318,18,96);
                c.Rect(154,343,190,37,Ivory);
                c.Rect(163,334,62,20,White);
                c.Rect(226,340,118,54,"#AA3C48");
                c.Rect(234,340,7,54,DockGlint);
                c.Rect(253,340,3,54,Sill);
                Timber(951,371,24,45);
                Timber(1101,371,24,45);
                Timber(936,353,208,25);
                c.Rect(1013,338,45,14,Sill);
                c.Diamond(1055,335,10,DockGlint);
                c.Rect(1055,334,3,3,DockInk);
                c.Rect(1063,335,7,4,Sill);
                for(int i=0;i<5;i++) {
                    c.Rect(1032-i*4,334-i*5,15,7,DockGlint);
                    c.Rect(1012-i*5,339-i*2,7,7,Sill);
                    c.Rect(1012-i*5,339+i*2,7,7,Sill);
                }
            } else if(room==3) {
                TownShelf(240,1);
                TownShelf(1040,2);
            } else {
                TownShelf(240,0);
                Hearth(1040);
            }
            Timber(483,386,274,32);
            Timber(468,374,304,17);
            c.Rect(506,362,46,12,Ivory);
            c.Rect(511,365,33,3,Oak);
        }
        c.Rect(0,0,1280,90,"#090E267B");
        for(int i=0;i<4;i++) c.Rect(0,420+i*7,1280,7,"#060C2829");
    }

    void TownShelf(int x,int type) {
        c.Rect(x-93,304,186,111,DockInk);
        for(int s=-1;s<=1;s+=2) Timber(x+s*96-7,299,14,116);
        Timber(x-106,296,212,12);
        Timber(x-106,398,212,17);
        if(type==2) {
            for(int i=-1;i<=1;i++) {
                int px=x+i*51;
                c.Rect(px-5,316,10,56,DockEdge);
                c.Rect(px-4,316,4,56,Ivory);
                c.Rect(px-15,371,30,6,DockBrass);
                c.Rect(px-4,377,8,15,Oak);
                c.Diamond(px,392,5,DockGlint);
            }
            return;
        }
        Timber(x-96,348,192,10);
        for(int i=0;i<8;i++) for(int row=0;row<2;row++) {
            int px=x-77+22*i,y=348+row*50,h=21+(i*11+row*7)%17;
            if(type==0) {
                c.Rect(px-9,y-h,18,h,RoofTile[(i+row)%3]);
                c.Rect(px-9,y-h+4,18,3,Sill);
                c.Rect(px-6,y-h+3,3,h-4,"#FFFFCC3D");
            } else {
                c.Rect(px-4,y-28,8,14,Ivory);
                c.Diamond(px,y-11,10,Glass[(i+row)%5]);
                c.Rect(px-4,y-14,4,4,White);
            }
        }
    }

    void Hearth(int x) {
        c.Rect(x-95,314,190,102,DockInk);
        Timber(x-108,299,216,20);
        for(int i=0;i<6;i++) for(int s=-1;s<=1;s+=2)
            c.Rect(x+s*78-16,320+i*16,33,14,Slate);
        for(int j=0;j<5;j++) {
            int px=x-40+j*20,h=19+(int)(10*Sin(time*7+j))+15;
            c.Rect(px-10,400-h,21,h,"#D9532D");
            c.Diamond(px,400-h,10,"#D9532D");
            c.Rect(px-7,405-h,14,h,"#F69E42");
            c.Rect(px-4,410-h/2,8,h/2,Ivory);
        }
    }

    void Clockwork(int x,int y,int radius,int direction) {
        c.Ring(x,y,radius-6,1,DockInk,24);
        c.Ring(x,y,radius-5,1,DockBrass,12);
        c.Ring(x,y,radius-9,1,DockGlint,3);
        for(int i=0;i<24;i++) {
            float a=i*.2617994f+time*.09f*direction;
            float dx=Cos(a),dy=Sin(a);
            c.Rect(x+dx*radius-6,y+dy*radius-6,12,12,DockBrass);
            if(i%4==0) {
                c.Line(x,y,x+dx*(radius-10),y+dy*(radius-10),9,DockBrass);
                c.Line(x,y,x+dx*(radius-10),y+dy*(radius-10),3,DockGlint);
            }
        }
        c.Diamond(x,y,17,DockInk);
        c.Diamond(x,y,11,DockGlint);
    }

    void GateWorks() {
        c.Rect(0,350,1280,77,"#164C67");
        for(int i=0;i<22;i++) {
            int x=409+i*21;
            c.Rect(x,117,16,276,DockInk);
            c.Rect(x,117,5,276,DockEdge);
            int h=22+(int)(9*Sin(time*4+i));
            c.Rect(x,407-h,21,h,"#6CA6AF");
            c.Rect(x,406-h,21,7,"#BEE4D7");
        }
        for(int i=0;i<2;i++) {
            int x=341+i*539;
            c.Rect(x,93,75,327,DockInk);
            for(int j=0;j<12;j++) {
                c.Rect(x+4,98+j*26,67,24,Slate);
                c.Rect(x+4,98+j*26,64,4,DockEdge);
            }
            Timber(x-18,94,111,23);
            Mooring(x+37,220,true);
        }
        Timber(326,136,657,28);
        Timber(335,289,646,23);
        for(int i=0;i<46;i++) c.Rect((i*191)%1260,405+(int)(6*Sin(time*3+i)),16,3,"#EDFFEEB0");
        Timber(228,331,24,93);
        Clockwork(240,343,66,1);
        Timber(968,349,144,75);
        c.Rect(978,354,124,51,Slate);
        for(int i=0;i<3;i++) {
            int x=997+42*i;
            c.Line(x,385,x+8,329,6,DockInk);
            c.Diamond(x+8,329,9,Glass[i]);
        }
        c.Rect(1015,378,52,20,DockGlint);
        c.Rect(1021,384,32,4,Oak);
        c.Rect(1021,390,19,3,Oak);
    }
}
