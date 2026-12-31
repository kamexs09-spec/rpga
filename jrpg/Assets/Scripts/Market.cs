using System;
using System.Linq;

public sealed partial class Chronicle
{
    const int GoldLimit=999999;
    static readonly int[] MarketPrices={12,18,44,76,68,48,54};
    int shopper;

    string MarketData() {
        return gold+","+string.Join(",",cast.Select(h=>h.MarketMask));
    }

    void LoadMarket(string row) {
        var values=Numbers(row);
        if(values.Length!=cast.Length+1 || (uint)values[0]>GoldLimit ||
           values.Skip(1).Any(mask=>(uint)mask>15)) throw new FormatException();
        gold=values[0];
        for(int i=0;i<cast.Length;i++) cast[i].RestoreMarket(values[i+1]);
    }

    void OpenMarket() {
        shopper=line[0];
        Switch(View.Market);
    }

    bool Trade(int product,bool sell) {
        if(view!=View.Market || (uint)product>=MarketPrices.Length || (uint)shopper>=recruit) return false;
        int price=MarketPrices[product];
        int balance=gold+(sell?price/2:-price);
        if(balance<0 || balance>GoldLimit) {
            Say(balance<0?"소지금이 부족합니다.":"소지금 한도에 도달했습니다."); return false;
        }
        var hero=cast[shopper];
        int slot=product-Inventory.Names.Length;
        string item;
        if(slot<0) {
            if(!(sell?bag.RemoveOne(product):bag.Add(product,1))) {
                Say(sell?"판매할 물건이 없습니다.":"한 종류당 99개까지 소지할 수 있습니다."); return false;
            }
            item=Inventory.Names[product];
        } else {
            if(!hero.TradeGear(slot,sell)) {
                Say(!sell?"이미 보유한 장비입니다.":hero.WornMarket(slot)>=0?
                    "장비를 먼저 해제하세요.":"판매할 장비가 없습니다.");
                return false;
            }
            item=hero.Name+"  ·  "+hero.GearName(slot,Hero.MarketKey);
        }
        gold=balance;
        Say(item+(sell?" 판매   +"+price/2:" 구매   −"+price)+" G");
        Save();
        return true;
    }

    void WearMarket(int slot) {
        var hero=cast[shopper];
        int worn=hero.WornMarket(slot);
        if(worn<0 && slot==3 && hero.GearAt(3)!=0 && hero.GearAt(4)==0) slot=4;
        if(!hero.Equip(worn<0?slot:worn,worn<0?Hero.MarketKey:0)) return;
        Say(hero.Name+"  ·  "+hero.GearName(slot,Hero.MarketKey)+(worn<0?" 장착":" 해제"));
        Save();
    }

    void DrawMarket() {
        c.Image("Harbor",0,0,1280,720);
        c.Rect(0,0,1280,720,"#040D24AC");
        Panel(38,22,739,70);
        c.Text("미렌항   /   물결 상점",64,24,411,65,24,Gold,0,true,true);
        c.Text("소지금     "+gold+" G",481,24,266,65,21,Mint,2,true);
        Button("상점 나가기",1030,24,208,46,()=>Switch(View.Harbor),false,17);
        Panel(38,144,1200,536);
        var hero=cast[shopper];
        c.Text("공용 소모품",64,157,322,35,19,Gold,0,true);
        c.Text("보유",624,157,78,35,16,Mist,1);
        c.Text("구매",726,157,143,35,16,Mist,1);
        c.Text("판매",883,157,143,35,16,Mist,1);
        c.Text("개인 장비",64,350,172,50,19,Gold,0,true);
        Button("‹",244,356,48,38,()=>shopper=(shopper+recruit-1)%recruit,false,21);
        Center(hero.Name,300,352,127,47,20,White);
        Button("›",435,356,48,38,()=>shopper=(shopper+1)%recruit,false,21);
        c.Text("동료별로 한 종류당 1개 보유   ·   착용한 장비는 해제 후 판매",505,351,697,50,15,Mist,2);
        for(int i=0;i<MarketPrices.Length;i++) {
            int product=i, slot=i-Inventory.Names.Length;
            int y=slot<0?196+i*50:407+slot*50;
            int count=slot<0?bag.Count(i):hero.OwnsMarket(slot)?1:0;
            int price=MarketPrices[i];
            string label=slot<0?Inventory.Names[i]:hero.GearName(slot,Hero.MarketKey);
            string detail=slot<0?Inventory.Descriptions[i]:Hero.GearTag(slot,Hero.MarketKey)+"   "+BonusText(hero.GearStats(slot,Hero.MarketKey));
            c.Rect(58,y,1158,44,i%2==0?"#16364CCC":"#0F293FCC");
            c.Text(label,79,y,158,44,17,White,0,true);
            c.Text(detail,240,y,377,44,15,Mist);
            c.Text(count.ToString(),624,y,78,44,17,count>0?Mint:Mist,1,true);
            Button(price+" G",726,y+2,143,40,()=>Trade(product,false),gold>=price && count<(slot<0?99:1),16);
            bool worn=slot>=0 && hero.WornMarket(slot)>=0;
            Button(price/2+" G",883,y+2,143,40,()=>Trade(product,true),count>0 && !worn,16);
            if(slot>=0 && count>0)
                Button(worn?"해제":"장착",1040,y+2,159,40,()=>WearMarket(slot),!worn,16);
        }
        c.Text("구매와 판매는 한 번에 1개씩 진행합니다.   ·   상점 장비는 승선부에서도 교체할 수 있습니다.",66,615,1135,44,16,Mist);
    }
}
