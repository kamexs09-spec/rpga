using System;
using System.Collections.Generic;

// Slots 0..3 identify the party lineup, not character IDs. 4 = enemy, 5 = party.
public sealed class Beat
{
    public int Actor, Target, Amount;
    // Enemy slots remain stable for the whole encounter, including the finishing beat.
    public int Foe;
    public int[] Hits;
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
    sealed class FoeState
    {
        public int Id, Hp, Max, Step, Aim, Force, BrokenThrough, ExposedThrough;
        public string Name, Move, Intent;
        public bool Delayed;
    }
    readonly FoeState[] foes;
    int enemyCursor;
    public int EnemyCount { get { return foes.Length; } }
    public int SelectedEnemy { get; private set; }
    FoeState Selected { get { return foes[SelectedEnemy]; } }
    public string EnemyName { get { return Selected.Name; } }
    public int EnemyHp { get { return Selected.Hp; } set { Selected.Hp = Math.Max(0,Math.Min(EnemyMax,value)); } }
    public int EnemyMax { get { return Selected.Max; } }
    public int EnemyId { get { return Selected.Id; } }
    public string Intent { get { return Won ? "전투 승리" : Lost ? "전투 패배" : Selected.Intent; } }
    public int HpAt(int index) { return foes[index].Hp; }
    public int MaxAt(int index) { return foes[index].Max; }
    public int IdAt(int index) { return foes[index].Id; }
    public bool SelectEnemy(int index)
    {
        if (Won || Lost || Escaped || Turn == Enemy || (uint)index >= foes.Length || foes[index].Hp <= 0)
            return false;
        SelectedEnemy = index;
        return true;
    }
    public int Round, Turn;
    public bool Won, Lost;
    public bool Escaped { get; private set; }
    int escapeRound;
    static readonly Random EscapeRolls = new Random();
    readonly Func<double> roll;
    readonly bool mandatory;
    public bool CanEscape { get { return !mandatory && !Won && !Lost && !Escaped && Turn != Enemy && escapeRound != Round; } }
    public string EscapeReason { get { return mandatory ? "필수 전투에서는 도주할 수 없습니다." : "이번 라운드에는 이미 도주를 시도했습니다."; } }

    public Beat TryEscape()
    {
        if (!CanEscape) return null;
        escapeRound = Round;
        Escaped = roll() < .5;
        var result = Action(-1,0,"escape",Escaped ? "도주 성공" : "도주 실패");
        result.Pose = "idle";
        if (!Escaped) { cursor++; Advance(); }
        return result;
    }
    // Changing the difficulty never undoes a resolved action or changes turn order.
    public int Difficulty = 1;
    float AttackScale { get { return Difficulty == 0 ? 1.25f : Difficulty == 2 ? .91f : 1; } }
    float EnemyScale { get { return Difficulty == 0 ? .65f : Difficulty == 2 ? 1.28f : 1; } }

    readonly int[] order;
    readonly bool[] guarding;
    int cursor;
    bool counterReady, bladeReady, staffUsed, armorUsed, comboUsed;
    int protector = -1;

    public Battle(Hero[] party, int enemyId, bool? mandatory = null, Func<double> escapeRoll = null, int[] pack = null)
    {
        if (enemyId < 0 || enemyId > 8) throw new ArgumentOutOfRangeException("enemyId");
        bool field = enemyId >= 3;
        if (pack == null) pack = new[] { enemyId };
        if (pack.Length == 0 || pack.Length > 3 || pack[0] != enemyId ||
            (pack.Length > 1 && Array.Exists(pack, id => id < 3 || id > 8)))
            throw new ArgumentException("일반 몬스터는 한 무리에 최대 3마리입니다.", "pack");
        this.mandatory = mandatory ?? !field;
        roll = escapeRoll ?? EscapeRolls.NextDouble;
        if (party == null || (party.Length != 4 && !(field && party.Length == 3)))
            throw new ArgumentException(field ? "출전 인원은 3명 또는 4명입니다." : "출전 인원은 4명입니다.", "party");
        Party = (Hero[])party.Clone();
        order = new int[Party.Length];
        guarding = new bool[Party.Length];
        for (int i = 0; i < order.Length; i++) order[i] = i;
        var used = new HashSet<int>();
        foreach (var hero in Party)
            if (hero == null || !used.Add(hero.Id)) throw new ArgumentException("중복 또는 빈 동료 칸입니다.", "party");
        foes = new FoeState[pack.Length];
        for (int i=0; i<pack.Length; i++)
        {
            int id = pack[i];
            int hp = field ? Monsters.Hp(id) : new[] {196,298,376}[id];
            string name = field ? Monsters.Name(id) : new[] {"침수된 파수기","산성의 괴수","카시르"}[id];
            foes[i] = new FoeState { Id=id, Hp=hp, Max=hp, Name=name };
        }
        if (Array.TrueForAll(Party, h => h.Hp <= 0))
        {
            Lost = true;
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
        counterReady = comboUsed = false;
        enemyCursor = 0;
        protector = -1;
        Array.Clear(guarding, 0, guarding.Length);
        // A delayed move remains queued. Its attack and target never silently change.
        for (int i=0; i<foes.Length; i++)
            if (foes[i].Hp > 0) PlanEnemy(i);
        Advance();
    }

    void Advance()
    {
        if (EnemyHp <= 0)
        {
            int next = Array.FindIndex(foes, f => f.Hp > 0);
            if (next < 0) Won = true;
            else SelectedEnemy = next;
        }
        Lost = !Won && Array.TrueForAll(Party, h => h.Hp <= 0);
        if (Won || Lost)
        {
            Turn = 0;
            return;
        }
        while (cursor < order.Length && Party[order[cursor]].Hp <= 0) cursor++;
        while (enemyCursor < foes.Length && foes[enemyCursor].Hp <= 0) enemyCursor++;
        Turn = cursor < order.Length ? order[cursor] : Enemy;
    }

    void PlanEnemy(int index)
    {
        var foe = foes[index];
        foe.Delayed = false;
        int phase = foe.Step % 3;
        int aim = (foe.Step + foe.Id + index) % Party.Length;
        int force;
        string move;
        while (Party[aim].Hp <= 0) aim = (aim + 1) % Party.Length;
        switch (foe.Id)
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
            case 3:
                move = phase == 0 ? "집게 물기" : phase == 1 ? "바위 집게" : "포말 세례";
                force = phase == 0 ? 25 : phase == 1 ? 44 : 15;
                if (phase == 2) aim = Everyone;
                break;
            case 4:
                move = phase == 0 ? "해무 확산" : phase == 1 ? "전류 촉수" : "안개 방전";
                force = phase == 0 ? 16 : phase == 1 ? 32 : 21;
                if (phase != 1) aim = Everyone;
                break;
            case 5:
                move = phase == 0 ? "불씨 발톱" : phase == 1 ? "화염 포효" : "맹수 돌진";
                force = phase == 0 ? 27 : phase == 1 ? 16 : 37;
                if (phase == 1) aim = Everyone;
                break;
            case 6:
                move = phase == 0 ? "전격" : phase == 1 ? "번개 사슬" : "뇌운";
                force = phase == 0 ? 30 : phase == 1 ? 17 : 19;
                if (phase != 0) aim = Everyone;
                break;
            case 7:
                move = phase == 0 ? "방패 밀치기" : phase == 1 ? "파도 창" : "수류 참격";
                force = phase == 0 ? 26 : phase == 1 ? 36 : 42;
                break;
            case 8:
                move = phase == 0 ? "열선" : phase == 1 ? "고열 탄환" : "과열 폭발";
                force = phase == 0 ? 33 : phase == 1 ? 40 : 21;
                if (phase == 2) aim = Everyone;
                break;
            default:
                move = phase == 0 ? "검은 만조" : phase == 1 ? "멈춘 정오" : "역행의 파도";
                force = phase == 0 ? 21 : phase == 1 ? 61 : 23;
                if (phase != 1) aim = Everyone;
                break;
        }
        foe.Move = move;
        foe.Aim = aim;
        foe.Force = force;
        foe.Intent = move + "  →  " + (aim == Everyone ? "아군 전체" : Party[aim].Name);
        if (force >= 60) foe.Intent += "  · 강타";
        if (foe.Id == 2 && phase == 2) foe.Intent += "  · 흡수";
    }

    public List<JobSkill> Options
    {
        get
        {
            var result = new List<JobSkill>();
            if (Won || Lost || Escaped || Turn == Enemy) return result;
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
        int amount = DealDamage(strength * skill.Power, Selected);
        var beat = Action(Enemy, amount, skill.Kind, skill.Name);
        beat.Text = size + "인 합격기 · " + skill.Name;
        return beat;
    }

    public Beat UseItem(Inventory bag, int id, int target)
    {
        if (Won || Lost || Escaped || Turn == Enemy || bag == null || (uint)target >= Party.Length)
            return null;
        int restored = bag.Use(id, Party[target]);
        if (restored == 0) return null;
        var result = Action(target, -restored, "heal", Inventory.Names[id] + " → " + Party[target].Name);
        cursor++;
        Advance();
        return result;
    }

    // Resolve exactly one action. A rejected command spends no MP or turn.
    public Beat Act(int option)
    {
        if (Won || Lost || Escaped) return null;
        if (Turn == Enemy)
        {
            if (option != 0) return null;
            var action = EnemyAction();
            enemyCursor++;
            Advance();
            if (!Won && !Lost && enemyCursor == foes.Length) NextRound();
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
        else if (skill.Kind == "all" && EnemyCount > 1)
        {
            var hits = new int[EnemyCount];
            int sum = 0;
            float strength = hero.Stats.Mag * skill.Power;
            for (int i=0; i<EnemyCount; i++)
                if (foes[i].Hp > 0) sum += hits[i] = DealDamage(strength, foes[i]);
            result = Action(Enemy,sum,"magic",skill.Name);
            result.Hits = hits;
        }
        else result = Damage(hero, skill.Name, skill.Power, option != Attack && skill.Kind != "physical");
        if (result.Target == Enemy && result.Amount > 0 && hero.LifeSteal > 0)
        {
            int healed = Restore(hero, Math.Max(1,result.Amount * hero.LifeSteal / 100));
            if (healed > 0) result.Text += " · HP +" + healed;
        }
        cursor++;
        Advance();
        return result;
    }

    Beat Action(int target, int amount, string effect, string label)
    {
        return new Beat {
            Actor = Turn, Target = target, Amount = amount, Effect = effect,
            Foe = Turn == Enemy ? enemyCursor : SelectedEnemy,
            Pose = effect == "slash" ? "attack" : "cast",
            Text = (Turn == Enemy ? foes[enemyCursor].Name : Party[Turn].Name) + "  ·  " + label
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
        int amount = DealDamage((magic ? stats.Mag : stats.Atk) * power, Selected);
        return Action(Enemy, amount, magic ? "magic" : "slash", label);
    }

    int DealDamage(float strength, FoeState foe)
    {
        int defense = foe.BrokenThrough >= Round ? 0 : foe.Id == 4 ? 1 : 2 + foe.Id;
        float multiplier = foe.ExposedThrough >= Round ? 1.35f : 1;
        if (foe.BrokenThrough >= Round) multiplier *= 1.2f;
        // Element codes follow fire (1), water (2), lightning (3).
        if (foe.Id >= 3 && Party[Turn].WeaponElement == Monsters.Element(foe.Id)%3+1)
            multiplier *= 1.25f;
        int amount = (int)Math.Round(strength * multiplier * AttackScale) - defense;
        amount = Math.Min(foe.Hp, Math.Max(1, amount));
        foe.Hp -= amount;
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
                Selected.Delayed = true;
                Selected.Intent = "시간 정지 · 다음 라운드로 연기";
                return Damage(hero, hero.Talent, 1, true);
            case 2:
                return Heal(hero, hero.Talent, 2.4f);
            case 3:
                Selected.BrokenThrough = Round + 1;
                return Damage(hero, hero.Talent + " · 방어 파괴", 1, false);
            case 4:
                protector = Turn;
                guarding[Turn] = true;
                return Action(Turn, 0, "guard", hero.Talent + " · 엄호");
            case 5:
                return Damage(hero, hero.Talent, 2.1f, false);
            case 6:
                Selected.ExposedThrough = Round + 1;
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
        var foe = foes[enemyCursor];
        if (foe.Delayed) return Action(Enemy, 0, "guard", "초침이 멈췄다");
        int target = foe.Aim;
        if (target != Everyone)
        {
            if (protector >= 0 && Party[protector].Hp > 0) target = protector;
            while (Party[target].Hp <= 0) target = (target + 1) % Party.Length;
        }
        int total = 0;
        int reflected = 0;
        for (int i = 0; i < Party.Length; ++i)
        {
            Hero hero = Party[i];
            if ((target != Everyone && target != i) || hero.Hp <= 0) continue;
            float ward = foe.Id >= 3 && hero.WardElement == Monsters.Element(foe.Id) ? .8f : 1f;
            int damage = Math.Max(1, (int)Math.Round((foe.Force - hero.Stats.Def) * EnemyScale * ward));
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
                reflected = Math.Min(foe.Hp, hero.Stats.Atk * 2);
        }
        var label = foe.Move;
        if (foe.Id == 2 && foe.Step % 3 == 2)
        {
            int drain = Math.Min(foe.Max - foe.Hp, Math.Min(12, total));
            foe.Hp += drain;
            label += " · " + drain + " 흡수";
        }
        if (reflected > 0)
        {
            foe.Hp -= reflected;
            label += " · 이안 반격 " + reflected;
        }
        foe.Step++;
        return Action(target, total, target == Everyone || foe.Id == 2 || foe.Id == 4 || foe.Id == 6 ? "magic" : "slash", label);
    }
}
