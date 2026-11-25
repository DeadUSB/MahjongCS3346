using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    private GameManager manager;

    private List<Tile> hand = new();
    private Tile selectedTile;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
    }

    public List<Tile> GetHand()
    {
        return hand;
    }

    // Sorts player hand by suit, then by tile value
    public void SortHand()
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

    public void Draw(Tile tile)
    {
        hand.Add(tile);
        SortHand();
    }

    public void SelectTile(Tile tile)
    {
        selectedTile = tile;
    }

    public void Discard()
    {
        if (hand.Contains(selectedTile)) {
            hand.Remove(selectedTile);
            manager.Discard(selectedTile);
        }
        else
        {
            Debug.LogError(name + " is trying to discard a tile they do not have!");
        }
    }
}
