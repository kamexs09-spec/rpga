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
    public bool Equipped;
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
            if (Equipped) stats += Build(18, 8, 7, 7, 3, 3);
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
