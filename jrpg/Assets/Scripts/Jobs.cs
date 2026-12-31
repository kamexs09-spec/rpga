using System.Collections.Generic;

public struct JobStats
{
    public int Hp, Mp, Atk, Mag, Def, Spd;

    public static JobStats operator +(JobStats a, JobStats b)
    {
        return new JobStats {
            Hp = a.Hp + b.Hp, Mp = a.Mp + b.Mp, Atk = a.Atk + b.Atk,
            Mag = a.Mag + b.Mag, Def = a.Def + b.Def, Spd = a.Spd + b.Spd
        };
    }
}

public sealed class JobSkill
{
    public readonly string Name, Kind, Desc;
    public readonly int Mp;
    public readonly float Power;

    public JobSkill(string name, int mp, float power, string kind, string desc)
    {
        Name = name;
        Mp = mp;
        Power = power;
        Kind = kind;
        Desc = desc;
    }
}

public sealed class Job
{
    public string Name;
    public string[] Requires;
    public JobStats Stats, Bonus;
    public JobSkill[] Skills;
}

public static class Jobs
{
    public const int Threshold = 3;

    // Power is a multiplier. Both job and mastery stats add to the hero's base.
    public static readonly Dictionary<string, Job> All = new Dictionary<string, Job>
    {
        { "novice", new Job {
            Name = "초보자", Requires = new string[] {  },
            Stats = new JobStats { Hp = 5, Mp = 2, Atk = 1, Mag = 1, Def = 1, Spd = 1 },
            Bonus = new JobStats { Hp = 4 },
            Skills = new[] { new JobSkill("힘껏 치기", 3, 1.5f, "physical", "온 힘을 모아 적 하나를 친다.") }
        } },
        { "knight", new Job {
            Name = "기사", Requires = new string[] {  },
            Stats = new JobStats { Hp = 24, Atk = 5, Def = 5 },
            Bonus = new JobStats { Def = 1 },
            Skills = new[] { new JobSkill("파도베기", 5, 1.8f, "physical", "거센 파도처럼 적 하나를 내리벤다.") }
        } },
        { "mage", new Job {
            Name = "마법사", Requires = new string[] {  },
            Stats = new JobStats { Mp = 14, Mag = 7, Spd = 1 },
            Bonus = new JobStats { Mag = 1 },
            Skills = new[] { new JobSkill("낙뢰", 6, 2f, "magic", "적 하나의 머리 위로 번개를 떨어뜨린다.") }
        } },
        { "healer", new Job {
            Name = "치유사", Requires = new string[] {  },
            Stats = new JobStats { Hp = 8, Mp = 12, Mag = 5, Def = 2 },
            Bonus = new JobStats { Mp = 3 },
            Skills = new[] { new JobSkill("생명의 샘", 5, 2.2f, "heal", "샘물을 불러 아군의 체력을 회복한다.") }
        } },
        { "thief", new Job {
            Name = "도적", Requires = new string[] {  },
            Stats = new JobStats { Atk = 4, Spd = 8 },
            Bonus = new JobStats { Spd = 1 },
            Skills = new[] { new JobSkill("그림자 찌르기", 4, 1.65f, "physical", "그림자에 숨어 적 하나의 급소를 노린다.") }
        } },
        { "spellblade", new Job {
            Name = "마검사", Requires = new string[] { "knight", "mage" },
            Stats = new JobStats { Hp = 12, Mp = 10, Atk = 7, Mag = 6, Def = 3, Spd = 2 },
            Bonus = new JobStats { Atk = 1, Mag = 1 },
            Skills = new[] { new JobSkill("시공참", 10, 2.85f, "physical", "시간의 틈에 검을 휘둘러 적 하나를 벤다.") }
        } },
        { "paladin", new Job {
            Name = "성기사", Requires = new string[] { "knight", "healer" },
            Stats = new JobStats { Hp = 32, Mp = 8, Atk = 5, Mag = 5, Def = 7 },
            Bonus = new JobStats { Hp = 5, Def = 1 },
            Skills = new[] { new JobSkill("새벽의 기도", 9, 3.5f, "heal", "새벽빛으로 아군의 체력을 크게 회복한다.") }
        } },
        { "illusionist", new Job {
            Name = "환영술사", Requires = new string[] { "mage", "thief" },
            Stats = new JobStats { Mp = 16, Atk = 3, Mag = 9, Spd = 7 },
            Bonus = new JobStats { Mp = 2, Spd = 1 },
            Skills = new[] { new JobSkill("잔상 폭풍", 10, 1.8f, "all", "여러 시간대의 잔상을 불러 적 전체를 공격한다.") }
        } }
    };

    private static readonly JobStats AwakeningBonus = new JobStats {
        Hp = 45, Mp = 24, Atk = 12, Mag = 12, Def = 10, Spd = 11
    };

    public static bool Unlocked(string id, IEnumerable<string> mastered)
    {
        Job job;
        if (!All.TryGetValue(id, out job)) return false;
        var known = new HashSet<string>(mastered);
        return known.IsSupersetOf(job.Requires);
    }

    public static bool Awakened(string id, IEnumerable<string> mastered)
    {
        return id == "novice" && new HashSet<string>(mastered).IsSupersetOf(All.Keys);
    }

    // Include each prerequisite once, even when several jobs share the same roots.
    private static void Inherit(string id, HashSet<string> visited, List<JobSkill> result)
    {
        if (!visited.Add(id)) return;
        result.AddRange(All[id].Skills);
        foreach (string parent in All[id].Requires)
            Inherit(parent, visited, result);
    }

    public static bool IsMagic(JobSkill skill)
    {
        return skill.Kind == "magic" || skill.Kind == "heal" || skill.Kind == "all";
    }

    public static List<JobSkill> Skills(string id, IEnumerable<string> mastered)
    {
        var result = new List<JobSkill>();
        var visited = new HashSet<string>();
        Inherit(id, visited, result);
        if (Awakened(id, mastered))
            foreach (string key in All.Keys)
                Inherit(key, visited, result);
        // Mastered spells remain available across unrelated jobs. Physical skills
        // still follow prerequisites or awakened novice rules.
        foreach (string key in mastered)
            if (visited.Add(key) && All.ContainsKey(key))
                foreach (var skill in All[key].Skills)
                    if (IsMagic(skill)) result.Add(skill);
        return result;
    }

    public static JobStats Stats(string id, IEnumerable<string> mastered)
    {
        var known = new HashSet<string>(mastered);
        JobStats result = All[id].Stats;
        foreach (var entry in All)
            if (known.Contains(entry.Key))
                result += entry.Value.Bonus;
        if (Awakened(id, known)) result += AwakeningBonus;
        return result;
    }
}
