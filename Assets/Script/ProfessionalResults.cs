using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class ProfessionalResults : MonoBehaviour
{
    public TMP_Text originalResultText;
    public TMP_Text originalMethodText;

    public Sprite kingPortrait;
    public Sprite beastPortrait;

    private Color gold =
        new Color32(222, 183, 57, 255);

    private Color red =
        new Color32(227, 52, 64, 255);

    private Color blue =
        new Color32(52, 120, 231, 255);

    IEnumerator Start()
    {
        yield return null;

        if (originalResultText == null ||
            originalMethodText == null)
        {
            Debug.LogWarning(
                "Assign the original result texts."
            );

            yield break;
        }

        CreateResults();
    }

    void CreateResults()
    {
        bool beast = PlayerPrefs.GetInt(
            "CK_SelectedFighter", 0
        ) == 1;

        int difficulty = Mathf.Clamp(
            PlayerPrefs.GetInt("CK_Difficulty", 1),
            0, 2
        );

        string[] difficulties =
        {
            "EASY",
            "NORMAL",
            "HARD"
        };

        GameObject obj = new GameObject(
            "ProfessionalResultsCanvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        );

        Canvas canvas = obj.GetComponent<Canvas>();

        canvas.renderMode =
            RenderMode.ScreenSpaceOverlay;

        canvas.sortingOrder = 200;

        CanvasScaler scaler =
            obj.GetComponent<CanvasScaler>();

        scaler.uiScaleMode =
            CanvasScaler.ScaleMode.ScaleWithScreenSize;

        scaler.referenceResolution =
            new Vector2(1280, 720);

        scaler.matchWidthOrHeight = 0.5f;

        Transform root = obj.transform;

        Panel(
            root, "Background",
            0, 0, 1, 1,
            new Color32(13, 17, 24, 255)
        );

        Label(
            root,
            "CAGE KINGS - OFFICIAL RESULT",
            0.05f, 0.91f, 0.95f, 0.98f,
            25, gold
        );

        string result = originalResultText.text;

        Color resultColor = gold;

        if (result.ToUpper().Contains("DEFEAT") ||
            result.ToUpper().Contains("LOSE"))
        {
            resultColor = red;
        }

        Label(
            root,
            result,
            0.05f, 0.78f, 0.95f, 0.91f,
            60, resultColor
        );

        Label(
            root,
            originalMethodText.text,
            0.05f, 0.71f, 0.95f, 0.78f,
            26, Color.white
        );

        Label(
            root,
            "DIFFICULTY: " + difficulties[difficulty],
            0.05f, 0.65f, 0.95f, 0.71f,
            20, gold
        );

        FighterCard(
            root,
            0.06f, 0.48f,
            beast ? "THE BEAST" : "THE KING",
            "PLAYER",
            beast ? blue : red,
            beast ? beastPortrait : kingPortrait,
            MatchStatsTracker.playerHits,
            MatchStatsTracker.damageDealt,
            MatchStatsTracker.playerRemaining
        );

        FighterCard(
            root,
            0.52f, 0.94f,
            beast ? "THE KING" : "THE BEAST",
            "OPPONENT",
            beast ? red : blue,
            beast ? kingPortrait : beastPortrait,
            MatchStatsTracker.opponentHits,
            MatchStatsTracker.damageTaken,
            MatchStatsTracker.opponentRemaining
        );

        CreateButton(
            root,
            "REMATCH",
            0.22f, 0.055f, 0.48f, 0.145f,
            gold,
            Color.black,
            Rematch
        );

        CreateButton(
            root,
            "MAIN MENU",
            0.52f, 0.055f, 0.78f, 0.145f,
            new Color32(48, 55, 69, 255),
            Color.white,
            MainMenu
        );
    }

    void FighterCard(
        Transform parent,
        float left,
        float right,
        string fighterName,
        string role,
        Color accent,
        Sprite portrait,
        int hits,
        float damage,
        float health)
    {
        GameObject card = Panel(
            parent,
            fighterName,
            left, 0.19f, right, 0.63f,
            new Color32(33, 40, 51, 255)
        );

        Transform root = card.transform;

        Panel(
            root, "Accent",
            0, 0.98f, 1, 1,
            accent
        );

        Label(
            root, fighterName,
            0.04f, 0.79f, 0.96f, 0.97f,
            32, accent
        );

        Label(
            root, role,
            0.04f, 0.68f, 0.96f, 0.79f,
            18, Color.white
        );

        float statsLeft = 0.05f;

        if (portrait != null)
        {
            GameObject picture = Panel(
                root, "Portrait",
                0.04f, 0.19f, 0.40f, 0.65f,
                Color.white
            );

            Image image =
                picture.GetComponent<Image>();

            image.sprite = portrait;
            image.preserveAspect = true;

            statsLeft = 0.42f;
        }

        bool valid = MatchStatsTracker.hasMatchData;

        string hitText =
            valid ? hits.ToString() : "-";

        string damageText =
            valid ?
            Mathf.RoundToInt(damage) + "%" : "-";

        string healthText =
            valid ?
            Mathf.RoundToInt(health) + "%" : "-";

        Label(
            root,
            "DAMAGING HITS: " + hitText,
            statsLeft, 0.48f, 0.97f, 0.68f,
            20, Color.white
        );

        Label(
            root,
            "DAMAGE: " + damageText,
            statsLeft, 0.30f, 0.97f, 0.48f,
            20, Color.white
        );

        Label(
            root,
            "HEALTH: " + healthText,
            statsLeft, 0.15f, 0.97f, 0.30f,
            20, Color.white
        );

        Panel(
            root, "HealthBackground",
            0.08f, 0.07f, 0.92f, 0.12f,
            new Color32(57, 64, 76, 255)
        );

        if (valid)
        {
            Panel(
                root, "RemainingHealth",
                0.08f, 0.07f,
                0.08f + 0.84f *
                Mathf.Clamp01(health / 100f),
                0.12f,
                accent
            );
        }
    }

    GameObject Panel(
        Transform parent,
        string name,
        float x1, float y1,
        float x2, float y2,
        Color color)
    {
        GameObject obj = new GameObject(
            name,
            typeof(RectTransform),
            typeof(Image)
        );

        obj.transform.SetParent(parent, false);

        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(x1, y1);
        rect.anchorMax = new Vector2(x2, y2);

        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        obj.GetComponent<Image>().color = color;

        return obj;
    }

    void Label(
        Transform parent,
        string content,
        float x1, float y1,
        float x2, float y2,
        int size,
        Color color)
    {
        GameObject obj = new GameObject(
            "Text",
            typeof(RectTransform)
        );

        obj.transform.SetParent(parent, false);

        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(x1, y1);
        rect.anchorMax = new Vector2(x2, y2);

        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        TextMeshProUGUI text =
            obj.AddComponent<TextMeshProUGUI>();

        text.text = content;
        text.fontSize = size;
        text.color = color;
        text.fontStyle = FontStyles.Bold;

        text.alignment =
            TextAlignmentOptions.Center;

        text.enableAutoSizing = true;
        text.fontSizeMin = 12;
        text.fontSizeMax = size;

        text.raycastTarget = false;
    }

    void CreateButton(
        Transform parent,
        string label,
        float x1, float y1,
        float x2, float y2,
        Color background,
        Color textColor,
        UnityEngine.Events.UnityAction action)
    {
        GameObject obj = Panel(
            parent, label,
            x1, y1, x2, y2,
            background
        );

        Button button =
            obj.AddComponent<Button>();

        button.targetGraphic =
            obj.GetComponent<Image>();

        button.onClick.AddListener(action);

        Label(
            obj.transform,
            label,
            0, 0, 1, 1,
            26, textColor
        );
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