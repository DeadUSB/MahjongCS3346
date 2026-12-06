using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Toggle toggleHands;

	void Start()
	{
        mainMenuPanel.SetActive(true);
        settingsPanel.SetActive(false);
        toggleHands.onValueChanged.AddListener(SettingsToggleHands);
        toggleHands.isOn = PlayerPrefs.GetInt("showAIHands") is 0 ? false : true;
	}

	    // Main Menu Options

	public void MainStartGame()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void MainOpenSettings()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void MainQuitGame()
    {
        Application.Quit();
    }

        // Settings Options

    public void SettingsBack()
    {
        mainMenuPanel.SetActive(true);
        settingsPanel.SetActive(false);
    }

    public void SettingsToggleHands(bool value)
    {
        PlayerPrefs.SetInt("showAIHands", value ? 1 : 0);
        // print(value);
    }
}
