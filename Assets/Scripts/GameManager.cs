using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Tiles
    private List<Tile> deck;
    private List<Tile> discards;
    private Tile recentDiscard;
    [SerializeField] private GameObject tileObject;
    [SerializeField] private Transform handRect;

    // Players
    private List<Player> players;
    private Player activePlayer;


    void Start()
    {
        players = GetComponentsInChildren<Player>().ToList();
        if (players.Count > 4) Debug.LogError("There are more than 4 players!"); 

        buildDeck();
        deck.Shuffle();
        
        for (int i = 0; i < 13; ++i)
        {
            foreach (Player player in players)
            {
                player.Draw(deck.First());
                deck.Remove(deck.First());
            }
        }

        // Pick dealer
        activePlayer = players[UnityEngine.Random.Range(0, players.Count)];
        activePlayer.Draw(deck.First());
        deck.Remove(deck.First());

        // start game

        // Load player 1's hand on screen for testing
        foreach (Tile tile in players[0].GetHand())
        {
            var obj = Instantiate(tileObject, handRect);
            obj.GetComponent<TileObject>().Initialize(tile, players[0]);
        }
    }

    public void Discard(Tile tile)
    {
        discards.Add(tile);
        recentDiscard = tile;

        foreach (Transform child in handRect.GetComponentsInChildren<Transform>())
        {
            Destroy(child.gameObject);
        }
        
        //TODO: Fix this the hand doesn't show
        foreach (Tile ptile in players[0].GetHand())
        {
            

            var obj = Instantiate(tileObject, handRect);
            obj.GetComponent<TileObject>().Initialize(ptile, players[0]);
        }
    }


    void buildDeck()
    {
        deck = new();
        discards = new();

        foreach(Suit suit in Enum.GetValues(typeof(Suit)))
        {
            // Debug.Log(suit);

            foreach(Tile tile in buildSet(suit))
            {
                // Debug.Log(tile);

                if (suit is Suit.FLOWERS or Suit.SEASONS) // 1 of each flower & season
                {
                    deck.Add(tile);
                }
                else // 4 of every other tile
                {
                    for (int i = 0; i < 4; ++i)
                    {
                        deck.Add(tile);
                    }
                }
            }

            // Debug.Log(deck.Count);
        }
    }

    Tile buildTile(Suit suit, int value)
    {
        Tile tile = ScriptableObject.CreateInstance<Tile>();
        tile.Initialize(suit, value);
        return tile;
    }

    List<Tile> buildSet(Suit suit)
    {
        List<Tile> set = new();
        int max = 0;

        switch (suit)
        {
            case Suit.DOTS:
            case Suit.BAMBOO:
            case Suit.CHARACTERS:
                max = 9;
                break;

            case Suit.WINDS:
            case Suit.FLOWERS:
            case Suit.SEASONS:
                max = 4;
                break;

            case Suit.DRAGONS:
                max = 3;
                break;
        }

        for (int i = 1; i <= max; ++i)
        {
            set.Add(buildTile(suit, i));
        }

        return set;
    }
}

public static class IListExtensions {
    /// <summary>
    /// Shuffles the element order of the specified list.
    /// </summary>
    public static void Shuffle<T>(this IList<T> ts) {
        var count = ts.Count;
        var last = count - 1;
        for (var i = 0; i < last; ++i) {
            var r = UnityEngine.Random.Range(i, count);
            var tmp = ts[i];
            ts[i] = ts[r];
            ts[r] = tmp;
        }
    }
}
