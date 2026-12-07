using System.Collections.Generic;
using UnityEngine;

public class AIPlayer : MonoBehaviour
{
    private int searchDepth = 2;
    private int searchWidth = 12;//How many tiles to consider for each level of the search tree. 

    private int defaultNumberedScore = 500;
    private int oneOrNineDeduction = 100;
    private int defaultNonNumberedScore = 300;
    private int missingTileOfTypeDeduction = 110;

    private int oneNineNeighbourDeduction = 12;
    private int twoEightNeighbourDeduction = 9;
    private int defaultNeighbourDeduction = 6;

    [HideInInspector] public PlayerInformation info;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private List<Tile> UnseenTiles(List<Tile> hand, List<Tile> discardPile, List<Tile> fullDeck) //returns a list of tiles that have not been seen yet by this player. 
    {
        List<Tile> unseen = new List<Tile>(fullDeck);

        foreach (Tile t in hand)
        {
            unseen.Remove(t);
        }
        foreach (Tile t in discardPile)
        {
            unseen.Remove(t);
        }
        return unseen;
    }


    private Tile GreedyDiscard(List<Tile> hand, List<Tile> discardPile)
    {
        if (hand.Count == 0)
            throw new System.ArgumentException("Cannot discard from an empty hand.", nameof(hand));

        Tile bestDiscard = hand[0];
        int bestScore = int.MinValue;

        for (int i = 0; i < hand.Count; i++)
        {
            Tile candidate = hand[i];

            var remainingHand = new List<Tile>(hand);
            remainingHand.RemoveAt(i);

            var updatedDiscards = new List<Tile>(discardPile) { candidate };
            int score = ScoreHand(remainingHand, updatedDiscards);

            if (score > bestScore)
            {
                bestScore = score;
                bestDiscard = candidate;
            }
        }

        return bestDiscard;
    }
    public Tile ChooseNextMove(List<Tile> hand, List<Tile> discardPile, List<Tile> fullDeck)
    {
        List<Tile> unseen = UnseenTiles(hand, discardPile, fullDeck);
        if (searchDepth == 0 || unseen.Count == 0|| searchWidth==0)
        {
            return GreedyDiscard(hand, discardPile);
        }

        List<Tile>[] futureStates = new List<Tile>[searchWidth];

        for(int i =0; i < searchWidth; i++)
        {
            List<Tile> drawPool = new List<Tile>(unseen);
            List<Tile> draws = new List<Tile>();


            for(int j = 0; j < searchDepth; j++)
            {
                if (drawPool.Count == 0)
                    break;
                int randomIndex = Random.Range(0, drawPool.Count);
                Tile drawnTile = drawPool[randomIndex];
                draws.Add(drawnTile);
                drawPool.RemoveAt(randomIndex);
            }
            futureStates[i] = draws;
        }

        Tile bestDiscard = hand[0];
        int bestScore = -67676767;

        for(int i =0; i < hand.Count; i++)
        {
            Tile candidateTile = hand[i];
            List<Tile> restOfHand = new List<Tile>(hand);
            restOfHand.RemoveAt(i);

            List<Tile> nextDiscard = new List<Tile>(discardPile);
            nextDiscard.Add(candidateTile);
            int score = MonteCarloSearch(restOfHand, nextDiscard, futureStates);
            if(score > bestScore)
            {
                bestScore = score;
                bestDiscard = candidateTile;
            }
        }
        return bestDiscard;
    }

    private int MonteCarloSearch(List<Tile> hand, List<Tile> discardPile, List<Tile>[] futureStates)
    {
        const int winningScore = 676767; //winning hands should be worth a shit tonne
        int totalScore = 0;
        foreach (List<Tile> draws in futureStates)
        {
            List<Tile> simulatedHand = new List<Tile>(hand);
            List<Tile> simulatedDiscards = new List<Tile>(discardPile);

            bool winning = false;
            foreach (Tile draw in draws)
            {
                simulatedHand.Add(draw);
                if(WinningHand(simulatedHand))
                {
                    winning = true;
                    break;
                }
                Tile discard = GreedyDiscard(simulatedHand, simulatedDiscards);
                simulatedHand.Remove(discard);
                simulatedDiscards.Add(discard);
            }
            totalScore += winning ? winningScore : ScoreHand(simulatedHand, simulatedDiscards);
        }
        return totalScore;
    }

    private int ScoreHand(List<Tile> hand, List<Tile> dP) //Scores a given hand
    {
        int score = 0;
        foreach(Tile t in hand) //Default scoring : numbered suits > dragon  winds, seasons, flowers
        {
            int tileScore = 0;
            int value = t.GetValue();
            bool numbered = t.GetSuit() is Suit.DOTS or Suit.BAMBOO or Suit.CHARACTERS;
            int tilesDiscardedOfType = CountTilesOfType(dP, t.GetSuit(), value);
            int handTilesOfType = CountTilesOfType(hand, t.GetSuit(), value);
            if (numbered) //Dots, Bamboo, characters are the suits that have numbers. Default score 500
            {
                bool oneOrNine = (value == 1 || value == 9);
                tileScore = oneOrNine ? defaultNumberedScore-oneOrNineDeduction:defaultNumberedScore;
                

                if(value == 1) //lower value based on discarded number neighbours
                {
                    tileScore -= oneNineNeighbourDeduction*(CountTilesOfType(dP, t.GetSuit(), 2) + CountTilesOfType(dP, t.GetSuit(), 3));
                }
                else if(value == 9)
                {
                    tileScore -= oneNineNeighbourDeduction * (CountTilesOfType(dP, t.GetSuit(), 8) + CountTilesOfType(dP, t.GetSuit(), 7));
                }
                else if(value ==2 || value ==8)
                {
                    tileScore -= twoEightNeighbourDeduction * (CountTilesOfType(dP, t.GetSuit(), value-1) + CountTilesOfType(dP, t.GetSuit(), value+1));
                }
                else
                {
                    tileScore -= defaultNeighbourDeduction * (CountTilesOfType(dP, t.GetSuit(), value - 1) + CountTilesOfType(dP, t.GetSuit(), value + 1)+ CountTilesOfType(dP, t.GetSuit(), value - 2) + CountTilesOfType(dP, t.GetSuit(), value + 2));

                }
            }
            else if(!numbered) //Default score 300
            {
                tileScore = defaultNonNumberedScore;
                tileScore -= missingTileOfTypeDeduction * tilesDiscardedOfType;
                if (tilesDiscardedOfType > 2)
                {
                    tileScore = 0;
                }
            }

            if (handTilesOfType >= 3) tileScore += 900 / handTilesOfType; // +900 total for a pong, divide since checks each time for each tile
            else if (handTilesOfType == 2) tileScore += 150;              // +300 total for a pair

            if (numbered && CountTilesOfType(hand, t.GetSuit(), value + 1) > 0 &&
                            CountTilesOfType(hand, t.GetSuit(), value + 2) > 0)
                tileScore += 900 / handTilesOfType;                       // +900 for a run starting here
            if (t.GetSuit() == Suit.FLOWERS || t.GetSuit() == Suit.SEASONS)
            {
                tileScore = 0;
            }
            
            score+= tileScore;
        }
        return score;
    }
    private bool WinningHand(List<Tile> hand)
    {
        if (hand.Count != 14)
            return false;

        var counts = new int[34];

        foreach (Tile tile in hand)
        {
            int offset = tile.GetSuit() switch
            {
                Suit.DOTS => 0,
                Suit.BAMBOO => 9,
                Suit.CHARACTERS => 18,
                Suit.WINDS => 27,
                Suit.DRAGONS => 31,
                _ => -1
            };

            if (offset < 0)
                return false;

            counts[offset + tile.GetValue() - 1]++;
        }

        for (int i = 0; i < counts.Length; i++)
        {
            if (counts[i] < 2)
                continue;

            counts[i] -= 2;
            bool wins = CanFormMelds(counts);
            counts[i] += 2;

            if (wins)
                return true;
        }

        return false;
    }

    private bool CanFormMelds(int[] counts)
    {
        int i = 0;
        while (i < counts.Length && counts[i] == 0)
            i++;

        if (i == counts.Length)
            return true;

        if (counts[i] >= 3)
        {
            counts[i] -= 3;
            bool works = CanFormMelds(counts);
            counts[i] += 3;

            if (works)
                return true;
        }

        // Only numbered suits can form runs, and a run can start at 1 through 7.
        if (i < 27 && i % 9 <= 6 && counts[i + 1] > 0 && counts[i + 2] > 0)
        {
            counts[i]--;
            counts[i + 1]--;
            counts[i + 2]--;

            bool works = CanFormMelds(counts);

            counts[i]++;
            counts[i + 1]++;
            counts[i + 2]++;

            return works;
        }

        return false;
    }
    private int CountTilesOfType(List<Tile> tiles, Suit suit, int value) //value -1 := not applicable/don't care
    {
        int ct = 0;
        foreach(Tile t in tiles)
        {
            if(t.GetSuit() == suit && (t.GetValue()==value || value == -1))
            {
                ct++;
            }
        }
        return ct;
    }
}
