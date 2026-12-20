using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DifficultySystem : MonoBehaviour
{
    public bool menuMode = false;
    public OpponentAI opponentAI;

    private bool menuCreated;

    private int activeDifficulty = 1;

    private PlayerCombat playerCombat;

    private Image[] buttons = new Image[3];

    private string[] names =
    {
        "EASY",
        "NORMAL",
        "HARD"
    };

    private Color[] colors =
    {
        new Color32(53, 139, 98, 255),
        new Color32(222, 183, 57, 255),
        new Color32(227, 52, 64, 255)
    };

    void Awake()
    {
        if (!menuMode)
        {
            ApplyDifficulty();
        }
    }

    void LateUpdate()
    {
        if (menuMode)
        {
            if (menuCreated)
                return;

            GameObject canvas = GameObject.Find(
                "FighterSelectionCanvas"
            );

            if (canvas == null)
                return;

            CreateDifficultyMenu(canvas.transform);

            menuCreated = true;

            return;
        }

        if (activeDifficulty == 2)
        {
            ApplyHardPressure();
        }
    }

    void CreateDifficultyMenu(Transform parent)
    {
        GameObject panel = CreatePanel(
            parent,
            "DifficultyOptions",
            0.04f, 0.025f,
            0.36f, 0.145f,
            new Color32(30, 36, 46, 255)
        );

        CreateText(
            panel.transform,
            "DIFFICULTY",
            0, 0.65f, 1, 1,
            19
        );

        for (int i = 0; i < 3; i++)
        {
            int level = i;

            float left =
                0.02f + i * 0.325f;

            float right = left + 0.30f;

            GameObject obj = CreatePanel(
                panel.transform,
                names[i],
                left, 0.05f,
                right, 0.60f,
                Color.white
            );

            buttons[i] =
                obj.GetComponent<Image>();

            Button button =
                obj.AddComponent<Button>();

            button.targetGraphic = buttons[i];

            button.onClick.AddListener(
                () => SetDifficulty(level)
            );

            CreateText(
                obj.transform,
                names[i],
                0, 0, 1, 1,
                20
            );
        }

        RefreshButtons();
    }

    public void SetDifficulty(int level)
    {
        PlayerPrefs.SetInt(
            "CK_Difficulty",
            level
        );

        PlayerPrefs.Save();

        RefreshButtons();
    }

    void RefreshButtons()
    {
        int selected = PlayerPrefs.GetInt(
            "CK_Difficulty", 1
        );

        for (int i = 0; i < 3; i++)
        {
            if (buttons[i] == null)
                continue;

            buttons[i].color =
                i == selected ?
                colors[i] :
                new Color32(55, 62, 74, 255);
        }
    }

    void ApplyDifficulty()
    {
        if (opponentAI == null)
        {
            opponentAI =
                FindFirstObjectByType<OpponentAI>();
        }

        if (opponentAI == null)
            return;

        activeDifficulty = Mathf.Clamp(
            PlayerPrefs.GetInt(
                "CK_Difficulty", 1
            ),
            0, 2
        );

        if (opponentAI.player != null)
        {
            playerCombat =
                opponentAI.player
                .GetComponent<PlayerCombat>();
        }

        switch (activeDifficulty)
        {
            case 0:

                // EASY - Previous Hard mode

                opponentAI.moveSpeed = 2.1f;
                opponentAI.rotationSpeed = 14f;
                opponentAI.attackCooldown = 0.85f;
                opponentAI.punchDamage = 12f;
                opponentAI.kickDamage = 20f;

                break;

            case 1:

                // NORMAL - Aggressive opponent

                opponentAI.moveSpeed = 2.7f;
                opponentAI.rotationSpeed = 17f;
                opponentAI.attackCooldown = 0.55f;
                opponentAI.punchDamage = 13f;
                opponentAI.kickDamage = 22f;

                break;

            case 2:

                // HARD - Maximum pressure

                opponentAI.moveSpeed = 3.2f;
                opponentAI.rotationSpeed = 20f;
                opponentAI.attackCooldown = 0.25f;
                opponentAI.punchDamage = 15f;
                opponentAI.kickDamage = 26f;

                break;
        }

        Debug.Log(
            "Difficulty applied: " +
            names[activeDifficulty]
        );
    }

    void ApplyHardPressure()
    {
        if (opponentAI == null ||
            opponentAI.player == null ||
            !opponentAI.enabled ||
            Time.timeScale == 0f)
        {
            return;
        }

        Vector3 direction =
            opponentAI.player.position -
            opponentAI.transform.position;

        direction.y = 0f;

        float distance = direction.magnitude;

        // Chase a retreating opponent faster.

        opponentAI.moveSpeed =
            distance > 1.6f ? 3.3f : 2.8f;

        opponentAI.rotationSpeed = 20f;

        // Increase pressure during player attacks.

        if (playerCombat != null &&
            playerCombat.isAttacking)
        {
            opponentAI.attackCooldown = 0.18f;
        }
        else if (playerCombat != null &&
                 playerCombat.isBlocking)
        {
            opponentAI.attackCooldown = 0.50f;
        }
        else
        {
            opponentAI.attackCooldown = 0.30f;
        }
    }

    GameObject CreatePanel(
        Transform parent,
        string objectName,
        float xMin,
        float yMin,
        float xMax,
        float yMax,
        Color color)
    {
        GameObject obj = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(Image)
        );

        obj.transform.SetParent(parent, false);

        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.anchorMin =
            new Vector2(xMin, yMin);

        rect.anchorMax =
            new Vector2(xMax, yMax);

        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        obj.GetComponent<Image>().color = color;

        return obj;
    }

    void CreateText(
        Transform parent,
        string content,
        float xMin,
        float yMin,
        float xMax,
        float yMax,
        int size)
    {
        GameObject obj = new GameObject(
            "Text",
            typeof(RectTransform)
        );

        obj.transform.SetParent(parent, false);

        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.anchorMin =
            new Vector2(xMin, yMin);

        rect.anchorMax =
            new Vector2(xMax, yMax);

        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        TextMeshProUGUI text =
            obj.AddComponent<TextMeshProUGUI>();

        text.text = content;
        text.fontSize = size;
        text.color = Color.white;

        text.fontStyle = FontStyles.Bold;

        text.alignment =
            TextAlignmentOptions.Center;

        text.raycastTarget = false;
    }
}