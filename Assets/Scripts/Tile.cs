using UnityEngine;

// https://blueeyedrat.itch.io/pixel-assets-mahjong-tiles

public enum Suit
{
    DOTS,
    BAMBOO,
    CHARACTERS,
    WINDS,
    DRAGONS,
    FLOWERS,
    SEASONS
}

public class Tile : ScriptableObject
{
    private Suit suit;
    private int value;

    public void Initialize(Suit suit, int value) {
        this.suit = suit;
        this.value = value;
    }

    public Suit GetSuit()
    {
        return suit;
    }

    public int GetValue()
    {
        return value;
    }

    public string GetStringValue()
    {
        switch (suit)
        {
            case Suit.WINDS:
                switch (value)
                {
                    case 1: return "East";
                    case 2: return "South";
                    case 3: return "West";
                    case 4: return "North";
                }

                return null;
            
            case Suit.DRAGONS:
                switch (value)
                {
                    case 1: return "Red";
                    case 2: return "Green";
                    case 3: return "White";
                }

                return null;
            
            default:
                return value.ToString();
        }
    }

    public override string ToString()
    {
        return suit + "_" + GetStringValue();
    }
}
