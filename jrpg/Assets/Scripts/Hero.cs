using System;
using System.Collections.Generic;

[Serializable]
public sealed class Hero
{
    // Save files use these indices, independent of dictionary iteration order.
    static readonly string[] JobKeys =
    {
        "novice", "knight", "mage", "healer", "thief", "spellblade", "paladin", "illusionist"
    };

    static readonly JobStats[] Base =
    {
        Build(112, 24, 24, 12,  7, 16),
        Build( 82, 42, 14, 26,  3, 15),
        Build( 93, 36, 16, 23,  5, 14),
        Build(107, 28, 23, 14,  6, 13),
        Build(132, 21, 22, 12, 11,  8),
        Build( 93, 31, 22, 18,  4, 19),
        Build( 90, 39, 15, 24,  4, 17),
        Build( 99, 36, 18, 21,  6, 11)
    };

    static JobStats Build(int hp, int mp, int atk, int mag, int def, int spd)
    {
        return new JobStats { Hp = hp, Mp = mp, Atk = atk, Mag = mag, Def = def, Spd = spd };
    }

    public int Id, Hp, Mp;
    public string Name, JobId, Talent, TalentDesc, Relic;
    public const int MaxLevel=99;
    public int Experience { get; private set; }
    public int Level { get; private set; } = 1;
    // Total XP for level L. Costs start at 40 XP and grow by 20 per level.
    static int LevelCost(int level) { return 10*(level-1)*(level+2); }
    public int NextExperience { get { return LevelCost(Math.Min(Level+1,MaxLevel)); } }
    public void GainExperience(int amount) {
        if(amount<=0) return;
        Experience+=Math.Min(amount,LevelCost(MaxLevel)-Experience);
        while(Level<MaxLevel && Experience>=NextExperience) Level++;
    }
    public void RestoreGrowth(int experience,int rareMask) {
        if(experience<0 || experience>LevelCost(MaxLevel) || (uint)rareMask>15)
            throw new FormatException();
        Level=1;
        Experience=0;
        GainExperience(experience);
        RareMask=rareMask;
    }

    // Stable save keys: 0 empty, 1/2 standard gear, 3 personal relic, 4 market, 5 rare.
    public const int RelicKey = 3, MarketKey = 4, RareKey=5;
    public int RareMask { get; private set; }
    public bool OwnsRare(int slot) {
        return (uint)slot<5 && (RareMask & (1<<Math.Min(slot,3)))!=0;
    }
    public bool GrantRare(int slot) {
        if((uint)slot>=5 || OwnsRare(slot)) return false;
        RareMask|=1<<Math.Min(slot,3);
        return true;
    }
    static readonly string[] RareNames={"뇌광 무기","뇌운 갑옷","은별 투구","핏빛 산호"};
    static readonly JobStats[] RareStats={
        Build(0,0,6,5,0,0),Build(15,0,0,0,4,0),
        Build(0,9,0,2,2,0),Build(10,0,0,0,0,2)
    };
    static readonly string[] Grades={"","일반","일반","전설","고급","희귀"};
    static readonly int[] Elements={0,0,1,0,2,3};
    static readonly string[] ElementNames={"무","불","물","번개"};
    public int WeaponElement { get { return Elements[gear[0]]; } }
    public int WardElement { get { return Elements[gear[1]]; } }
    public int LifeSteal { get { return gear[3]==RareKey || gear[4]==RareKey ? 10 : 0; } }
    public static string GearTag(int slot,int key) {
        if(key==0) return "";
        string tag=Grades[key];
        if(slot<=1 && Elements[key]!=0)
            tag+=" · "+ElementNames[Elements[key]]+(slot==0?" 공격":" 저항");
        if(slot>=3 && key==RareKey) tag+=" · 흡혈 10%";
        return tag;
    }
    public int MarketMask { get; private set; }
    static readonly string[] MarketNames={"파도강 무기","닻비늘 갑옷","등대 투구","물결 귀걸이"};
    static readonly JobStats[] MarketStats={
        Build(0,0,5,3,0,0),Build(12,0,0,0,3,0),
        Build(0,7,0,0,2,0),Build(9,0,0,0,0,3)
    };
    public void RestoreMarket(int mask) {
        if((uint)mask>15) throw new FormatException();
        MarketMask=mask;
    }
    public bool OwnsMarket(int slot) {
        return (uint)slot<5 && (MarketMask & (1<<Math.Min(slot,3)))!=0;
    }
    public int WornMarket(int slot) {
        if(!OwnsMarket(slot)) return -1;
        if(slot>=3) return Array.IndexOf(gear,MarketKey,3);
        return gear[slot]==MarketKey?slot:-1;
    }
    public bool TradeGear(int slot,bool sell) {
        if((uint)slot>=4 || OwnsMarket(slot)!=sell || WornMarket(slot)>=0) return false;
        MarketMask ^= 1<<slot;
        return true;
    }
    readonly int[] gear = new int[5];
    public bool OwnsRelic { get; private set; }
    static readonly int[] RelicSlots = {0,3,0,0,1,3,0,3};
    static readonly string[,] GearNames = {
        {"강철 무기","마력 무기"}, {"사슬 갑옷","가죽 갑옷"},
        {"철 투구","마도 모자"}, {"생명의 반지","바람의 목걸이"}
    };
    static readonly JobStats[,] Bonuses = {
        {Build(0,0,3,0,0,0),Build(0,0,0,3,0,0)},
        {Build(0,0,0,0,2,0),Build(10,0,0,0,0,0)},
        {Build(0,0,0,0,1,0),Build(0,5,0,0,0,0)},
        {Build(7,0,0,0,0,0),Build(0,0,0,0,0,2)}
    };
    static readonly JobStats RelicBonus = Build(18,8,7,7,3,3);
    public int GearAt(int slot) { return gear[slot]; }
    public string GearName(int slot, int key)
    {
        if (key == 0) return "미착용";
        if (key == RareKey) return RareNames[Math.Min(slot,3)];
        if (key == MarketKey) return MarketNames[Math.Min(slot,3)];
        return key == RelicKey ? Relic : GearNames[Math.Min(slot,3),key-1];
    }
    public JobStats GearStats(int slot, int key)
    {
        if (key == 0) return new JobStats();
        if (key == RareKey) return RareStats[Math.Min(slot,3)];
        if (key == MarketKey) return MarketStats[Math.Min(slot,3)];
        return key == RelicKey ? RelicBonus : Bonuses[Math.Min(slot,3),key-1];
    }
    public bool Accepts(int slot, int key)
    {
        return slot >= 0 && slot < gear.Length && key >= 0 &&
            (key < RelicKey || (key == MarketKey && OwnsMarket(slot)) || (key==RareKey && OwnsRare(slot)) ||
             (key == RelicKey && OwnsRelic && RelicSlots[Id] == Math.Min(slot,3)));
    }
    public bool Equip(int slot, int key)
    {
        if (!Accepts(slot,key)) return false;
        // Swap an accessory already worn on the opposite side.
        if (slot >= 3 && key != 0 && gear[7-slot] == key) gear[7-slot] = gear[slot];
        gear[slot] = key;
        JobStats stats = Stats;
        Hp = Math.Min(Hp,stats.Hp);
        Mp = Math.Min(Mp,stats.Mp);
        return true;
    }
    public bool Equipped
    {
        get { return Array.IndexOf(gear,RelicKey) >= 0; }
        set
        {
            if (value) {
                OwnsRelic = true;
                if (!Equipped) Equip(RelicSlots[Id],RelicKey);
            } else if (Equipped) Equip(Array.IndexOf(gear,RelicKey),0);
        }
    }
    public string GearData { get { return string.Join(",",gear); } }
    public void RestoreGear(bool owned, int[] slots)
    {
        if (slots.Length != gear.Length || (slots[3] != 0 && slots[3] == slots[4]))
            throw new FormatException();
        OwnsRelic = owned;
        for (int slot=0; slot<gear.Length; slot++)
            if (!Accepts(slot,slots[slot])) throw new FormatException();
        slots.CopyTo(gear,0);
    }
    public int[] Xp = new int[JobKeys.Length];

    public Hero(int id)
    {
        if (id < 0 || id >= Base.Length) throw new ArgumentOutOfRangeException("id");
        Id = id;
        JobId = "novice";
        switch (id)
        {
            case 0: Describe("이안", "되받아치기", "이번 공격을 반감하고 피격 시 반격한다.", "조수검"); break;
            case 1: Describe("세라", "늦은 초침", "마법 피해를 주고 적의 행동을 한 번 미룬다.", "열두 겹의 회중시계"); break;
            case 2: Describe("로엔", "손의 온기", "체력이 가장 낮은 동료를 치료한다.", "연륜의 지팡이"); break;
            case 3: Describe("니아", "닻 갈고리", "작살로 적을 공격해 2라운드 동안 방어를 무너뜨린다.", "고래등 작살"); break;
            case 4: Describe("바스", "내 뒤로", "단일 공격을 대신 막고 받는 피해를 반감한다.", "유성 갑옷"); break;
            case 5: Describe("리타", "엄호 비행", "제비호에서 적 전체에 지원 사격을 가한다.", "무명의 나침반"); break;
            case 6: Describe("유노", "행간 읽기", "약점을 밝혀 2라운드 동안 아군 피해량을 높인다.", "어제의 펜촉"); break;
            case 7: Describe("단", "귀환종", "쓰러진 동료 한 명을 살린다. 모두 살아 있으면 치료한다.", "새벽의 종추"); break;
        }
        Recover();
    }

    void Describe(string name, string talent, string description, string relic)
    {
        Name = name;
        Talent = talent;
        TalentDesc = description;
        Relic = relic;
    }

    public JobStats Stats
    {
        get
        {
            JobStats stats = Base[Id] + Jobs.Stats(JobId, Mastered);
            int growth=Level-1;
            stats+=Build(4*growth,growth,growth,growth,growth/3,growth/5);
            for (int slot=0; slot<gear.Length; slot++)
                if (gear[slot] != 0) stats += GearStats(slot,gear[slot]);
            return stats;
        }
    }

    public int Progress(string id)
    {
        int index = Array.IndexOf(JobKeys, id);
        return index < 0 ? 0 : Xp[index];
    }

    public List<string> Mastered
    {
        get
        {
            var list = new List<string>();
            for (int i = 0; i < JobKeys.Length; ++i)
                if (Xp[i] >= Jobs.Threshold) list.Add(JobKeys[i]);
            return list;
        }
    }

    public void Train(int amount)
    {
        int i = Array.IndexOf(JobKeys, JobId);
        if (i < 0 || amount <= 0) return;
        Xp[i] = Math.Min(Jobs.Threshold, Xp[i] + Math.Min(amount, Jobs.Threshold));
    }

    public void Change(string id)
    {
        if (!Jobs.Unlocked(id, Mastered)) return;
        JobId = id;
        JobStats limit = Stats;
        Hp = Math.Min(Hp, limit.Hp);
        Mp = Math.Min(Mp, limit.Mp);
    }

    public void Recover()
    {
        JobStats stats = Stats;
        Hp = stats.Hp;
        Mp = stats.Mp;
    }
}
