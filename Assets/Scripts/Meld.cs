//Stores which 
using System.Collections.Generic;

public enum MeldType
{
    Pong,
    Kong,
    Chow
}

public class Meld
{
    private MeldType type;
    private List<Tile> tiles;
    private bool revealed;

    public Meld(MeldType meldType, bool revealed , List<Tile> tiles)
    {
        type = meldType;
        this.revealed = revealed;
        this.tiles = tiles;
    }
    
    public bool IsRevealed()
    {
        return revealed;
    }

    public MeldType GetMeldType()
    {
        return type;
    }

    public List<Tile> GetTiles()
    {
        return tiles;
    }
}
