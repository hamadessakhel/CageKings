using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(500)]
public class MatchStatsTracker : MonoBehaviour
{
    public Slider playerHealthBar;
    public Slider opponentHealthBar;

    public static int playerHits;
    public static int opponentHits;

    public static float damageDealt;
    public static float damageTaken;

    public static float playerRemaining;
    public static float opponentRemaining;

    public static bool hasMatchData;

    private float previousPlayerHealth;
    private float previousOpponentHealth;

    void Awake()
    {
        playerHits = 0;
        opponentHits = 0;

        damageDealt = 0f;
        damageTaken = 0f;

        playerRemaining = 100f;
        opponentRemaining = 100f;

        hasMatchData = false;
    }

    void Start()
    {
        if (playerHealthBar == null ||
            opponentHealthBar == null)
        {
            Debug.LogWarning(
                "Assign both health bar sliders."
            );

            enabled = false;
            return;
        }

        previousPlayerHealth =
            playerHealthBar.normalizedValue * 100f;

        previousOpponentHealth =
            opponentHealthBar.normalizedValue * 100f;

        hasMatchData = true;
    }

    void LateUpdate()
    {
        float currentPlayerHealth =
            playerHealthBar.normalizedValue * 100f;

        float currentOpponentHealth =
            opponentHealthBar.normalizedValue * 100f;

        float playerHealthLost =
            previousPlayerHealth - currentPlayerHealth;

        float opponentHealthLost =
            previousOpponentHealth -
            currentOpponentHealth;

        if (playerHealthLost > 0.01f)
        {
            opponentHits++;
            damageTaken += playerHealthLost;

            Debug.Log(
                "Opponent damaging hits: " +
                opponentHits
            );
        }

        if (opponentHealthLost > 0.01f)
        {
            playerHits++;
            damageDealt += opponentHealthLost;

            Debug.Log(
                "Player damaging hits: " +
                playerHits
            );
        }

        playerRemaining = currentPlayerHealth;
        opponentRemaining = currentOpponentHealth;

        previousPlayerHealth = currentPlayerHealth;
        previousOpponentHealth = currentOpponentHealth;
    }
}