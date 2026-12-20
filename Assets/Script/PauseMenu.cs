using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;
using System;

[DefaultExecutionOrder(-100)]
public class PauseMenu : MonoBehaviour
{
    public Canvas fightHUD;
    public PlayerCombat playerCombat;

    private GameObject pausePanel;

    private PlayerMovement playerMovement;
    private FighterHealth playerHealth;
    private GameManager gameManager;

    private bool isPaused;
    private bool previousCombatState;
    private bool previousMovementState;
    private bool previousAudioState;
    private float previousTimeScale;

    void Start()
    {
        gameManager = GetComponent<GameManager>();

        if (fightHUD == null || playerCombat == null)
        {
            Debug.LogWarning(
                "Pause Menu references are missing."
            );

            enabled = false;
            return;
        }

        playerMovement =
            playerCombat.GetComponent<PlayerMovement>();

        playerHealth =
            playerCombat.GetComponent<FighterHealth>();

        CreatePauseMenu();

        pausePanel.SetActive(false);
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                if (gameManager != null &&
                    !gameManager.enabled)
                    return;

                if (playerHealth != null &&
                    playerHealth.isKnockedOut)
                    return;

                if (playerCombat.opponentHealth != null &&
                    playerCombat.opponentHealth.isKnockedOut)
                    return;

                if (!playerCombat.enabled)
                    return;

                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        if (isPaused || pausePanel == null)
            return;

        previousTimeScale = Time.timeScale;
        previousAudioState = AudioListener.pause;

        previousCombatState = playerCombat.enabled;

        playerCombat.enabled = false;

        if (playerMovement != null)
        {
            previousMovementState =
                playerMovement.enabled;

            playerMovement.enabled = false;
        }

        isPaused = true;

        pausePanel.SetActive(true);
        pausePanel.transform.SetAsLastSibling();

        Time.timeScale = 0f;
        AudioListener.pause = true;
    }

    public void ResumeGame()
    {
        if (!isPaused)
            return;

        Time.timeScale = previousTimeScale;
        AudioListener.pause = previousAudioState;

        if (playerCombat != null)
            playerCombat.enabled = previousCombatState;

        if (playerMovement != null)
            playerMovement.enabled =
                previousMovementState;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        isPaused = false;
    }

    public void RestartMatch()
    {
        ResumeGame();

        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene("Gameplay");
    }

    public void ReturnToMainMenu()
    {
        ResumeGame();

        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene("MainMenu");
    }

    void OnDisable()
    {
        if (isPaused)
            ResumeGame();
    }

    void CreatePauseMenu()
    {
        pausePanel = CreatePanel(
            "PausePanel",
            fightHUD.transform,
            Vector2.zero,
            Vector2.one,
            new Color(0.01f, 0.015f, 0.025f, 0.88f)
        );

        GameObject menu = CreatePanel(
            "MenuCard",
            pausePanel.transform,
            new Vector2(0.28f, 0.15f),
            new Vector2(0.72f, 0.85f),
            new Color(0.07f, 0.08f, 0.10f)
        );

        CreateText(
            "GameTitle",
            "CAGE KINGS",
            menu.transform,
            new Vector2(0, 0.85f),
            new Vector2(1, 0.98f),
            40,
            new Color(1f, 0.78f, 0.2f)
        );

        CreateText(
            "PauseTitle",
            "FIGHT PAUSED",
            menu.transform,
            new Vector2(0, 0.69f),
            new Vector2(1, 0.85f),
            55,
            Color.white
        );

        CreateButton(
            "ResumeButton",
            "RESUME FIGHT",
            menu.transform,
            0.5f,
            0.65f,
            new Color(1f, 0.78f, 0.2f),
            Color.black,
            ResumeGame
        );

        CreateButton(
            "RestartButton",
            "RESTART MATCH",
            menu.transform,
            0.31f,
            0.46f,
            new Color(0.18f, 0.20f, 0.25f),
            Color.white,
            RestartMatch
        );

        CreateButton(
            "MainMenuButton",
            "MAIN MENU",
            menu.transform,
            0.12f,
            0.27f,
            new Color(0.18f, 0.20f, 0.25f),
            Color.white,
            ReturnToMainMenu
        );

        CreateText(
            "InstructionText",
            "Press ESC to resume",
            menu.transform,
            new Vector2(0, 0.02f),
            new Vector2(1, 0.11f),
            22,
            new Color(0.7f, 0.7f, 0.7f)
        );
    }

    GameObject CreatePanel(
        string objectName,
        Transform parent,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Color color)
    {
        GameObject obj = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image)
        );

        obj.transform.SetParent(parent, false);

        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        obj.GetComponent<Image>().color = color;

        return obj;
    }

    void CreateText(
        string objectName,
        string content,
        Transform parent,
        Vector2 anchorMin,
        Vector2 anchorMax,
        float size,
        Color color)
    {
        GameObject obj = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI)
        );

        obj.transform.SetParent(parent, false);

        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;

        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        TextMeshProUGUI label =
            obj.GetComponent<TextMeshProUGUI>();

        label.text = content;
        label.color = color;
        label.fontStyle = FontStyles.Bold;

        label.enableAutoSizing = true;
        label.fontSizeMin = 12;
        label.fontSizeMax = size;

        label.alignment =
            TextAlignmentOptions.Center;

        label.raycastTarget = false;
    }

    void CreateButton(
        string objectName,
        string content,
        Transform parent,
        float bottom,
        float top,
        Color buttonColor,
        Color textColor,
        Action onClick)
    {
        GameObject obj = CreatePanel(
            objectName,
            parent,
            new Vector2(0.1f, bottom),
            new Vector2(0.9f, top),
            buttonColor
        );

        Button button = obj.AddComponent<Button>();

        button.targetGraphic =
            obj.GetComponent<Image>();

        button.onClick.AddListener(
            () => onClick()
        );

        CreateText(
            "ButtonText",
            content,
            obj.transform,
            Vector2.zero,
            Vector2.one,
            32,
            textColor
        );
    }
}