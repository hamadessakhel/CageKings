using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    public GameObject infoPanel;
    public TMP_Text infoText;

    void Start()
    {
        Time.timeScale = 1f;
        infoPanel.SetActive(false);
    }

    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Gameplay");
    }

    public void ShowControls()
    {
        infoPanel.SetActive(true);

        infoText.text =
            "<color=#D4AF37><size=65>HOW TO PLAY</size></color>\n\n" +
            "W A S D - Movement\n" +
            "J - Punch\n" +
            "K - Kick\n" +
            "L - Block\n\n" +
            "Win by knockout or finish the round " +
            "with more health than your opponent.";
    }

    public void ShowCredits()
    {
        infoPanel.SetActive(true);

        infoText.text =
            "<color=#D4AF37><size=65>CREDITS</size></color>\n\n" +
            "CAGE KINGS - MMA CHAMPIONSHIP\n\n" +
            "Developed by Muhammad Zohran\n" +
            "BS Computer Science\n" +
            "Riphah International University\n\n" +
            "Developed using Unity and C#";
    }

    public void ClosePanels()
    {
        infoPanel.SetActive(false);
    }

    public void ExitGame()
    {
        Debug.Log("Game Closed");
        Application.Quit();
    }
}