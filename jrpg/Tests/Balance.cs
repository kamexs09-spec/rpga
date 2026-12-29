using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

// Compile this entry point with Jobs.cs, Hero.cs and Battle.cs.
// Each of the 70 parties plays in character ID order, without relics or job changes.
static class Balance
{
    enum Strategy { Attack, Skill, Combo }

    sealed class Result
    {
        public bool Won;
        public int Rounds, Alive, Combos;
        public double Hp;
    }

    static int Choose(Battle fight, Strategy strategy)
    {
        if (fight.Turn == 4 || strategy == Strategy.Attack) return 0;
        var options = fight.Options;
        if (strategy == Strategy.Combo)
        {
            foreach (string kind in new[] { "quartet", "trio", "duo" })
            {
                int combo = options.FindIndex(s => s.Kind == kind);
                if (combo >= 0) return combo;
            }
        }
        int hit = options.FindIndex(s => s.Name == "힘껏 치기");
        if (hit < 0) throw new InvalidOperationException("Missing novice skill");
        return fight.Party[fight.Turn].Mp >= options[hit].Mp ? hit : 0;
    }

    static Result Play(int[] ids, int enemy, Strategy strategy, int difficulty)
    {
        var party = ids.Select(id => new Hero(id)).ToArray();
        if (strategy == Strategy.Combo)
        {
            foreach (var hero in party)
            {
                hero.Train(Jobs.Threshold);
                hero.Recover();
            }
        }
        int startingHp = party.Sum(h => h.Hp);
        var fight = new Battle(party, enemy) { Difficulty=difficulty };
        int combos = 0;
        for (int step = 0; !fight.Won && !fight.Lost; step++)
        {
            if (step >= 500) throw new InvalidOperationException("Battle stalled");
            var beat = fight.Act(Choose(fight, strategy));
            if (beat == null) throw new InvalidOperationException("Unexpected rejected action");
            if (beat.Effect == "duo" || beat.Effect == "trio" || beat.Effect == "quartet") combos++;
        }
        return new Result {
            Won = fight.Won, Rounds = fight.Round, Alive = party.Count(h => h.Hp > 0),
            Hp = 100.0 * party.Sum(h => h.Hp) / startingHp, Combos = combos
        };
    }

    public static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Console.WriteLine("All results include losses. HP = remaining / starting party HP.");
        Console.WriteLine("Combo = novice mastery, largest available combo, otherwise Skill. Used = parties using a combo.");
        Console.WriteLine("ID Strategy     Wins   Rate   AvgR MaxR Alive     HP Used | Initial four   R Alive     HP Combos");
        for(int difficulty=0; difficulty<3; difficulty++)
        for (int enemy = 0; enemy <= 2; enemy++)
        foreach (Strategy strategy in Enum.GetValues(typeof(Strategy)))
        {
            var teams = new List<Result>();
            for (int mask = 0; mask < 256; mask++)
            {
                var ids = Enumerable.Range(0, 8).Where(i => (mask & (1 << i)) != 0).ToArray();
                if (ids.Length == 4) teams.Add(Play(ids, enemy, strategy,difficulty));
            }
            if (teams.Count != 70) throw new InvalidOperationException("Missing party combinations");
            int wins = teams.Count(t => t.Won);
            if (difficulty<=1 && strategy==Strategy.Skill && wins<70)
                throw new InvalidOperationException("Novice skill progression regression");
            Console.Write(new[]{"Easy   ","Normal ","Hard   "}[difficulty]);
            var first = teams[0]; // Mask 15 = Ian, Sera, Loen and Nia.
            Console.WriteLine("{0,2} {1,-9} {2,3}/70 {3,5:F1}% {4,6:F2} {5,4} {6,5:F2} {7,5:F1}% {8,4} | {9,12} {10,3} {11,5} {12,5:F1}% {13,6}",
                enemy, strategy, wins, 100.0 * wins / teams.Count, teams.Average(t => t.Rounds),
                teams.Max(t => t.Rounds), teams.Average(t => t.Alive), teams.Average(t => t.Hp),
                teams.Count(t => t.Combos > 0), first.Won ? "WIN" : "LOSS", first.Rounds,
                first.Alive, first.Hp, first.Combos);
        }
    }
}
