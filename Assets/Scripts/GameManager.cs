using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro; // FOR TESTING
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private UIManager uiManager;

        // Tile related variables

    /// <summary>
    /// The deck of tiles for the game.
    /// </summary>
    private List<Tile> deck;

    private List<Tile> fullDeck; //A fixed list of every tile in the game, used for monte carlo

    /// <summary>
    /// All tiles discarded by players.
    /// </summary>
    private List<Tile> discards;

    /// <summary>
    /// The most recently discarded tile.
    /// </summary>
    private Tile recentDiscard;


        // Player related variables

    /// <summary>
    /// List of players.
    /// </summary>
    private List<Player> players;

    /// <summary>
    /// The index of the active player in List players.
    /// </summary>
    private int activePlayer;

    /// <summary>
    /// Whether the game is over or not.
    /// </summary>
    private bool gameOver = false;


        // VARIABLES FOR TESTING: REMOVE LATER
    [Header("TESTING VARIABLES")]
    [SerializeField] private bool testing = false;
    [SerializeField] private GameObject tileObject;
    [SerializeField] private Transform handRect;
    [SerializeField] private TextMeshProUGUI activePlayerLabel;
    [SerializeField] private TextMeshProUGUI recentDiscardLabel;
    [SerializeField] private bool rigWinOnDiscard = false;

    [ContextMenu("Test win check")]
    private void TestWinCheck()
    {
        var hand = new List<Tile>();
        void Put(Suit s, int v, int n = 1) { for (int i = 0; i < n; ++i) hand.Add(buildTile(s, v)); }

        Put(Suit.DOTS, 1); Put(Suit.DOTS, 2); Put(Suit.DOTS, 3);
        Put(Suit.DOTS, 4); Put(Suit.DOTS, 5); Put(Suit.DOTS, 6);
        Put(Suit.BAMBOO, 7, 3);
        Put(Suit.CHARACTERS, 2, 3);
        Put(Suit.CHARACTERS, 5, 2);

        Debug.Log("14 tiles: " + MahjongRules.IsWinningHand(hand, 0) + " (expect True)");
        hand.RemoveAt(hand.Count - 1);
        Debug.Log("13 tiles: " + MahjongRules.IsWinningHand(hand, 0) + " (expect False)");
    }

    [Header("Testing")]
    [SerializeField] private bool rigWinningHand = false;

    // Takes one copy of a tile out of the deck and returns it (null if none are left)
    private Tile TakeFromDeck(Suit suit, int value)
    {
        Tile t = deck.Find(x => x.GetSuit() == suit && x.GetValue() == value);
        if (t != null) deck.Remove(t);
        return t;
    }

    // Gives the player 13 tiles that need exactly one more tile to win: the 5 of characters.
    private void RigHand(Player p)
    {
        (Suit, int)[] tiles =
        {
            (Suit.DOTS, 1), (Suit.DOTS, 2), (Suit.DOTS, 3),                      // run
            (Suit.DOTS, 4), (Suit.DOTS, 5), (Suit.DOTS, 6),                      // run
            (Suit.BAMBOO, 7), (Suit.BAMBOO, 7), (Suit.BAMBOO, 7),               // triplet
            (Suit.CHARACTERS, 2), (Suit.CHARACTERS, 2), (Suit.CHARACTERS, 2),    // triplet
            (Suit.CHARACTERS, 5)                                                 // half of the pair
        };
        foreach (var (suit, value) in tiles) p.Draw(TakeFromDeck(suit, value));
    }


    void Start()
    {
        uiManager = GameObject.FindGameObjectWithTag("UIController").GetComponent<UIManager>();

        // All players will be children of the game manager
        players = GetComponentsInChildren<Player>().ToList();
        if (players.Count > 4) Debug.LogError("There are more than 4 players!"); 

        // Prepare the deck
        buildDeck();
        fullDeck = new List<Tile>(deck);
        deck.Shuffle();
        
        if (rigWinningHand || rigWinOnDiscard) RigHand(players[0]);            // NEW: before the normal deal

        // Every player begins by drawing 13 tiles.
        for (int i = 0; i < 13; ++i)
        {
            foreach (Player player in players)
            {
                if ((rigWinningHand || rigWinOnDiscard) && player == players[0]) continue;   // NEW: already has its 13
                Draw(player);
            }
        }

        // We are player 1 (players[0])
        uiManager.UpdateDiscards(discards);
        uiManager.HideOptions();

        // Pick dealer at random, unless we are testing
        // dealer: player 1 for the draw test, player 2 for the discard test
        activePlayer = rigWinOnDiscard ? 1 : rigWinningHand ? 0 : UnityEngine.Random.Range(0, players.Count);
        activePlayerLabel.text = "player: " + (activePlayer+1);

        Tile five = null;
        if (rigWinningHand || rigWinOnDiscard) { five = TakeFromDeck(Suit.CHARACTERS, 5); deck.Insert(0, five); }

        Draw(players[activePlayer]); // Dealer must draw an extra tile to discard
        Debug.Log($"[RIG] dealer={activePlayer} p1 tiles={players[0].GetHand().Count} canWin={players[0].CanWin()}");
        Debug.Log($"[RIG] rig={rigWinningHand} dealer={activePlayer} p1 hand ({players[0].GetHand().Count}): "
        + string.Join(", ", players[0].GetHand().Select(t => t.ToString())));

        // Update UI
        players[1].GetComponent<AIPlayer>().info.UpdateUI();
        players[2].GetComponent<AIPlayer>().info.UpdateUI();
        players[3].GetComponent<AIPlayer>().info.UpdateUI();

        if (activePlayer != 0)
        {
            var plr = players[activePlayer];
            Tile discard = plr.GetComponent<AIPlayer>().ChooseNextMove(plr.GetHand(), discards, fullDeck);
            plr.SelectTile(discard);
            plr.Discard();
        }
        else
        {
            uiManager.UpdateHand(players[0]);
            if (players[0].CanWin()) { EndGame(players[0]); return; }   // NEW
            uiManager.ShowOptions(true, false, false);
        }

            // -- EVERYTHING BELOW HERE IS FOR TESTING -- 
        if (testing)
        {
            foreach (Tile tile in players[activePlayer].GetHand())
            {
                var obj = Instantiate(tileObject, handRect);
                obj.GetComponent<TileObject>().Initialize(tile, players[activePlayer]);
            }

        }
    }

    /// <summary>
    /// Draws a tile from the deck and gives it to the player.
    /// </summary>
    /// <param name="player">The player drawing a new tile.</param>
    /// <param name="fromEndOfDeck">If true, take the tile from the end instead of the front of the deck.</param>
    public void Draw(Player player, bool fromEndOfDeck = false)
    {
        if (deck.Count == 0)
        {
            EndGame() ; // Deck is empty, game is a tie
            return;
        } 

        if (fromEndOfDeck)
        {
            player.Draw(deck.Last());
            deck.Remove(deck.Last());
        }
        else
        {
            player.Draw(deck.First());
            deck.Remove(deck.First());
        }
    }

    /// <summary>
    /// Whether the active player is able to steal or not.
    /// </summary>
    private bool waitingForSteal;
    /// <summary>
    /// Whether the active player has chosen which type of steal
    /// </summary>
    private bool stealChosen;

    /// <summary>
    /// Discards the given tile and ends the current turn.
    /// </summary>
    /// <param name="tile">The tile being discarded</param>
    public void Discard(Tile tile)
    {
        if (gameOver) return;

        // Puts the discarded tile in the discards pile
        discards.Add(tile);

        // Sets the new recent discard for stealing
        recentDiscard = tile;
        uiManager.RefreshAll(players[0], discards);
        players[1].GetComponent<AIPlayer>().info.UpdateUI();
        players[2].GetComponent<AIPlayer>().info.UpdateUI();
        players[3].GetComponent<AIPlayer>().info.UpdateUI();

        StartCoroutine(EndTurn(activePlayer)); // End the current turn and move to the next player.



            // -- EVERYTHING BELOW HERE IS FOR TESTING -- 
        if (testing)
        {
            recentDiscardLabel.text = "Discarded: " + recentDiscard.ToString();
        }
    }

    /// <summary>
    /// Ends the current turn.
    /// </summary>
    /// <param name="discarder">Index of the player who just discarded.</param>
    // EndTurn: generated with Claude (Anthropic, Claude Sonnet 5.5), Nov 30, 2026,
    // then integrated and modified by [Warren Dee]. Pauses the turn chain to wait for the human's Steal/Pass choice.
    private IEnumerator EndTurn(int discarder)
    {
        Debug.Log($"[EndTurn] discarder={discarder} tile={recentDiscard}");
        yield return new WaitForSeconds(0.6f);   //Pause coroutine for a bit so bot turns are readable
        
        //Check if any players can win
        for (int k = 1; k < players.Count; ++k)
        {
            
            Player p = players[(discarder + k) % players.Count];
            
            // inside the for loop, before the if:
            Debug.Log($"[EndTurn] player {(discarder + k) % players.Count} tiles={p.GetHand().Count} canWinOn={p.CanWinOn(recentDiscard)}");
            //If player can win, end the game
            if (p.CanWinOn(recentDiscard)) { EndGame(p); yield break; }
        }
        
        uiManager.HideOptions();// Player can't do anything on their turn

        //Check if player can steal
        if (CheckForSteal(discarder).Contains(players[0]))
        {
            stealChosen = false;//Reset selection
            waitingForSteal = true;
            uiManager.ShowOptions(false, true, true);
            yield return new WaitUntil(() => !waitingForSteal);   // waits for Steal or Pass
            uiManager.HideOptions();

            if (stealChosen)
            {
                discards.RemoveAt(discards.Count - 1);            // the tile leaves the pile
                players[0].ClaimMeld(recentDiscard, (discarder+1)%players.Count == 0);//Claim the meld
                recentDiscard = null;
                activePlayer = 0;
                uiManager.UpdateDiscards(discards);
                uiManager.UpdateHand(players[0]);
                uiManager.ShowOptions(true, false, false);        // now you must discard
                yield break;
            }
        }

        // TODO: check if the player has won

        NextTurn();
    }

    /// <summary>
    /// Resolves a steal or a pass.
    /// </summary>
    /// <param name="steal">True if player is stealing. False if player is passing.</param>
    public void ResolveSteal(bool steal)
    {
        if (!waitingForSteal) return;
        stealChosen = steal;
        waitingForSteal = false;
    }

    /// <summary>
    /// Gives the most recent discard to the player that called the steal.
    /// Sets the active turn to the player.
    /// </summary>
    /// <param name="player">The player stealing the recent discard.</param>
    // public void Steal(Player player)
    // {
    //     player.Draw(recentDiscard);
    //     activePlayer = players.IndexOf(player);
    // }

    /// <summary>
    /// Checks if any players can steal the recent discard.
    /// </summary>
    /// <param name="discarder">The player who discarded.</param>
    /// <remarks>
    /// <i>Could we implement this as a Coroutine?</i>
    /// </remarks>
    private List<Player> CheckForSteal(int discarder)
    {
        List<Player> stealers = new();
        for(int i = 0; i < players.Count; ++i)
        {
            if(i == discarder) continue;//Discarder can't steal from themselves silly
                bool isNext = i == (discarder+1) % players.Count;//
           // TODONE^^^: check the tile in question was discarded by the player on their left
            
            
            if(players[i].GetStealMeld(recentDiscard, isNext) != null)
            {
                stealers.Add(players[i]);
            }
                // Propose the option of stealing to the player.

                // If they want to steal, set the activePlayer to their position in the list.
                //   Give stolen tile to the player. They now must discard a tile.

                // If they do not want to steal, we progress turn order as normal.

                //Debug.Log(players[i] + " can steal " + recentDiscard + " to form a " + steal);
                //stealers.Add(players[i]);
        }

        return stealers;
    }


    // TODO: maybe figure out a better way to handle game state and the current player's turn

    /// <summary>
    /// Moves on to the next player's turn. (NOTE: Doesn't check for steals anymore, EndTurn does that now.)
    /// </summary>
    private void NextTurn()
    {
        //If the deck is empty there is no more game :(
        if (deck.Count == 0) {
            EndGame(); return; 
        }

        //Move on to the next player's tern
        activePlayer = (activePlayer + 1) % 4;
        activePlayerLabel.text = "player: " + (activePlayer + 1);
        Draw(players[activePlayer]);

        //Auto declare win if the active player draws into a win
        if (players[activePlayer].CanWin()) { EndGame(players[activePlayer]); return; }
        uiManager.UpdateDiscards(discards);

        if (activePlayer != 0)  // Here is where the AI makes their move
        {   // The greatest AI to ever exist
            var plr = players[activePlayer];
            Tile discard = plr.GetComponent<AIPlayer>().ChooseNextMove(plr.GetHand(), discards, fullDeck);
            plr.SelectTile(discard);
            //plr.SelectTile(rigWinOnDiscard ? five : plr.GetHand().Last());
            plr.Discard();
        }
        else
        {
            Debug.Log("Your turn again!");
            uiManager.UpdateHand(players[0]);
            uiManager.ShowOptions(true, false, false);
        }

            // -- EVERYTHING BELOW HERE IS FOR TESTING -- 
        if (testing)
        {
            foreach (Transform child in handRect.GetComponentsInChildren<Transform>())
            {
                if (child == handRect) continue;
                Destroy(child.gameObject);
            }
            
            foreach (Tile ptile in players[activePlayer].GetHand())
            {
                var obj = Instantiate(tileObject, handRect);
                obj.GetComponent<TileObject>().Initialize(ptile, players[activePlayer]);
            }

            activePlayerLabel.text = "player: " + activePlayer;
        }
    }

    /// <summary>
    /// Ends the game with the given player as the winner.
    /// If null, the game is a draw.
    /// </summary>
    /// <param name="winner">The winner of the game. If null, the game is a draw.</param>
    private void EndGame(Player winner=null)
    {
        // TODO: Proper game-end logic, though this will likely be solved in the UI.

        //gameOver = true;
        string msg = winner == null ? "Draw game!" : winner.name + " wins!";
        Debug.Log(msg);
        uiManager.HideOptions();
        uiManager.PopupScreen(msg);      // popupPanel and popupText must be assigned in UIManager's Inspector
    }


    /// <summary>
    /// Populates the deck by creating every tile and adding it 4 times
    /// </summary>
    void buildDeck()
    {
        deck = new();
        discards = new();

        foreach(Suit suit in Enum.GetValues(typeof(Suit)))
        {
            foreach(Tile tile in buildSet(suit))
            {
                if (suit is Suit.FLOWERS or Suit.SEASONS) // 1 of each flower & season
                {
                    //deck.Add(tile); --Nothing handles flowers or seasons so I'm going to skip them for now
                    //- Warren

                    continue;
                }
                else // 4 of every other tile
                {
                    for (int i = 0; i < 4; ++i)
                    {
                        deck.Add(tile);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Returns the player that is currently playing their turn.
    /// </summary>
    /// <returns>players[activePlayer]</returns>
    public Player GetActivePlayer()
    {
        return players[activePlayer];
    }

    public Tile GetRecentDiscard()
    {
        return recentDiscard;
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
