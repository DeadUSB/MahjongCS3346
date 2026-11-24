//Stores which 
using System.Collections.Generic;
using UnityEngine;
public enum MeldType {Chow, Pong, Kong}
public class Meld : MonoBehaviour
{
    public MeldType type;
    public List<Tile> tiles;  
}
