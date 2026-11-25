using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.Search;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    private GameManager manager;

    [Header("Your hand")]
    [SerializeField] private Transform handRect;
    [SerializeField] private GameObject toDrawOrDiscardSection;
    [SerializeField] private GameObject newTile;
    [SerializeField] private GameObject tilePrefab;//Stores a just drawn tile

    [Header("Shared discard pile")]
    [SerializeField] private Transform discardRect;
    [SerializeField] private GameObject discardTilePrefab;

    [SerializeField] private GameObject btnDiscard;
    [SerializeField] private GameObject btnSteal;
    [SerializeField] private GameObject btnPass;

    

    [Header("Pop up")]
    [SerializeField] private GameObject popupPanel;
    [SerializeField] private TextMeshProUGUI popupText;


    void Start()
    {
        manager = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
    }

    public void Discard()
    {
        //Remove the tile to be discarded on the right
        toDrawOrDiscardSection.SetActive(false);

        //Locate the tile that was just drawn
        toDrawOrDiscardSection.transform.Find("NewTile");

        //Add discarded tile to the center

        //I think that's all if there's anything else let me know
    }

    public void Draw()
    {
        //Pop up the newly drawn tile
        toDrawOrDiscardSection.SetActive(true);

        //Make tile clickable somehow

    }     

    //Call this on StateChanged
    public void RefreshAll(Player player, List<Tile> discards)
    {
        //Hide all buttons
        // btnPass.SetActive(false);
        // btnPong.SetActive(false);
        // btnChow.SetActive(false);
        // btnKong.SetActive(false);
        // btnMahjong.SetActive(false);

        UpdateHand(player);
        UpdateDiscards(discards);
    }

    //A hand has 13 tiles (-3 per meld)
    public void UpdateHand(Player player)
    {
        Clear(handRect);

        foreach (Tile tile in player.GetHand())
        {
            Spawn(tile, handRect, player);
        }

        // Clear(toDrawOrDiscardSection.transform);

        // List<Tile> hand = player.GetHand();
        // bool hasDrawn = false;

        // if (hand.Count % 3 == 2)
        // {
        //     hasDrawn = true;
        // }

        // Tile drawn;//Stores tile that player just drew
        // IEnumerable<Tile> rest;//Stores the rest of the tiles

        // if(hasDrawn == true)
        // {
        //     drawn = hand[hand.Count-1];
        //     rest = hand.Take(hand.Count-1);
        // }
        // else
        // {
        //     drawn = null;
        //     rest = hand;
        // }

        // foreach (Tile t in rest.OrderBy(t => t.GetSuit()).ThenBy(t => t.GetValue()))
        //     Spawn(t, player, handRect);

        // if (hasDrawn) Spawn(drawn, player, toDrawOrDiscardSection.transform);// clickable the same way as the others
    }

    public void UpdateDiscards(List<Tile> discards)
    {
        Clear(discardRect);

        foreach (Tile tile in discards)
        {
            Spawn(tile, discardRect);
        }

        //Makes the last tile bigger to highlight it
        if (discardRect.childCount > 1)
            discardRect.GetChild(discardRect.childCount - 1).transform.localScale *= 1.5f;

        //
        // for(int i=0; i<discards.Count; ++i)
        // {
        //     GameObject obj = Instantiate(discardTilePrefab, discardRect);
        //     obj.GetComponent<Image>().sprite = Resources.Load<Sprite>("Tiles/" + discards[i]);
        //     //Make the most recent discard stand out
        //     int recentIndex = discards.Count-1;
        //     if (i == recentIndex)
        //     {
        //         obj.transform.localScale = Vector3.one*1.15f;//Makes the last tile bigger to highlight it
        //     }
        // }
    }

// sorry for replacing a lot of this script warren
// i didnt really see the point of separate pong/kong/chow buttons since they all achieve the same thing 
//  -kareem


    // //Called when current player has three of a kind and draws into 4 of a kind
    // public void Kong()
    // {
    //     //Show Kong button
    //     btnKong.SetActive(true);

    //     //Draw one from opposite end of deck to ensure you have proper number of tiles remaining
    //     //Should not matter either end for our purposes
    //     Draw();

    //     Discard();   

    //     //Hide Kong button
    //     btnKong.SetActive(false);
    // }

    // public void Pong()
    // {
    //     //Show Pong button
    //     btnPong.SetActive(true);

    //     Discard();  

    //     btnPong.SetActive(false); 
    // }

    // public void Chow()
    // {
    //     //Show Chow button
    //     btnChow.SetActive(true);

    //     Discard();  

    //     btnChow.SetActive(false); 
    // }

    // public void Mahjong()
    // {
    //     //Show Mahjong button
    //     btnMahjong.SetActive(true);
    // }

    public void ShowOptions(bool disc=true, bool steal=true, bool pass=true)
    {
        btnDiscard.SetActive(disc);
        btnSteal.SetActive(steal);
        btnPass.SetActive(pass);
    }

    public void HideOptions()
    {
        ShowOptions(false, false, false);
    }

    //Used whenever there is oppurtunity to pong, kong, chow,
    public void PopupScreen(string message)
    {
        popupText.text = message;
        popupPanel.SetActive(true);
    }

    //Helper methods
    //Makes a tile
    private void Spawn(Tile tile, Transform parent, Player owner=null)
    {
        GameObject obj = Instantiate(tilePrefab, parent);
        obj.GetComponent<TileObject>().Initialize(tile, owner);
    }

    //Destroys everything childed under parent
    private static void Clear(Transform parent)
    {
        foreach (Transform child in parent)
        {
            if (child == parent) continue;
            Destroy(child.gameObject);
        }
    }
}
