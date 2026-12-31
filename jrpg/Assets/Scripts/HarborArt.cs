public sealed partial class Chronicle
{
    const string DockInk="#0A152E", DockSteel="#394D6D", DockEdge="#8BA7B8",
        DockBrass="#CF803D", DockGlint="#FFE09A", DockWood="#5B3841";

    void HarborBackdrop() {
        c.Image(RuinedPort?"Harbor":Land[TownEra],0,0,1280,720);
        // Keep the stone quay visible beneath the sprites. Ripples stay behind the rail.
        for(int i=0;i<56;i++) {
            int x=400+i*61%765, y=373+i*17%44;
            float wave=Sin(time*1.7f+i*4);
            c.Rect(x+(int)(wave*6),y,10+(int)(wave*7),2,
                i%4==0?"#FFF0AB90":"#67EDFF78");
        }
        for(int i=0;i<9;i++) {
            int x=80+i*140;
            if(i<8 && i!=1 && i!=6) {
                for(int j=0;j<14;j++) {
                    int y=392+j*(13-j)/4;
                    c.Rect(x+j*10,y,11,5,DockInk);
                    c.Rect(x+j*10,y,10,2,"#AF8962");
                }
            }
            if(i!=1 && i!=6) Mooring(x,425,i%2==0);
        }
        TowerArch();
        SupplyChest();
        SignalBell();
        // The lip of the landing is below the playable area.
        c.Rect(0,601,1280,20,DockInk);
        for(int i=0;i<16;i++) {
            int x=i*80;
            c.Rect(x,602,78,15,i%3==0?"#384660":"#303A53");
            c.Rect(x,602,78,3,DockEdge);
            c.Rect(x+6,609,4,4,DockInk);
            c.Rect(x+14,609,15+(i*17)%42,2,"#1E2844");
        }
        Mooring(39,618,true);
        Mooring(1241,618,true);
    }

    void Mooring(int x,int y,bool lit) {
        c.Shadow(x,y,24,9);
        c.Rect(x-11,y-43,22,44,DockInk);
        c.Rect(x-8,y-40,16,37,DockWood);
        c.Rect(x-7,y-38,4,34,"#AE6C4B");
        for(int i=0;i<2;i++) {
            c.Rect(x-13,y-39+i*26,26,9,DockInk);
            c.Rect(x-11,y-38+i*26,22,4,DockSteel);
            c.Rect(x-11,y-38+i*26,9,3,DockEdge);
        }
        if(!lit) return;
        int h=y-60;
        for(int j=0;j<5;j++) {
            int w=47-8*j;
            c.Rect(x-w,h-w*.8f,2*w,w*1.6f,"#FFB8420C");
        }
        c.Rect(x-8,h-25,16,8,DockInk);
        c.Rect(x-12,h-19,24,37,DockInk);
        c.Rect(x-16,h-17,32,4,DockBrass);
        c.Rect(x-9,h-11,18,22,"#F79438");
        c.Rect(x-7,h-8,14,16,Sin(time*5+x)>.4f?"#FFF8A4":"#FFD576");
        c.Rect(x-2,h-10,4,21,"#A8552C");
        c.Rect(x-13,h+11,26,4,DockBrass);
        c.Rect(x-12,h+11,11,2,DockGlint);
        if(y<500) for(int i=0;i<11;i++) {
            int w=10+i*3;
            c.Rect(x-w+(int)(5*Sin(i+time)),y+6+i*5,w*2,3,"#FFBF5425");
        }
    }

    void TowerArch() {
        const int x=240;
        c.Shadow(x,430,86,16);
        for(int i=0;i<9;i++) {
            int w=20+i*10-i*i/2;
            c.Rect(x-w,316+i*4,2*w,101-i*4,DockInk);
            c.Rect(x-w+5,319+i*4,2*w-10,8,DockSteel);
            c.Rect(x-w+6,319+i*4,6,4,DockEdge);
            c.Rect(x+w-12,319+i*4,6,4,DockEdge);
        }
        for(int i=0;i<2;i++) {
            int px=x+(i==0?-58:38);
            for(int j=0;j<5;j++) {
                int y=352+j*13;
                c.Rect(px,y,20,12,DockSteel);
                c.Rect(px,y,4,12,DockEdge);
                c.Rect(px,y,18,2,"#6382A2");
                c.Rect(px+15,y+2,5,10,"#24304D");
            }
            c.Rect(px-4,347,28,8,DockInk);
            c.Rect(px-4,347,28,3,DockBrass);
            c.Rect(px-4,411,28,6,DockEdge);
        }
        c.Rect(204,352,72,63,"#152C48");
        for(int i=0;i<5;i++) c.Rect(208+i*14,352,3,64,"#324968");
        c.Rect(237,352,6,65,DockInk);
        c.Rect(239,352,2,65,"#FAB853");
        c.Rect(216,361,48,3,DockBrass);
        c.Diamond(x,327,19,DockInk);
        c.Diamond(x,327,15,DockBrass);
        c.Diamond(x,327,12,"#203757");
        c.Line(x,327,x,319,3,DockGlint);
        c.Line(x,327,x+6,330,3,DockGlint);
        c.Diamond(x,327,3,White);
        c.Diamond(x,384,10,DockInk);
        c.Diamond(x,384,6,DockGlint);
        for(int i=0;i<3;i++) {
            int w=52+i*7;
            c.Rect(x-w,414+6*i,2*w,7,DockInk);
            c.Rect(x-w,414+6*i,2*w,4,DockSteel);
            c.Rect(x-w,414+6*i,w,2,DockEdge);
            c.Rect(x-14,414+6*i,28,3,"#F5A85199");
        }
    }

    void SupplyChest() {
        c.Shadow(620,427,48,14);
        int top=supplyTaken?368:380;
        c.Rect(585,top,70,50,DockInk);
        c.Rect(588,top+3,64,21,DockWood);
        c.Rect(588,top+4,64,4,DockGlint);
        c.Rect(588,top+9,64,5,"#C06737");
        if(supplyTaken) c.Rect(590,top+10,60,20,"#241A2E");
        c.Rect(585,400,70,29,DockInk);
        c.Rect(588,403,64,22,"#843738");
        c.Rect(588,414,64,3,DockWood);
        c.Rect(588,403,64,3,DockBrass);
        for(int i=0;i<2;i++) {
            int x=594+i*44;
            c.Rect(x,top+3,8,22,DockBrass);
            c.Rect(x,top+3,4,13,DockGlint);
            c.Rect(x,403,8,22,DockBrass);
            c.Rect(x+2,408,4,4,DockWood);
        }
        if(!supplyTaken) {
            c.Rect(611,395,18,18,DockInk);
            c.Rect(614,398,12,12,DockGlint);
            c.Rect(618,402,4,6,DockWood);
            c.Diamond(642,375+(int)(4*Sin(time*3)),4,White);
        }
    }

    void SignalBell() {
        c.Shadow(1040,427,58,12);
        for(int i=0;i<2;i++) {
            int x=997+i*68;
            c.Rect(x,337,18,91,DockInk);
            c.Rect(x+3,340,12,83,DockWood);
            c.Rect(x+4,340,3,83,"#B67555");
            for(int j=0;j<2;j++) {
                c.Rect(x-3,350+j*62,24,10,DockInk);
                c.Rect(x-1,351+j*62,20,4,DockBrass);
            }
        }
        c.Rect(987,329,106,15,DockInk);
        c.Rect(989,330,102,6,"#A96643");
        c.Rect(992,330,96,2,DockGlint);
        c.Rect(1035,343,10,56,DockInk);
        c.Rect(1038,343,4,56,DockBrass);
        c.Diamond(1040,398,7,DockGlint);
        for(int i=0;i<10;i++) {
            int w=i==0?9:i<3?13+i:16+(i-3)*(i-3)/5;
            c.Rect(1040-w-3,351+i*4,w*2+6,7,DockInk);
            c.Rect(1040-w,352+i*4,w*2,4,"#AB5332");
            c.Rect(1040-w,352+i*4,w+5,4,"#EE9D3C");
            c.Rect(1043-w,352+i*4,5,4,DockGlint);
        }
        c.Rect(1012,387,56,8,DockInk);
        c.Rect(1014,388,52,4,DockGlint);
        c.Rect(1017,370,46,4,DockBrass);
        c.Diamond(1040,372,7,DockInk);
        c.Diamond(1040,372,4,"#71FFEB");
        float pulse=(time*.8f)%1;
        if(pulse<.7f) c.Ring(1040,372,27+pulse*44,1,"#FFE7A668",2);
    }
}
