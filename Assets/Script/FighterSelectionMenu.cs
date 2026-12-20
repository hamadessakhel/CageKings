using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class FighterSelectionMenu : MonoBehaviour
{
    public Sprite kingPortrait;
    public Sprite beastPortrait;

    private GameObject selectionCanvas;

    private Color red = new Color32(227, 52, 64, 255);
    private Color blue = new Color32(52, 120, 231, 255);
    private Color gold = new Color32(222, 183, 57, 255);

    public void ShowSelection()
    {
        if (selectionCanvas != null)
        {
            selectionCanvas.SetActive(true);
            return;
        }

        selectionCanvas = new GameObject(
            "FighterSelectionCanvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        );

        Canvas canvas =
            selectionCanvas.GetComponent<Canvas>();

        canvas.renderMode =
            RenderMode.ScreenSpaceOverlay;

        canvas.sortingOrder = 100;

        CanvasScaler scaler =
            selectionCanvas.GetComponent<CanvasScaler>();

        scaler.uiScaleMode =
            CanvasScaler.ScaleMode.ScaleWithScreenSize;

        scaler.referenceResolution =
            new Vector2(1280, 720);

        scaler.matchWidthOrHeight = 0.5f;

        Transform root = selectionCanvas.transform;

        CreatePanel(
            root,
            "Background",
            0, 0, 1, 1,
            new Color32(13, 17, 24, 255)
        );

        CreateText(
            root,
            "CHOOSE YOUR FIGHTER",
            0.05f, 0.86f, 0.95f, 0.98f,
            42, gold
        );

        CreateFighterCard(
            root,
            0.06f,
            0.48f,
            "THE KING",
            "TECHNICAL STRIKER",
            red,
            kingPortrait,
            14,
            18,
            "0.65s",
            0
        );

        CreateFighterCard(
            root,
            0.52f,
            0.94f,
            "THE BEAST",
            "POWER KICKBOXER",
            blue,
            beastPortrait,
            10,
            25,
            "0.85s",
            1
        );

        CreateButton(
            root,
            "BACK TO MENU",
            0.38f, 0.04f, 0.62f, 0.12f,
            new Color32(48, 54, 65, 255),
            CloseSelection
        );
    }

    void CreateFighterCard(
        Transform parent,
        float left,
        float right,
        string fighterName,
        string style,
        Color accent,
        Sprite portrait,
        int punch,
        int kick,
        string punchTime,
        int fighterID)
    {
        GameObject card = CreatePanel(
            parent,
            fighterName,
            left, 0.16f, right, 0.84f,
            new Color32(30, 36, 46, 255)
        );

        Transform cardRoot = card.transform;

        CreatePanel(
            cardRoot,
            "Accent",
            0, 0.98f, 1, 1,
            accent
        );

        CreateText(
            cardRoot,
            fighterName,
            0.04f, 0.83f, 0.96f, 0.96f,
            36, accent
        );

        CreateText(
            cardRoot,
            style,
            0.04f, 0.74f, 0.96f, 0.83f,
            21, Color.white
        );

        if (portrait != null)
        {
            GameObject picture = CreatePanel(
                cardRoot,
                "Portrait",
                0.23f, 0.49f, 0.77f, 0.73f,
                Color.white
            );

            Image image =
                picture.GetComponent<Image>();

            image.sprite = portrait;
            image.preserveAspect = true;
        }

        CreateText(
            cardRoot,
            "PUNCH DAMAGE: " + punch,
            0.08f, 0.39f, 0.92f, 0.48f,
            23, Color.white
        );

        CreatePanel(
            cardRoot,
            "PunchBackground",
            0.1f, 0.36f, 0.9f, 0.39f,
            new Color32(58, 65, 78, 255)
        );

        CreatePanel(
            cardRoot,
            "PunchPower",
            0.1f, 0.36f,
            0.1f + 0.8f * punch / 25f,
            0.39f, accent
        );

        CreateText(
            cardRoot,
            "KICK DAMAGE: " + kick,
            0.08f, 0.25f, 0.92f, 0.34f,
            23, Color.white
        );

        CreatePanel(
            cardRoot,
            "KickBackground",
            0.1f, 0.22f, 0.9f, 0.25f,
            new Color32(58, 65, 78, 255)
        );

        CreatePanel(
            cardRoot,
            "KickPower",
            0.1f, 0.22f,
            0.1f + 0.8f * kick / 25f,
            0.25f, accent
        );

        CreateText(
            cardRoot,
            "PUNCH TIME: " + punchTime,
            0.05f, 0.13f, 0.95f, 0.21f,
            18, Color.white
        );

        CreateButton(
            cardRoot,
            "SELECT FIGHTER",
            0.08f, 0.025f, 0.92f, 0.12f,
            accent,
            () => SelectFighter(fighterID)
        );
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
        int fontSize,
        Color color)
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
        text.fontSize = fontSize;
        text.color = color;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
    }

    void CreateButton(
        Transform parent,
        string label,
        float xMin,
        float yMin,
        float xMax,
        float yMax,
        Color color,
        UnityEngine.Events.UnityAction action)
    {
        GameObject obj = CreatePanel(
            parent,
            label,
            xMin, yMin, xMax, yMax,
            color
        );

        Button button = obj.AddComponent<Button>();

        button.targetGraphic =
            obj.GetComponent<Image>();

        button.onClick.AddListener(action);

        CreateText(
            obj.transform,
            label,
            0, 0, 1, 1,
            25, Color.white
        );
    }

    public void SelectFighter(int fighterID)
    {
        PlayerPrefs.SetInt(
            "CK_SelectedFighter",
            fighterID
        );

        PlayerPrefs.Save();

        Time.timeScale = 1f;

        SceneManager.LoadScene("Gameplay");
    }

    public void CloseSelection()
    {
        if (selectionCanvas != null)
            selectionCanvas.SetActive(false);
    }
}