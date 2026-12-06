using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Player : MonoBehaviour
{
    private GameManager manager;

    /// <summary>
    /// The player's hand.
    /// </summary>
    private List<Tile> hand = new();

    /// <summary>
    /// The player's melds.
    /// </summary>
    private List<Meld> melds = new();

    /// <summary>
    /// A dictionary of tiles the player can steal, and the meld it would form if they did so.
    ///  Key: Tile that can be stolen, Value: The meld it will form
    /// </summary>
    //private Dictionary<Tile, MeldType> canSteal = new();

    /// <summary>
    /// The selected tile, used for discarding.
    /// </summary>
    private Tile selectedTile;

    /// <summary>
    /// The most recently drawn tile.
    /// </summary>
    private Tile recentDraw;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        manager = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
    }

    /// <summary>
    /// Returns this player's hand.
    /// </summary>
    /// <returns>This player's hand.</returns>
    public List<Tile> GetHand()
    {
        return hand;
    }

    /// <summary>
    /// Returns this player's visible melds.
    /// </summary>
    /// <returns>This player's visible melds.</returns>
    public List<Meld> GetMelds()
    {
        return melds;
    }


    /// <summary>
    /// Places the tile into this player's hand.
    /// </summary>
    /// <param name="tile">The new tile given to the player.</param>
    public void Draw(Tile tile)
    {
        hand.Add(tile);
        recentDraw = tile;
        SortHand();
    }

    /// <summary>
    /// Selects a tile.
    /// </summary>
    /// <param name="tile">The tile selected from the hand.</param>
    public void SelectTile(Tile tile)
    {
        selectedTile = tile;
    }

    /// <summary>
    /// Discards the selected tile.
    /// </summary>
    public void Discard()
    {
        if (hand.Contains(selectedTile)) {
            hand.Remove(selectedTile);
            manager.Discard(selectedTile);
            selectedTile = null;
        }
        else
        {
            Debug.LogError(name + " is trying to discard a tile they do not have!");
        }
    }


    /// <summary>
    /// Steal the most recently discarded tile. Also create a new meld.
    /// </summary>
    /// <remarks>
    /// ONLY offered when you can steal a tile.
    /// </remarks>
    public void Steal()
    {
        manager.ResolveSteal(true);

        //Create a new meld and take the matching tiles out of hand
    }


    /// <summary>
    /// Pass on stealing a tile, preserving turn order.
    /// </summary>
    /// <remarks>
    /// ONLY offered when you can steal a tile.
    /// </remarks>
    public void Pass()
    {
        manager.ResolveSteal(false);
    }


    /// <summary>
    /// Checks if this player can steal the given tile.
    /// </summary>
    /// <param name="recentDiscard">The most recently discarded tile.</param>
    /// <returns>The meld that would be formed if they stole the tile. Null if they cannot steal the tile.</returns>
    // public MeldType? CanSteal(Tile recentDiscard)
    // {
    //     try
    //     {
    //         return canSteal[recentDiscard];
    //     }
    //     catch (KeyNotFoundException)
    //     {
    //         return null;
    //     }
    // }



    /// <summary>
    /// Checks the player's hand and forms melds accordingly.
    /// Also checks what can be stolen to form other melds.
    /// </summary>
    // private void FormMelds()
    // {
    //     if (hand.Count < 14) return;
    //     melds = new();
    //     canSteal = new();

    //     // Pongs & Kongs

    //     // Forms a list of all duplicates
    //     // Source - https://stackoverflow.com/a/18547390
    //     // Posted by Save, modified by community. See post 'Timeline' for change history
    //     // Retrieved 2026-11-25, License - CC BY-SA 3.0
    //     var sets = hand.GroupBy(x => x)
    //                     .Where(g => g.Count() > 1)
    //                     .Select(y => new { Tile = y.Key, Counter = y.Count() })
    //                     .ToList();

    //     Debug.Log(name + "'s pongs/kongs: " + sets.Count);

    //     foreach (var set in sets)
    //     {
    //         switch (set.Counter)
    //         {
    //             case 2: // Not a meld yet, but can now be stolen
    //                 canSteal.Add(set.Tile, MeldType.Pong);
    //                 break;
    //             case 3: // A meld, and can still be stolen to form a Kong
    //                 canSteal.Add(set.Tile, MeldType.Kong);
    //                 melds.Add(new(MeldType.Pong, false, new List<Tile> {set.Tile, set.Tile, set.Tile}));
    //                 break;
    //             case 4: // A meld, but you cannot steal any more
    //                 melds.Add(new(MeldType.Kong, false, new List<Tile> {set.Tile, set.Tile, set.Tile, set.Tile}));
    //                 break;
    //         }
    //     }

    //     // Chows

    //     // TODO: recognize runs and possible steals stemming from them
    //     //          If the player has matching suit of x and x + 1, then x - 1 and x + 2 should be stealable
    //     //          If they already have 3 in a run, they cannot steal from that run but they can steal x - 2 or x + 3 respectively
    //     //              but that does not count as an extra run.
    //     // you get it.

    //     var runs = hand.GroupBy(x => x);

    //     foreach (Tile tile in hand)
    //     {
    //         var suit = tile.GetSuit();
    //         if (suit is Suit.DOTS or Suit.BAMBOO or Suit.CHARACTERS)
    //         {
    //             int v = tile.GetValue();
    //             bool Has(int x) => hand.Any(t => t.GetSuit() == suit && t.GetValue() == x);
    //             if ((Has(v - 2) && Has(v - 1)) || (Has(v - 1) && Has(v + 1)) || (Has(v + 1) && Has(v + 2))) 
    //                 melds.Add(new(MeldType.Chow, false, new List<Tile> {tile, }));

    //                 // TODO: create the meld and place it in the melds list, make sure not to track doubles
    //         }
    //     }
    // }


    /// <summary>
    /// Sorts player hand by suit, then by tile value
    /// </summary>
    private void SortHand()
    {
        hand.Sort((a, b) =>
        {
            // First compare suits using their enum values
            int suitComparison = a.GetSuit().CompareTo(b.GetSuit());

            if (suitComparison != 0)
            {
                return suitComparison;
            }

            // If suits are same, sort by tile value
            return a.GetValue().CompareTo(b.GetValue());
        });
    }

    /// <summary>
    /// Returns true if tiles are the same
    /// </summary>
    private bool Same(Tile a, Tile b)
    {
        return a.GetSuit() == b.GetSuit() && a.GetValue() == b.GetValue();
    }

    /// <summary>
    /// Returns true if tiles are the same
    /// </summary>
    // GetStealMeld: generated with Claude (Anthropic, Claude Sonnet 5.5), Nov 30, 2026,
    // then integrated and modified by [Warren Dee]. Returns the type of Meld given a tile discarded
    public MeldType? GetStealMeld(Tile discard, bool canChow)
    {
        //bool Same(Tile a, Tile b) => a.GetSuit() == b.GetSuit() && a.GetValue() == b.GetValue();
        int numSame = hand.Count(t => Same(t, discard));
        if (numSame >= 3) return MeldType.Kong;
        if (numSame >= 2) return MeldType.Pong;

        Suit s = discard.GetSuit();
        if (canChow && (s is Suit.DOTS or Suit.BAMBOO or Suit.CHARACTERS))
        {
            int v = discard.GetValue();
            bool Has(int x) => hand.Any(t => t.GetSuit() == s && t.GetValue() == x);
            if ((Has(v - 2) && Has(v - 1)) || (Has(v - 1) && Has(v + 1)) || (Has(v + 1) && Has(v + 2)))
                return MeldType.Chow;
        }
        return null;
    }

    // Takes the meld out of the hand and records it. Returns false if the claim isn't possible.
public bool ClaimMeld(Tile discard, bool canChow)
{
    MeldType? type = GetStealMeld(discard, canChow);
    if (type == null) return false;

    List<Tile> tiles = new();

    if (type == MeldType.Chow)
    {
        Suit s = discard.GetSuit();
        int v = discard.GetValue();
        bool Has(int x) => hand.Any(t => t.GetSuit() == s && t.GetValue() == x);

        // Picks the first valid run. Letting the player choose can come later.
        int start = (Has(v - 2) && Has(v - 1)) ? v - 2
                  : (Has(v - 1) && Has(v + 1)) ? v - 1
                  : v;

        for (int x = start; x < start + 3; ++x)
            tiles.Add(x == v ? discard : TakeKind(s, x));
    }
    else
    {
        int n = type == MeldType.Kong ? 3 : 2;
        for (int i = hand.Count - 1; i >= 0 && tiles.Count < n; --i)
            if (Same(hand[i], discard)) { tiles.Add(hand[i]); hand.RemoveAt(i); }
        tiles.Add(discard);
    }

    melds.Add(new Meld(type.Value, true, tiles));
    return true;
}

private Tile TakeKind(Suit s, int value)
    {
        int i = hand.FindIndex(t => t.GetSuit() == s && t.GetValue() == value);
        Tile t = hand[i];
        hand.RemoveAt(i);
        return t;
    }

// Win on your own draw.
public bool CanWin() { return MahjongRules.IsWinningHand(hand, melds.Count); }

// Win on someone else's discard.
public bool CanWinOn(Tile discard)
    {
        hand.Add(discard);
        bool win = MahjongRules.IsWinningHand(hand, melds.Count);
        hand.Remove(discard);
        return win;
    }
}
