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

    public void Draw(Tile tile)
    {
        hand.Add(tile);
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
