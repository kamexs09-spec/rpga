using System;
using System.Collections.Generic;

// Slots 0..3 identify the party lineup, not character IDs. 4 = enemy, 5 = party.
public sealed class Beat
{
    public int Actor, Target, Amount;
    public string Pose, Text, Effect;
}

public sealed class Battle
{
    const int Enemy = 4, Everyone = 5;
    const int Attack = 0, Talent = 1;
    static readonly int[] TalentCost = { 3, 16, 5, 4, 3, 6, 4, 8 };
    static readonly JobSkill Strike = new JobSkill("공격", 0, 1f, "physical", "적을 공격한다.");
    static readonly JobSkill Guard = new JobSkill("방어", 0, 0f, "guard", "이번에 받을 피해를 절반으로 줄인다.");
    // Each technique extends the previous formation, using character IDs 0..N-1.
    static readonly JobSkill[] Combos =
    {
        new JobSkill("역시침 베기", 4, 1.2f, "duo", "이안과 세라가 초침을 되감아 벤다. 각 4 MP"),
        new JobSkill("새벽의 공명", 6, 1.3f, "trio", "이안·세라·로엔의 힘을 모은 빛의 일격. 각 6 MP"),
        new JobSkill("해일을 가르는 별", 8, 1.4f, "quartet", "이안·세라·로엔·니아가 별빛으로 해일을 가른다. 각 8 MP")
    };

    public Hero[] Party;
    public string EnemyName, Intent;
    public int EnemyHp, EnemyMax, EnemyId, Round, Turn;
    public bool Won, Lost;
    // Changing the difficulty never undoes a resolved action or changes turn order.
    public int Difficulty = 1;
    float AttackScale { get { return Difficulty == 0 ? 1.25f : Difficulty == 2 ? .91f : 1; } }
    float EnemyScale { get { return Difficulty == 0 ? .65f : Difficulty == 2 ? 1.28f : 1; } }

    readonly int[] order = { 0, 1, 2, 3 };
    readonly bool[] guarding = new bool[4];
    int cursor, enemyStep, aim, force, brokenThrough, exposedThrough;
    string move;
    bool delayed, counterReady, bladeReady, staffUsed, armorUsed, comboUsed;
    int protector = -1;

    public Battle(Hero[] party, int enemyId)
    {
        if (party == null || party.Length != 4) throw new ArgumentException("출전 인원은 4명입니다.", "party");
        if (enemyId < 0 || enemyId > 2) throw new ArgumentOutOfRangeException("enemyId");
        Party = (Hero[])party.Clone();
        var used = new HashSet<int>();
        foreach (var hero in Party)
            if (hero == null || !used.Add(hero.Id)) throw new ArgumentException("중복 또는 빈 동료 칸입니다.", "party");
        EnemyId = enemyId;
        EnemyName = new[] { "침수된 파수기", "산성의 괴수", "카시르" }[enemyId];
        EnemyHp = EnemyMax = new[] { 196, 298, 376 }[enemyId];
        if (Array.TrueForAll(Party, h => h.Hp <= 0))
        {
            Lost = true;
            Intent = "";
            return;
        }
        NextRound();
    }

    int Speed(int slot)
    {
        var hero = Party[slot];
        return hero.Stats.Spd + (Round == 1 && hero.Id == 5 && hero.Equipped ? 100 : 0);
    }

    void NextRound()
    {
        Round++;
        cursor = 0;
        Array.Sort(order, (a, b) => {
            int difference = Speed(b).CompareTo(Speed(a));
            return difference != 0 ? difference : a.CompareTo(b);
        });
        counterReady = delayed = comboUsed = false;
        protector = -1;
        Array.Clear(guarding, 0, guarding.Length);
        // A delayed move remains queued. Its attack and target never silently change.
        PlanEnemy();
        Advance();
    }

    void Advance()
    {
        Won = EnemyHp <= 0;
        Lost = !Won && Array.TrueForAll(Party, h => h.Hp <= 0);
        if (Won || Lost)
        {
            Turn = 0;
            Intent = Won ? "전투 승리" : "전투 패배";
            return;
        }
        while (cursor < 4 && Party[order[cursor]].Hp <= 0) cursor++;
        Turn = cursor < 4 ? order[cursor] : Enemy;
    }

    void PlanEnemy()
    {
        int phase = enemyStep % 3;
        aim = (enemyStep + EnemyId) % 4;
        while (Party[aim].Hp <= 0) aim = (aim + 1) % 4;
        switch (EnemyId)
        {
            case 0:
                move = phase == 0 ? "강철 주먹" : phase == 1 ? "수문 강타" : "증기 분출";
                force = phase == 0 ? 38 : phase == 1 ? 66 : 27;
                if (phase == 2) aim = Everyone;
                break;
            case 1:
                move = phase == 0 ? "폭풍 날개" : phase == 1 ? "낙하 송곳니" : "바위 발톱";
                force = phase == 0 ? 23 : phase == 1 ? 60 : 43;
                if (phase == 0) aim = Everyone;
                break;
            default:
                move = phase == 0 ? "검은 만조" : phase == 1 ? "멈춘 정오" : "역행의 파도";
                force = phase == 0 ? 21 : phase == 1 ? 61 : 23;
                if (phase != 1) aim = Everyone;
                break;
        }
        Intent = move + "  →  " + (aim == Everyone ? "아군 전체" : Party[aim].Name);
        if (force >= 60) Intent += "  · 강타";
        if (EnemyId == 2 && phase == 2) Intent += "  · 흡수";
    }

    public List<JobSkill> Options
    {
        get
        {
            var result = new List<JobSkill>();
            if (Won || Lost || Turn == Enemy) return result;
            var hero = Party[Turn];
            result.Add(Strike);
            result.Add(new JobSkill(hero.Talent, TalentCost[hero.Id], 1, "talent", hero.TalentDesc));
            result.AddRange(Jobs.Skills(hero.JobId, hero.Mastered));
            for (int i = 0; i < Combos.Length; i++)
                if (CanCombine(i + 2, Combos[i].Mp)) result.Add(Combos[i]);
            result.Add(Guard);
            return result;
        }
    }

    bool CanCombine(int size, int cost)
    {
        if (comboUsed || Party[Turn].Id >= size) return false;
        int ready = 0;
        foreach (Hero ally in Party)
            if (ally.Id < size && ally.Hp > 0 && ally.Mp >= cost && ally.Progress("novice") >= Jobs.Threshold)
                ready++;
        return ready == size;
    }

    Beat Combine(JobSkill skill, int size)
    {
        comboUsed = true;
        int strength = 0;
        foreach (Hero ally in Party)
        {
            if (ally.Id >= size) continue;
            // Act already charged the caster, teammates spend MP but keep their turns.
            if (ally != Party[Turn]) ally.Mp -= skill.Mp;
            JobStats stats = ally.Stats;
            strength += Math.Max(stats.Atk, stats.Mag);
        }
        int amount = DealDamage(strength * skill.Power);
        var beat = Action(Enemy, amount, skill.Kind, skill.Name);
        beat.Text = size + "인 합격기 · " + skill.Name;
        return beat;
    }

    // Resolve exactly one action. A rejected command spends no MP or turn.
    public Beat Act(int option)
    {
        if (Won || Lost) return null;
        if (Turn == Enemy)
        {
            if (option != 0) return null;
            var action = EnemyAction();
            Advance();
            if (!Won && !Lost) NextRound();
            return action;
        }
        var choices = Options;
        if (option < 0 || option >= choices.Count) return null;
        var hero = Party[Turn];
        var skill = choices[option];
        if (hero.Mp < skill.Mp) return null;
        hero.Mp -= skill.Mp;
        Beat result;
        int combo = Array.IndexOf(Combos, skill);
        if (combo >= 0) result = Combine(skill, combo + 2);
        else if (skill == Guard)
        {
            guarding[Turn] = true;
            if (hero.Id == 0 && hero.Equipped) bladeReady = true;
            result = Action(Turn, 0, "guard", "방어 태세");
        }
        else if (option == Talent) result = UseTalent(hero);
        else if (skill.Kind == "heal") result = Heal(hero, skill.Name, skill.Power);
        else result = Damage(hero, skill.Name, skill.Power, option != Attack && skill.Kind != "physical");
        cursor++;
        Advance();
        return result;
    }

    Beat Action(int target, int amount, string effect, string label)
    {
        return new Beat {
            Actor = Turn, Target = target, Amount = amount, Effect = effect,
            Pose = effect == "slash" ? "attack" : "cast",
            Text = (Turn == Enemy ? EnemyName : Party[Turn].Name) + "  ·  " + label
        };
    }

    Beat Damage(Hero hero, string label, float power, bool magic)
    {
        JobStats stats = hero.Stats;
        if (hero.Id == 0 && !magic && bladeReady)
        {
            power *= 2;
            bladeReady = false;
        }
        int amount = DealDamage((magic ? stats.Mag : stats.Atk) * power);
        return Action(Enemy, amount, magic ? "magic" : "slash", label);
    }

    int DealDamage(float strength)
    {
        int defense = brokenThrough >= Round ? 0 : 2 + EnemyId;
        float multiplier = exposedThrough >= Round ? 1.35f : 1;
        if (brokenThrough >= Round) multiplier *= 1.2f;
        int amount = (int)Math.Round(strength * multiplier * AttackScale) - defense;
        amount = Math.Min(EnemyHp, Math.Max(1, amount));
        EnemyHp -= amount;
        return amount;
    }

    static int Restore(Hero target, int strength)
    {
        int healed = Math.Min(strength, Math.Max(0, target.Stats.Hp - target.Hp));
        target.Hp += healed;
        return healed;
    }

    Beat Heal(Hero hero, string name, float power)
    {
        int strength = (int)Math.Round(hero.Stats.Mag * power);
        if (hero.Id == 2 && hero.Equipped && !staffUsed)
        {
            staffUsed = true;
            int sum = 0;
            foreach (var ally in Party) if (ally.Hp > 0) sum += Restore(ally, strength);
            return Action(Everyone, -sum, "heal", name + " · 전체 회복");
        }
        int target = Turn;
        for (int i = 0; i < Party.Length; i++)
            if (Party[i].Hp > 0 && Party[i].Hp * Party[target].Stats.Hp < Party[target].Hp * Party[i].Stats.Hp)
                target = i;
        int amount = Restore(Party[target], strength);
        return Action(target, -amount, "heal", name + " → " + Party[target].Name);
    }

    Beat UseTalent(Hero hero)
    {
        switch (hero.Id)
        {
            case 0:
                counterReady = guarding[Turn] = true;
                if (hero.Equipped) bladeReady = true;
                return Action(Turn, 0, "guard", hero.Talent + " · 반격 준비");
            case 1:
                delayed = true;
                Intent = "시간 정지 · 다음 라운드로 연기";
                return Damage(hero, hero.Talent, 1, true);
            case 2:
                return Heal(hero, hero.Talent, 2.4f);
            case 3:
                brokenThrough = Round + 1;
                return Damage(hero, hero.Talent + " · 방어 파괴", 1, false);
            case 4:
                protector = Turn;
                guarding[Turn] = true;
                return Action(Turn, 0, "guard", hero.Talent + " · 엄호");
            case 5:
                return Damage(hero, hero.Talent, 2.1f, false);
            case 6:
                exposedThrough = Round + 1;
                return Damage(hero, hero.Talent + " · 약점 노출", .8f, true);
            default:
                int fallen = Array.FindIndex(Party, h => h.Hp <= 0);
                if (fallen < 0) return Heal(hero, hero.Talent, 1.7f);
                Party[fallen].Hp = Party[fallen].Stats.Hp / 2;
                return Action(fallen, -Party[fallen].Hp, "heal", hero.Talent + " · " + Party[fallen].Name + " 소생");
        }
    }

    Beat EnemyAction()
    {
        if (delayed) return Action(Enemy, 0, "guard", "초침이 멈췄다");
        int target = aim == Everyone || protector < 0 ? aim : protector;
        int total = 0;
        int reflected = 0;
        for (int i = 0; i < Party.Length; ++i)
        {
            Hero hero = Party[i];
            if ((target != Everyone && target != i) || hero.Hp <= 0) continue;
            int damage = Math.Max(1, (int)Math.Round((force - hero.Stats.Def) * EnemyScale));
            if (guarding[i]) damage = (damage + 1) / 2;
            if (hero.Id == 4 && hero.Equipped && !armorUsed && damage >= hero.Hp)
            {
                armorUsed = true;
                damage = hero.Hp - 1;
            }
            damage = Math.Min(damage, hero.Hp);
            total += damage;
            hero.Hp -= damage;
            if (hero.Id == 0 && counterReady && hero.Hp > 0)
                reflected = Math.Min(EnemyHp, hero.Stats.Atk * 2);
        }
        var label = move;
        if (EnemyId == 2 && enemyStep % 3 == 2)
        {
            int drain = Math.Min(EnemyMax - EnemyHp, Math.Min(12, total));
            EnemyHp += drain;
            label += " · " + drain + " 흡수";
        }
        if (reflected > 0)
        {
            EnemyHp -= reflected;
            label += " · 이안 반격 " + reflected;
        }
        enemyStep++;
        return Action(target, total, target == Everyone || EnemyId == 2 ? "magic" : "slash", label);
    }
}
