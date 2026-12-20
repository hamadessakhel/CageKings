using UnityEngine;
using UnityEngine.UI;

public class FightHUD : MonoBehaviour
{
    public FighterHealth playerHealth;
    public FighterHealth opponentHealth;

    public Slider playerHealthBar;
    public Slider opponentHealthBar;

    void Start()
    {
        playerHealthBar.maxValue =
            playerHealth.maxHealth;

        opponentHealthBar.maxValue =
            opponentHealth.maxHealth;

        UpdateHealthBars();
    }

    void Update()
    {
        UpdateHealthBars();
    }

    void UpdateHealthBars()
    {
        playerHealthBar.value =
            playerHealth.currentHealth;

        opponentHealthBar.value =
            opponentHealth.currentHealth;
    }
}