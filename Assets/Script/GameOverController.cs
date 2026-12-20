using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverController : MonoBehaviour
{
    public TMP_Text resultText;
    public TMP_Text methodText;
    public TMP_Text playerStats;
    public TMP_Text opponentStats;

    public static string matchResult = "NO MATCH PLAYED";
    public static string winMethod = "";
    public static float playerHP;
    public static float opponentHP;

    void Start()
    {
        resultText.text = matchResult;
        methodText.text = winMethod;

        playerStats.text = "THE KING\n\n" +
            Mathf.CeilToInt(playerHP) + " HP";

        opponentStats.text = "THE BEAST\n\n" +
            Mathf.CeilToInt(opponentHP) + " HP";

        if (matchResult == "VICTORY")
            resultText.color = new Color32(212, 175, 55, 255);

        else if (matchResult == "DEFEAT")
            resultText.color = Color.red;

        else
            resultText.color = Color.white;
    }

    public void Rematch()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Gameplay");
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}