using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    private GameManager manager;

    [Header("Player Hand")]
    [SerializeField] private Transform handRect;
    [SerializeField] private Transform meldRect;
    [SerializeField] private GameObject tilePrefab;


    [Header("Discard Pile")]
    [SerializeField] private Transform discardRect;


    [Header("Buttons")]
    [SerializeField] private GameObject btnDiscard;
    [SerializeField] private GameObject btnSteal;
    [SerializeField] private GameObject btnPass;


    [Header("Pop Up")]
    [SerializeField] private GameObject popupPanel;
    [SerializeField] private TextMeshProUGUI popupText;


    [Header("Pause Menu")]
    [SerializeField] private GameObject pauseMenu;
    private InputAction pauseAction;
    private bool gamePaused = false;


    void Start()
    {
        manager = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
        pauseAction = InputSystem.actions.FindAction("Cancel");

        Time.timeScale = 1;
        pauseMenu.SetActive(false);
        gamePaused = false;
    }

	void Update()
	{
		if (pauseAction.WasPerformedThisFrame())
        {
            TogglePause();
        }
	}

    public void TogglePause()
    {
        if (gamePaused) // Unpause
        {
            Time.timeScale = 1;
            pauseMenu.SetActive(false);
            gamePaused = false;
        }
        else // Pause
        {
            Time.timeScale = 0;
            pauseMenu.SetActive(true);
            gamePaused = true;
        }
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMain()
    {
        SceneManager.LoadScene("MainMenuScene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

	public void RefreshAll(Player player, List<Tile> discards)
    {
        UpdateHand(player);
        UpdateDiscards(discards);
    }

    //A hand has 13 tiles (-3 per meld)
    public void UpdateHand(Player player)
    {
        Clear(handRect);
        Clear(meldRect);

        foreach (Tile tile in player.GetHand())
        {
            Spawn(tile, handRect, player);
        }

        foreach (Meld meld in player.GetMelds())
        {
            foreach(Tile tile in meld.GetTiles())
            {
                Spawn(tile, meldRect);
            }
        }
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
    }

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

    // Used whenever there is oppurtunity to pong, kong, chow,
    public void PopupScreen(string message)
    {
        popupText.text = message;
        popupPanel.SetActive(true);
    }

        // Helper methods

    // Makes a tile
    public void Spawn(Tile tile, Transform parent, Player owner=null)
    {
        GameObject obj = Instantiate(tilePrefab, parent);
        obj.GetComponent<TileObject>().Initialize(tile, owner);
    }

    // Destroys everything childed under parent
    public static void Clear(Transform parent)
    {
        foreach (Transform child in parent)
        {
            if (child == parent) continue;
            Destroy(child.gameObject);
        }
    }
}
