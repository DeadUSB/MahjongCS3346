using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject toDrawOrDiscardSection;
    [SerializeField] private GameObject btnPong;
    [SerializeField] private GameObject btnKong;
    [SerializeField] private GameObject btnChow;
    [SerializeField] private GameObject btnMahjong;//Button to win the game


    public void Discard()
    {
        //Remove the tile to be discarded on the right
        toDrawOrDiscardSection.SetActive(false);

        //Add discarded tile to the center
        toDrawOrDiscardSection.transform.Find("NewTile");

        //I think that's all if there's anything else let me know
    }

    public void Draw()
    {
        //Pop up the newly drawn tile
        toDrawOrDiscardSection.SetActive(true);

        //Make tile clickable somehow

    }     

    public void RefreshAll(GameManager g)
    {
        
    }

    public void ShowHand(int seat)
    {
        
    }
}
