using System.Collections.Generic;

// Pure rules helpers. Uses the existing Tile/Suit classes without modifying them.
public static class MahjongRules
{
    // Maps a tile to 0-33: 0-8 dots, 9-17 bamboo, 18-26 characters, 27-30 winds, 31-33 dragons.
    // Flowers and seasons return -1 (bonus tiles are not part of sets or the pair).
    public static int Index(Tile t)
    {
        int v = t.GetValue() - 1;
        switch (t.GetSuit())
        {
            case Suit.DOTS:       return v;
            case Suit.BAMBOO:     return 9 + v;
            case Suit.CHARACTERS: return 18 + v;
            case Suit.WINDS:      return 27 + v;
            case Suit.DRAGONS:    return 31 + v;
            default:              return -1;
        }
    }

    // How many of each kind the hand holds. This replaces GroupBy.
    public static int[] Count(List<Tile> hand)
    {
        int[] c = new int[34];
        foreach (Tile t in hand)
        {
            int i = Index(t);
            if (i >= 0) c[i]++;
        }
        return c;
    }

    // True if the hand is complete: (4 - meldCount) sets plus one pair.
    // meldCount = melds already claimed and moved out of the hand.
    // To test a win off a discard, add the discard to the hand first and remove it afterwards.
    public static bool IsWinningHand(List<Tile> hand, int meldCount)
    {
        int[] c = Count(hand);
        int sets = 4 - meldCount;

        int total = 0;
        foreach (int n in c) total += n;
        if (total != sets * 3 + 2) return false;       // wrong number of tiles, e.g. 13 instead of 14

        for (int pair = 0; pair < 34; ++pair)
        {
            if (c[pair] < 2) continue;
            c[pair] -= 2;                               // try this tile kind as the pair
            bool ok = CanFormSets(c, sets);
            c[pair] += 2;                               // put it back and try the next
            if (ok) return true;
        }
        return false;
    }

    // Can the counted tiles be split into exactly n triplets/runs?
    // Idea: the lowest remaining tile has nothing smaller left, so it must be in a triplet or
    // in a run that starts with it. Try each, and undo the choice if it leads nowhere (backtracking).
    private static bool CanFormSets(int[] c, int n)
    {
        int i = 0;
        while (i < 34 && c[i] == 0) ++i;               // lowest tile still unused
        if (i == 34) return n == 0;                    // nothing left: success only if we needed no more sets
        if (n == 0) return false;                      // tiles left over but no sets allowed

        // Option 1: a triplet of tile i
        if (c[i] >= 3)
        {
            c[i] -= 3;
            bool ok = CanFormSets(c, n - 1);
            c[i] += 3;
            if (ok) return true;
        }

        // Option 2: a run i, i+1, i+2 (suits only; i % 9 <= 6 stops it wrapping into the next suit)
        if (i < 27 && i % 9 <= 6 && c[i + 1] > 0 && c[i + 2] > 0)
        {
            c[i]--; c[i + 1]--; c[i + 2]--;
            bool ok = CanFormSets(c, n - 1);
            c[i]++; c[i + 1]++; c[i + 2]++;
            if (ok) return true;
        }

        return false;
    }
}