using System;
using System.Linq;

// Standalone regression tests. Compile with Jobs.cs, Hero.cs and Battle.cs.
static class BattleTests
{
    static void Check(bool condition, string reason)
    {
        if (!condition) throw new InvalidOperationException(reason);
    }

    static Hero[] Team(params int[] ids)
    {
        return ids.Select(id => new Hero(id)).ToArray();
    }

    static void MasterAll(Hero hero)
    {
        foreach (var id in new[] { "novice", "knight", "mage", "healer", "thief",
                                    "spellblade", "paladin", "illusionist" })
        {
            hero.Change(id);
            Check(hero.JobId == id, "Unexpected lock " + id);
            hero.Train(Jobs.Threshold);
            hero.Train(1);
            Check(hero.Progress(id) == Jobs.Threshold, "Mastery cap " + id);
            var inherited = Jobs.Skills(id, hero.Mastered);
            foreach (var parent in Jobs.All[id].Requires)
                Check(Jobs.All[parent].Skills.All(inherited.Contains), "Inheritance " + parent);
        }
        hero.Change("novice");
        hero.Recover();
    }

    static void Progression()
    {
        foreach (var hero in Team(0, 1, 2, 3, 4, 5, 6, 7))
        {
            var original = hero.Stats;
            hero.Change("spellblade");
            Check(hero.JobId == "novice" && hero.Mastered.Count == 0, "Locked job");
            hero.Hp = hero.Mp = 1;
            hero.Change("mage");
            hero.Change("knight");
            Check(hero.Hp == 1 && hero.Mp == 1, "Changing jobs must not heal");
            MasterAll(hero);
            var skills = Jobs.Skills(hero.JobId, hero.Mastered);
            Check(Jobs.Awakened(hero.JobId, hero.Mastered), "Novice awakening");
            Check(skills.Count == skills.Distinct().Count() &&
                  Jobs.All.Values.SelectMany(j => j.Skills).All(skills.Contains), "Awakened skills");
            Check(hero.Stats.Hp > original.Hp && hero.Stats.Atk > original.Atk, "Mastery bonus");
            int hp = hero.Stats.Hp;
            hero.Equipped = true;
            Check(hero.Stats.Hp > hp, "Relic bonus");
        }
    }

    static Beat GuardToEnemy(Battle battle)
    {
        for (int i = 0; i < 4 && battle.Turn != 4; i++)
            battle.Act(battle.Options.Count - 1);
        Check(battle.Turn == 4 && battle.Act(1) == null, "Enemy command");
        return battle.Act(0);
    }

    static void Combat()
    {
        var b = new Battle(Team(0, 1, 2, 3), 0);
        Check(b.Intent.Contains(b.Party[0].Name), "Target preview");
        b.Party[0].Mp = 0;
        Check(b.Act(-1) == null && b.Act(1) == null && b.Act(2) == null &&
              b.Turn == 0 && b.EnemyHp == b.EnemyMax, "Rejected commands consume no turn");
        int strike = b.Act(0).Amount;
        Check(strike > 0 && b.EnemyMax - b.EnemyHp == strike, "Strike damage");
        int hp = b.Party[0].Hp;
        var hit = GuardToEnemy(b);
        Check(hit.Target == 0 && hit.Amount == hp - b.Party[0].Hp && hit.Amount > 0, "Incoming damage");
        Check(b.Round == 2 && b.Intent.Contains(b.Party[1].Name), "Second intent");

        b = new Battle(Team(0, 1, 2, 3), 0);
        b.Act(1);
        Check(GuardToEnemy(b).Amount < hit.Amount && b.EnemyHp < b.EnemyMax, "Ian counter");
        b = new Battle(Team(0, 1, 2, 3), 0);
        string intent = b.Intent;
        b.Act(0);
        int mp = b.Party[1].Mp, cost = b.Options[1].Mp;
        b.Act(1);
        Check(mp - b.Party[1].Mp == cost && GuardToEnemy(b).Amount == 0 && b.Intent == intent, "Sera delay");
        b.Party[0].Hp -= 5;
        b.Act(0);
        b.Act(0);
        Check(b.Act(1).Amount == -5 && b.Party[0].Hp == hp, "Loen heal cap");
        b.Act(1);
        GuardToEnemy(b);
        Check(b.Act(0).Amount > strike, "Nia defense break");

        b = new Battle(Team(0, 1, 2, 4), 0);
        for (int i = 0; i < 3; i++) b.Act(0);
        b.Act(1);
        Check(GuardToEnemy(b).Target == 3, "Bas intercept");
        b = new Battle(Team(0, 5, 6, 7), 0);
        Check(b.Turn == 1 && b.Act(1).Amount > strike, "Rita support fire");
        Check(b.Turn == 2 && b.Act(1).Amount > 0 && b.Act(0).Amount > strike, "Yuno exposure");
        b.Party[1].Hp = 0;
        Check(b.Act(1).Target == 1 && b.Party[1].Hp > 0, "Dan revival");

        b = new Battle(Team(0, 1, 2, 3), 2);
        for (int i = 0; i < 100 && !b.Lost; i++) GuardToEnemy(b);
        Check(b.Lost && !b.Won && b.Act(0) == null && b.Party.All(h => h.Hp == 0), "Defeat");
    }

    static bool IsCombo(JobSkill skill)
    {
        return skill.Kind == "duo" || skill.Kind == "trio" || skill.Kind == "quartet";
    }

    static void TeamSkills()
    {
        var names = new[] { "역시침 베기", "새벽의 공명", "해일을 가르는 별" };
        var kinds = new[] { "duo", "trio", "quartet" };
        for (int size = 2; size <= 4; size++)
        {
            var party = Team(3, 0, 2, 1);
            var b = new Battle(party, 2);
            Check(!b.Options.Any(IsCombo), "Novices need mastery");
            foreach (var hero in party) hero.Train(Jobs.Threshold);
            int[] mp = party.Select(h => h.Mp).ToArray();
            int choice = b.Options.FindIndex(s => s.Kind == kinds[size - 2]);
            Check(choice >= 0 && b.Options[choice].Name == names[size - 2] &&
                  b.Options.Last().Kind == "guard", "Team skill availability");
            var beat = b.Act(choice);
            Check(beat.Target == 4 && beat.Amount > 0 && beat.Effect == kinds[size - 2] &&
                  beat.Pose == "cast", "Team attack");
            for (int slot = 0; slot < 4; slot++)
                Check(mp[slot] - party[slot].Mp == (party[slot].Id < size ? 2 * size : 0), "Team MP");
            Check(b.Turn == 3 && !b.Options.Any(IsCombo), "One team attack per round");
            GuardToEnemy(b);
            Check(b.Options.Any(IsCombo), "New round clears team cooldown");
            party[3].Mp = 0;
            Check(!b.Options.Any(IsCombo), "Partner MP required");
            party[3].Mp = mp[3];
            party[3].Hp = 0;
            Check(!b.Options.Any(IsCombo), "Partner must be alive");
        }
    }

    static void Simulate(Hero[] party, int enemy, bool awakened)
    {
        var b = new Battle(party, enemy);
        for (int i = 0; i < 100 && !b.Won && !b.Lost; i++)
        {
            int slot = b.Turn;
            int action = slot == 4 ? 0 : awakened ? b.Options.FindIndex(s => s.Name == "시공참") : 2;
            if (slot < 4 && b.Options[action].Mp > party[slot].Mp) action = 0;
            var beat = b.Act(action);
            Check(beat != null && beat.Actor == slot, "Turn resolution");
            Check(b.EnemyHp >= 0 && b.EnemyHp <= b.EnemyMax &&
                  party.All(h => h.Hp >= 0 && h.Hp <= h.Stats.Hp && h.Mp >= 0), "Stat bounds");
        }
        Check(b.Won && !b.Lost && b.Act(0) == null, "Failed fight " + enemy + " " +
              string.Join(",", party.Select(h => h.Name)));
    }

    public static void Main()
    {
        Progression();
        Combat();
        TeamSkills();
        int teams = 0;
        for (int mask = 0; mask < 256; mask++)
        {
            int[] ids = Enumerable.Range(0, 8).Where(i => (mask & (1 << i)) != 0).ToArray();
            if (ids.Length != 4) continue;
            var party = Team(ids);
            Simulate(party, 0, false);
            foreach (var hero in party) MasterAll(hero);
            for (int enemy = 1; enemy <= 2; enemy++)
            {
                foreach (var hero in party) hero.Recover();
                Simulate(party, enemy, true);
            }
            teams++;
        }
        Check(teams == 70, "Party coverage");
        Console.WriteLine("PASS: 8 heroes, talents, job mastery, team attacks, defeat, 70 parties x 3 enemies");
    }
}
