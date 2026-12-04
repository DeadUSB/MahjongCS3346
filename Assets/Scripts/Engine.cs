using System;
using System.Collections.Generic;

namespace MahjongCore
{
    // Tile ids: 0-8 characters, 9-17 dots, 18-26 bamboo, 27-30 winds (E S W N), 31-33 dragons (red, green, white)
    public static class Tiles
    {
        public const int Count = 34;
        public static bool IsSuit(int t) { return t < 27; }
        public static string Name(int t)
        {
            return t < 27 ? (t % 9 + 1) + new[] { "萬", "筒", "條" }[t / 9] : "東南西北中發白"[t - 27].ToString();
        }
    }

    public enum ActType { Discard, Win, Pong, Kong, Chow, ConcealedKong, AddKong, Pass }
    public enum Phase { Discard, Claim, Over }

    // Chow: Tile = lowest tile of the run. Discard/ConcealedKong/AddKong: Tile = that tile.
    public readonly struct Act
    {
        public readonly ActType Type;
        public readonly int Tile;
        public Act(ActType type, int tile = -1) { Type = type; Tile = tile; }
        public override string ToString() { return Type + (Tile >= 0 ? " " + Tiles.Name(Tile) : ""); }
    }

    public struct Meld { public ActType Kind; public int Tile; } // Kind: Chow, Pong or Kong

    // Rules: 136 tiles, no flowers, no scoring. Any complete hand (4 sets + pair) wins.
    // Flow: Phase.Discard -> current player acts. Phase.Claim -> every other player answers (Pass/Win/Pong/Kong/Chow).
    public class Game
    {
        public int[][] Hand = new int[4][];            // concealed tile counts (includes the just-drawn tile)
        public List<Meld>[] Melds = new List<Meld>[4];
        public List<int>[] Discards = new List<int>[4];
        public List<int> Wall = new List<int>();
        public Phase Phase;
        public int Turn, Drawn = -1, LastTile = -1, LastFrom = -1, Winner = -1;
        public bool SelfDraw;
        public Dictionary<int, Act> Responses = new Dictionary<int, Act>();

        public Game()
        {
            for (int s = 0; s < 4; s++) { Hand[s] = new int[34]; Melds[s] = new List<Meld>(); Discards[s] = new List<int>(); }
        }

        public void Start(Random rng)
        {
            for (int t = 0; t < 34; t++) for (int k = 0; k < 4; k++) Wall.Add(t);
            Shuffle(Wall, rng);
            for (int s = 0; s < 4; s++) for (int i = 0; i < 13; i++) Hand[s][Pop()]++;
            Draw(0);
        }

        public static void Shuffle(List<int> a, Random rng)
        {
            for (int i = a.Count - 1; i > 0; i--) { int j = rng.Next(i + 1); int x = a[i]; a[i] = a[j]; a[j] = x; }
        }

        int Pop() { int t = Wall[Wall.Count - 1]; Wall.RemoveAt(Wall.Count - 1); return t; }

        void Draw(int s)
        {
            Turn = s;
            if (Wall.Count == 0) { Phase = Phase.Over; Winner = -1; return; } // draw game
            Drawn = Pop(); Hand[s][Drawn]++; Phase = Phase.Discard;
        }

        bool HasPong(int s, int t)
        {
            foreach (var m in Melds[s]) if (m.Kind == ActType.Pong && m.Tile == t) return true;
            return false;
        }

        public List<Act> LegalActions(int seat)
        {
            var r = new List<Act>(); var h = Hand[seat];
            if (Phase == Phase.Discard && seat == Turn)
            {
                if (Drawn >= 0 && IsComplete(seat)) r.Add(new Act(ActType.Win));
                for (int t = 0; t < 34; t++)
                {
                    if (h[t] == 0) continue;
                    r.Add(new Act(ActType.Discard, t));
                    if (h[t] == 4) r.Add(new Act(ActType.ConcealedKong, t));
                    else if (HasPong(seat, t)) r.Add(new Act(ActType.AddKong, t));
                }
            }
            else if (Phase == Phase.Claim && seat != LastFrom && !Responses.ContainsKey(seat))
            {
                int t = LastTile;
                r.Add(new Act(ActType.Pass));
                h[t]++; bool w = IsComplete(seat); h[t]--;
                if (w) r.Add(new Act(ActType.Win));
                if (h[t] >= 3) r.Add(new Act(ActType.Kong));
                if (h[t] >= 2) r.Add(new Act(ActType.Pong));
                if (seat == (LastFrom + 1) % 4 && t < 27)
                {
                    int rk = t % 9, b = t - rk;
                    for (int lo = Math.Max(0, rk - 2); lo <= Math.Min(6, rk); lo++)
                    {
                        bool ok = true;
                        for (int k = 0; k < 3; k++) { int x = b + lo + k; if (x != t && h[x] == 0) ok = false; }
                        if (ok) r.Add(new Act(ActType.Chow, b + lo));
                    }
                }
            }
            return r;
        }

        // Does not validate: pass only actions returned by LegalActions.
        public void Apply(int seat, Act a)
        {
            if (Phase == Phase.Discard)
            {
                var h = Hand[seat];
                switch (a.Type)
                {
                    case ActType.Discard:
                        h[a.Tile]--; Discards[seat].Add(a.Tile); LastTile = a.Tile; LastFrom = seat; Drawn = -1; BeginClaim(); break;
                    case ActType.Win: Winner = seat; SelfDraw = true; Phase = Phase.Over; break;
                    case ActType.ConcealedKong:
                        h[a.Tile] -= 4; Melds[seat].Add(new Meld { Kind = ActType.Kong, Tile = a.Tile }); Draw(seat); break;
                    case ActType.AddKong:
                        h[a.Tile]--;
                        for (int i = 0; i < Melds[seat].Count; i++)
                            if (Melds[seat][i].Kind == ActType.Pong && Melds[seat][i].Tile == a.Tile)
                                Melds[seat][i] = new Meld { Kind = ActType.Kong, Tile = a.Tile };
                        Draw(seat); break;
                }
            }
            else if (Phase == Phase.Claim)
            {
                Responses[seat] = a;
                if (Responses.Count == 3) Resolve();
            }
        }

        void BeginClaim()
        {
            Phase = Phase.Claim; Responses.Clear();
            for (int s = 0; s < 4; s++)
                if (s != LastFrom && LegalActions(s).Count == 1) Responses[s] = new Act(ActType.Pass); // only Pass possible
            if (Responses.Count == 3) Resolve();
        }

        // Priority: Win > Pong/Kong > Chow > everyone passes.
        void Resolve()
        {
            int from = LastFrom, t = LastTile;
            for (int k = 1; k < 4; k++)
            {
                int s = (from + k) % 4;
                if (Responses[s].Type == ActType.Win)
                {
                    Winner = s; SelfDraw = false; Hand[s][t]++; Discards[from].RemoveAt(Discards[from].Count - 1); Phase = Phase.Over; return;
                }
            }
            for (int k = 1; k < 4; k++) { int s = (from + k) % 4; var a = Responses[s]; if (a.Type == ActType.Pong || a.Type == ActType.Kong) { TakeClaim(s, a); return; } }
            for (int k = 1; k < 4; k++) { int s = (from + k) % 4; var a = Responses[s]; if (a.Type == ActType.Chow) { TakeClaim(s, a); return; } }
            Draw((from + 1) % 4);
        }

        void TakeClaim(int s, Act a)
        {
            int from = LastFrom, t = LastTile; var h = Hand[s];
            Discards[from].RemoveAt(Discards[from].Count - 1);
            if (a.Type == ActType.Pong) { h[t] -= 2; Melds[s].Add(new Meld { Kind = ActType.Pong, Tile = t }); }
            else if (a.Type == ActType.Kong) { h[t] -= 3; Melds[s].Add(new Meld { Kind = ActType.Kong, Tile = t }); }
            else { for (int k = 0; k < 3; k++) if (a.Tile + k != t) h[a.Tile + k]--; Melds[s].Add(new Meld { Kind = ActType.Chow, Tile = a.Tile }); }
            Turn = s; Drawn = -1;
            if (a.Type == ActType.Kong) Draw(s); else Phase = Phase.Discard;
        }

        // ---- win check: (4 - melds) sets + 1 pair ----
        public bool IsComplete(int seat)
        {
            var c = Hand[seat]; int sets = 4 - Melds[seat].Count;
            for (int i = 0; i < 34; i++)
                if (c[i] >= 2) { c[i] -= 2; bool ok = Decomp(c, sets); c[i] += 2; if (ok) return true; }
            return false;
        }

        static bool Decomp(int[] c, int n)
        {
            int i = 0; while (i < 34 && c[i] == 0) i++;
            if (i == 34) return n == 0;
            if (n == 0) return false;
            if (c[i] >= 3) { c[i] -= 3; bool ok = Decomp(c, n - 1); c[i] += 3; if (ok) return true; }
            if (i < 27 && i % 9 <= 6 && c[i + 1] > 0 && c[i + 2] > 0)
            {
                c[i]--; c[i + 1]--; c[i + 2]--; bool ok = Decomp(c, n - 1); c[i]++; c[i + 1]++; c[i + 2]++; if (ok) return true;
            }
            return false;
        }

        // ---- helpers for Monte Carlo agents ----
        public Game Clone()
        {
            var g = new Game();
            for (int s = 0; s < 4; s++)
            {
                Array.Copy(Hand[s], g.Hand[s], 34); g.Melds[s].AddRange(Melds[s]); g.Discards[s].AddRange(Discards[s]);
            }
            g.Wall.AddRange(Wall);
            g.Phase = Phase; g.Turn = Turn; g.Drawn = Drawn; g.LastTile = LastTile; g.LastFrom = LastFrom; g.Winner = Winner; g.SelfDraw = SelfDraw;
            foreach (var kv in Responses) g.Responses[kv.Key] = kv.Value;
            return g;
        }

        // Replace everything 'me' cannot see (opponent hands + wall) with a random consistent guess.
        // Call on a Clone(), then roll the clone forward with a fast policy.
        public void Determinize(int me, Random rng)
        {
            var seen = new int[34];
            for (int t = 0; t < 34; t++) seen[t] += Hand[me][t];
            for (int s = 0; s < 4; s++)
            {
                foreach (var m in Melds[s])
                {
                    if (m.Kind == ActType.Chow) { seen[m.Tile]++; seen[m.Tile + 1]++; seen[m.Tile + 2]++; }
                    else seen[m.Tile] += m.Kind == ActType.Pong ? 3 : 4;
                }
                foreach (int d in Discards[s]) seen[d]++;
            }
            var pool = new List<int>();
            for (int t = 0; t < 34; t++) for (int k = 0; k < 4 - seen[t]; k++) pool.Add(t);
            Shuffle(pool, rng);
            int idx = 0;
            for (int s = 0; s < 4; s++)
            {
                if (s == me) continue;
                int n = 0; for (int t = 0; t < 34; t++) n += Hand[s][t];
                Array.Clear(Hand[s], 0, 34);
                for (int i = 0; i < n; i++) Hand[s][pool[idx++]]++;
            }
            Wall.Clear();
            while (idx < pool.Count) Wall.Add(pool[idx++]);
        }
    }
}
