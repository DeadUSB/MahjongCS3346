using System.Collections.Generic;
using UnityEngine;

public class AIPlayer : MonoBehaviour
{
    private int searchDepth = 5;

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


    public Tile ChooseNextMove(List<Tile> hand, List<Tile> discardPile)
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
                    tileScore -= oneNineNeighbourDeduction * (CountTilesOfType(dP, t.GetSuit(), 8) + CountTilesOfType(dP, t.GetSuit(), 9));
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
