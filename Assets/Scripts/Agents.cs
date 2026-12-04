using System;
using System.Collections.Generic;

namespace MahjongCore
{
    public interface IAgent { Act Choose(Game g, int seat, List<Act> legal); }

    // Baseline 1: always wins if it can, otherwise picks any legal action at random.
    public class RandomAgent : IAgent
    {
        readonly Random rng;
        public RandomAgent(int seed) { rng = new Random(seed); }
        public Act Choose(Game g, int seat, List<Act> legal)
        {
            foreach (var a in legal) if (a.Type == ActType.Win) return a;
            return legal[rng.Next(legal.Count)];
        }
    }

    // Baseline 2: keeps pairs and neighbouring tiles, discards isolated tiles, only claims wins and honor pongs.
    public class HeuristicAgent : IAgent
    {
        public Act Choose(Game g, int seat, List<Act> legal)
        {
            foreach (var a in legal) if (a.Type == ActType.Win) return a;
            if (g.Phase == Phase.Claim)
            {
                foreach (var a in legal) if (a.Type == ActType.Pong && g.LastTile >= 27) return a;
                return new Act(ActType.Pass);
            }
            var c = g.Hand[seat]; int best = -1; double bs = 1e9;
            for (int t = 0; t < 34; t++)
            {
                if (c[t] == 0) continue;
                double s = (c[t] - 1) * 10;
                if (t < 27)
                {
                    int r = t % 9, b = t - r;
                    foreach (int d in new[] { -2, -1, 1, 2 }) { int q = r + d; if (q >= 0 && q < 9) s += c[b + q] * (Math.Abs(d) == 1 ? 4 : 2); }
                    s += 2 - Math.Abs(r - 4) * 0.3;
                }
                else s -= 1;
                if (s < bs) { bs = s; best = t; }
            }
            return new Act(ActType.Discard, best);
        }
    }

    // Headless runner for your evaluation (no Unity needed).
    public static class Arena
    {
        public static int PlayOne(IAgent[] agents, Random rng)
        {
            var g = new Game(); g.Start(rng);
            while (g.Phase != Phase.Over)
                for (int s = 0; s < 4 && g.Phase != Phase.Over; s++)
                {
                    var legal = g.LegalActions(s);
                    if (legal.Count > 0) g.Apply(s, agents[s].Choose(g, s, legal));
                }
            return g.Winner; // -1 = draw game
        }

        // Subject plays every seat in rotation against three opponents. Returns win rate and 95% CI half-width.
        public static void Evaluate(Func<IAgent> subject, Func<IAgent> opponent, int games, int seed, out double winRate, out double ci)
        {
            int wins = 0;
            for (int i = 0; i < games; i++)
            {
                int seat = i % 4; var ag = new IAgent[4];
                for (int s = 0; s < 4; s++) ag[s] = s == seat ? subject() : opponent();
                if (PlayOne(ag, new Random(seed + i)) == seat) wins++;
            }
            winRate = (double)wins / games;
            ci = 1.96 * Math.Sqrt(winRate * (1 - winRate) / games);
        }
    }
}
