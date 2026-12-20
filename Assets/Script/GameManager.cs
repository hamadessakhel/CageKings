using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public FighterHealth playerHealth;
    public FighterHealth opponentHealth;

    public TMP_Text timerText;
    public TMP_Text resultText;

    public float roundDuration = 180f;

    private float timeRemaining;
    private bool matchEnded;

    void Start()
    {
        Time.timeScale = 1f;
        timeRemaining = roundDuration;
        matchEnded = false;

        resultText.gameObject.SetActive(false);

        UpdateTimer();
    }

    void Update()
    {
        if (matchEnded)
            return;

        if (playerHealth.isKnockedOut)
        {
            EndMatch("YOU LOSE!");
            return;
        }

        if (opponentHealth.isKnockedOut)
        {
            EndMatch("YOU WIN!");
            return;
        }

        timeRemaining -= Time.deltaTime;
        timeRemaining = Mathf.Max(0f, timeRemaining);

        UpdateTimer();

        if (timeRemaining <= 0f)
        {
            CheckDecision();
        }
    }

    void UpdateTimer()
    {
        int totalSeconds = Mathf.CeilToInt(timeRemaining);

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timerText.text = string.Format(
            "{0:00}:{1:00}", minutes, seconds);
    }

    void CheckDecision()
    {
        if (playerHealth.currentHealth >
            opponentHealth.currentHealth)
        {
            EndMatch("YOU WIN!");
        }
        else if (opponentHealth.currentHealth >
                 playerHealth.currentHealth)
        {
            EndMatch("YOU LOSE!");
        }
        else
        {
            EndMatch("DRAW!");
        }
    }

    void EndMatch(string result)
    {
        if (matchEnded)
            return;

        matchEnded = true;

        resultText.text = result;
        resultText.gameObject.SetActive(true);

        StopFighter(playerHealth);
        StopFighter(opponentHealth);

        if (result == "YOU WIN!")
            GameOverController.matchResult = "VICTORY";

        else if (result == "YOU LOSE!")
            GameOverController.matchResult = "DEFEAT";

        else
            GameOverController.matchResult = "DRAW";

        if (playerHealth.isKnockedOut ||
            opponentHealth.isKnockedOut)
        {
            GameOverController.winMethod = "BY KNOCKOUT";
        }
        else
        {
            GameOverController.winMethod = "BY DECISION";
        }

        GameOverController.playerHP =
            playerHealth.currentHealth;

        GameOverController.opponentHP =
            opponentHealth.currentHealth;

        StartCoroutine(OpenResults());
    }

    IEnumerator OpenResults()
    {
        yield return new WaitForSecondsRealtime(3f);

        Time.timeScale = 1f;
        SceneManager.LoadScene("GameOver");
    }

    void StopFighter(FighterHealth fighter)
    {
        PlayerMovement movement =
            fighter.GetComponent<PlayerMovement>();

        PlayerCombat combat =
            fighter.GetComponent<PlayerCombat>();

        OpponentAI ai =
            fighter.GetComponent<OpponentAI>();

        Rigidbody rb =
            fighter.GetComponent<Rigidbody>();

        fighter.StopAllCoroutines();

        if (combat != null)
        {
            combat.StopAllCoroutines();
            combat.enabled = false;
        }

        if (movement != null)
            movement.enabled = false;

        if (ai != null)
        {
            ai.Interrupt();
            ai.enabled = false;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        if (!fighter.isKnockedOut)
        {
            Animator animator =
                fighter.GetComponentInChildren<Animator>();

            if (animator != null)
                animator.CrossFade("Idle", 0.1f);
        }
    }
}