using TMPro;
using UnityEngine;

public class PlayerInformation : MonoBehaviour
{
    private UIManager manager;

    [SerializeField] private Player player;

    [SerializeField] private TextMeshProUGUI playerName;
    [SerializeField] private RectTransform handPanel;
    [SerializeField] private RectTransform meldsPanel;

    private bool showHands;

	void OnEnable()
	{
		manager = GameObject.FindGameObjectWithTag("UIController").GetComponent<UIManager>();
        player.GetComponent<AIPlayer>().info = this;
        playerName.text = player.name;
        showHands = PlayerPrefs.GetInt("showAIHands") is 0 ? false : true;
        UIManager.Clear(handPanel);
        UIManager.Clear(meldsPanel);
	}

	// Called on draw/discard
	public void UpdateUI()
    {
        UIManager.Clear(handPanel);
        UIManager.Clear(meldsPanel);

        var hand = player.GetHand();
        var melds = player.GetMelds();

        foreach (Tile tile in hand)
        {
            manager.Spawn(showHands ? tile : null, handPanel);
        }

        foreach (Meld meld in melds)
        {
            foreach (Tile tile in meld.GetTiles())
            {
                manager.Spawn(tile, meldsPanel);
            }
        }
    }
}
