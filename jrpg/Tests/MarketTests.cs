using System;
using System.IO;

public sealed partial class Chronicle
{
    sealed class StoreCanvas : ArtCanvas
    {
        public override void Text(string t,float x,float y,float w,float h,int size,string color,int align,bool bold,bool serif) {}
        public override void Rect(float x,float y,float w,float h,string color) {}
        public override void Line(float x,float y,float a,float b,float width,string color) {}
        public override void Image(string name,float x,float y,float w,float h) {}
    }

    static void Assert(bool condition,string message) {
        if(!condition) throw new Exception(message);
    }
    static void Main() {
        string file=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".sav");
        try { new Chronicle(file,k=>{}).MarketChecks(); }
        finally { if(File.Exists(file)) File.Delete(file); }
    }
    void MarketChecks() {
        var canvas=new StoreCanvas();
        Assert(!Trade(0,false),"outside market");
        OpenMarket();
        int start=gold;
        Draw(canvas); Click(750,214);
        Assert(bag.Count(0)==1 && gold==start-12,"buy");
        Draw(canvas); Click(920,214);
        Assert(bag.Count(0)==0 && gold==start-6 && !Trade(0,true),"sell");
        int prior=gold;
        bag.Add(1,99);
        Assert(!Trade(1,false) && gold==prior,"full bag");
        gold=GoldLimit;
        Assert(!Trade(1,true) && bag.Count(1)==99,"wallet limit");
        gold=0;
        Assert(!Trade(3,false) && !Trade(-1,false) && !Trade(7,true),"insufficient or invalid");
        gold=500;
        for(int i=0;i<4;i++) {
            Assert(!cast[0].Equip(i,Hero.MarketKey),"unowned");
            Assert(Trade(i+3,false) && !Trade(i+3,false),"personal purchase");
            WearMarket(i);
            Assert(!Trade(i+3,true) && cast[0].GearAt(i)==Hero.MarketKey,"worn");
        }
        Assert(cast[0].Equip(4,Hero.MarketKey) && cast[0].GearAt(3)==0 && !Trade(6,true),"second accessory");
        Draw(canvas); Click(452,372);
        Assert(shopper==1 && !Trade(6,true) && Trade(6,false),"separate ownership");
        var saved=new Chronicle(path,k=>{});
        saved.Load();
        Assert(saved.view!=View.Title && saved.MarketData()==MarketData() &&
            saved.cast[0].GearData==cast[0].GearData && saved.bag.Count(1)==99,"reload");
        shopper=0;
        WearMarket(3);
        Assert(Trade(6,true) && !cast[0].OwnsMarket(3) && cast[1].OwnsMarket(3),"unequip and sell");
        string before=MarketData();
        foreach(string invalid in new[]{"-1,0,0,0,0,0,0,0,0","1,16,0,0,0,0,0,0,0","0,1"}) {
            try { LoadMarket(invalid); throw new Exception("invalid balance or mask"); }
            catch(FormatException) { Assert(MarketData()==before,"atomic validation"); }
        }
        Key("back");
        Assert(view==View.Harbor,"leave");
        Console.WriteLine("PASS market UI, trade limits, personal equipment, save and invalid data");
    }
}
