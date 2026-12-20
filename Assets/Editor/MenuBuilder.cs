using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using TMPro;

public class MenuBuilder
{
    static Color dark = new Color32(12, 14, 18, 255);
    static Color gold = new Color32(212, 175, 55, 255);
    static Color gray = new Color32(37, 42, 50, 255);

    [MenuItem("Cage Kings/Build Main Menu")]
    public static void BuildMenu()
    {
        if (Application.isPlaying ||
            SceneManager.GetActiveScene().name != "MainMenu")
        {
            Debug.LogWarning("Open MainMenu outside Play mode.");
            return;
        }

        // Keep existing objects as backup.
        string[] oldObjects = {
            "MainMenuCanvas", "MenuManager",
            "MainMenuCanvas_Fixed", "MenuManager_Fixed"
        };

        foreach (string objectName in oldObjects)
        {
            GameObject old = GameObject.Find(objectName);

            if (old != null)
                old.SetActive(false);
        }

        GameObject canvasObject = new GameObject(
            "MainMenuCanvas_Fixed",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler =
            canvasObject.GetComponent<CanvasScaler>();

        scaler.uiScaleMode =
            CanvasScaler.ScaleMode.ScaleWithScreenSize;

        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        Transform root = canvasObject.transform;

        CreatePanel("Background", root,
            0, 0, 1, 1, dark);

        CreateText("GameTitle", root, "CAGE KINGS",
            110, gold, 0.1f, 0.79f, 0.9f, 0.95f);

        CreateText("Subtitle", root, "MMA CHAMPIONSHIP",
            42, Color.white, 0.1f, 0.71f, 0.9f, 0.79f);

        CreatePanel("GoldLine", root,
            0.3f, 0.70f, 0.7f, 0.705f, gold);

        GameObject managerObject =
            new GameObject("MenuManager_Fixed");

        MainMenuController manager =
            managerObject.AddComponent<MainMenuController>();

        CreateButton(root, "PlayButton", "ENTER THE CAGE",
            0.57f, gold, Color.black, manager.PlayGame);

        CreateButton(root, "HowToPlayButton", "HOW TO PLAY",
            0.45f, gray, Color.white, manager.ShowControls);

        CreateButton(root, "CreditsButton", "CREDITS",
            0.33f, gray, Color.white, manager.ShowCredits);

        CreateButton(root, "ExitButton", "EXIT GAME",
            0.21f, gray, Color.white, manager.ExitGame);

        CreateText("Developer", root,
            "DEVELOPED BY MUHAMMAD ZOHRAN",
            24, Color.gray, 0.1f, 0.035f, 0.9f, 0.10f);

        GameObject infoPanel = CreatePanel(
            "InfoPanel", root, 0, 0, 1, 1, dark);

        TMP_Text infoText = CreateText(
            "InfoText", infoPanel.transform,
            "INFORMATION", 42, Color.white,
            0.1f, 0.25f, 0.9f, 0.94f);

        CreateButton(infoPanel.transform,
            "BackButton", "BACK",
            0.12f, gold, Color.black, manager.ClosePanels);

        manager.infoPanel = infoPanel;
        manager.infoText = infoText;

        infoPanel.SetActive(false);

        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject eventObject = new GameObject(
                "EventSystem", typeof(EventSystem));

#if ENABLE_INPUT_SYSTEM
            eventObject.AddComponent<
                UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            eventObject.AddComponent<StandaloneInputModule>();
#endif
        }

        EditorSceneManager.MarkSceneDirty(
            SceneManager.GetActiveScene());

        EditorSceneManager.SaveScene(
            SceneManager.GetActiveScene());

        Debug.Log("CAGE KINGS Main Menu created successfully!");
    }

    static RectTransform CreateRect(
        string name, Transform parent,
        float x1, float y1, float x2, float y2)
    {
        GameObject obj = new GameObject(
            name, typeof(RectTransform));

        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.SetParent(parent, false);
        rect.anchorMin = new Vector2(x1, y1);
        rect.anchorMax = new Vector2(x2, y2);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        return rect;
    }

    static GameObject CreatePanel(
        string name, Transform parent,
        float x1, float y1, float x2, float y2,
        Color color)
    {
        RectTransform rect = CreateRect(
            name, parent, x1, y1, x2, y2);

        Image image = rect.gameObject.AddComponent<Image>();
        image.color = color;

        return rect.gameObject;
    }

    static TMP_Text CreateText(
        string name, Transform parent, string content,
        float size, Color color,
        float x1, float y1, float x2, float y2)
    {
        RectTransform rect = CreateRect(
            name, parent, x1, y1, x2, y2);

        TextMeshProUGUI text =
            rect.gameObject.AddComponent<TextMeshProUGUI>();

        text.text = content;
        text.fontSize = size;
        text.color = color;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;

        return text;
    }

    static void CreateButton(
        Transform parent, string name, string label,
        float y, Color bg, Color textColor,
        UnityAction action)
    {
        GameObject obj = CreatePanel(
            name, parent,
            0.32f, y, 0.68f, y + 0.085f, bg);

        Button button = obj.AddComponent<Button>();
        button.targetGraphic = obj.GetComponent<Image>();

        CreateText("ButtonText", obj.transform,
            label, 36, textColor, 0, 0, 1, 1);

        UnityEventTools.AddPersistentListener(
            button.onClick, action);
    }
}