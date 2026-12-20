using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using TMPro;

public class ResultsBuilder
{
    static Color dark = new Color32(12, 14, 18, 255);
    static Color gold = new Color32(212, 175, 55, 255);
    static Color gray = new Color32(37, 42, 50, 255);

    [MenuItem("Cage Kings/Build Results Screen")]
    public static void BuildResults()
    {
        if (Application.isPlaying ||
            SceneManager.GetActiveScene().name != "GameOver")
        {
            Debug.LogWarning("Open GameOver outside Play mode.");
            return;
        }

        string[] oldNames = {
            "GameOverCanvas", "ResultsManager",
            "GameOverCanvas_Fixed", "ResultsManager_Fixed"
        };

        foreach (string n in oldNames)
        {
            GameObject old = GameObject.Find(n);
            if (old != null) old.SetActive(false);
        }

        GameObject canvasObject = new GameObject(
            "GameOverCanvas_Fixed",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));

        canvasObject.GetComponent<Canvas>().renderMode =
            RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler =
            canvasObject.GetComponent<CanvasScaler>();

        scaler.uiScaleMode =
            CanvasScaler.ScaleMode.ScaleWithScreenSize;

        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        Transform root = canvasObject.transform;

        Panel("Background", root, 0, 0, 1, 1, dark);

        GameOverController manager =
            new GameObject("ResultsManager_Fixed")
            .AddComponent<GameOverController>();

        TextLabel("Title", root,
            "CAGE KINGS - OFFICIAL RESULT",
            38, gold, 0.1f, 0.88f, 0.9f, 0.97f);

        manager.resultText = TextLabel(
            "ResultText", root, "VICTORY",
            120, gold, 0.1f, 0.68f, 0.9f, 0.87f);

        manager.methodText = TextLabel(
            "MethodText", root, "BY KNOCKOUT",
            45, Color.white, 0.1f, 0.59f, 0.9f, 0.68f);

        Panel("PlayerCard", root,
            0.15f, 0.30f, 0.47f, 0.55f, gray);

        Panel("OpponentCard", root,
            0.53f, 0.30f, 0.85f, 0.55f, gray);

        manager.playerStats = TextLabel(
            "PlayerStats", root, "THE KING\n100 HP",
            48, new Color32(96, 165, 250, 255),
            0.15f, 0.30f, 0.47f, 0.55f);

        manager.opponentStats = TextLabel(
            "OpponentStats", root, "THE BEAST\n0 HP",
            48, new Color32(239, 68, 68, 255),
            0.53f, 0.30f, 0.85f, 0.55f);

        MakeButton("RematchButton", root, "REMATCH",
            0.22f, 0.49f, gold, Color.black, manager.Rematch);

        MakeButton("MainMenuButton", root, "MAIN MENU",
            0.51f, 0.78f, gray, Color.white, manager.MainMenu);

        TextLabel("Footer", root,
            "MMA CHAMPIONSHIP",
            24, Color.gray, 0.1f, 0.035f, 0.9f, 0.10f);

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

        Debug.Log("Results screen created successfully!");
    }

    static RectTransform Rect(
        string n, Transform parent,
        float x1, float y1, float x2, float y2)
    {
        GameObject obj = new GameObject(
            n, typeof(RectTransform));

        RectTransform rect = obj.GetComponent<RectTransform>();

        rect.SetParent(parent, false);
        rect.anchorMin = new Vector2(x1, y1);
        rect.anchorMax = new Vector2(x2, y2);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        return rect;
    }

    static GameObject Panel(
        string n, Transform parent,
        float x1, float y1, float x2, float y2,
        Color color)
    {
        GameObject obj =
            Rect(n, parent, x1, y1, x2, y2).gameObject;

        obj.AddComponent<Image>().color = color;
        return obj;
    }

    static TMP_Text TextLabel(
        string n, Transform parent, string content,
        float size, Color color,
        float x1, float y1, float x2, float y2)
    {
        TextMeshProUGUI text =
            Rect(n, parent, x1, y1, x2, y2)
            .gameObject.AddComponent<TextMeshProUGUI>();

        text.text = content;
        text.fontSize = size;
        text.color = color;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;

        return text;
    }

    static void MakeButton(
        string n, Transform parent, string label,
        float x1, float x2,
        Color bg, Color fg, UnityAction action)
    {
        GameObject obj = Panel(
            n, parent, x1, 0.13f, x2, 0.23f, bg);

        Button button = obj.AddComponent<Button>();
        button.targetGraphic = obj.GetComponent<Image>();

        TextLabel("Label", obj.transform, label,
            36, fg, 0, 0, 1, 1);

        UnityEventTools.AddPersistentListener(
            button.onClick, action);
    }
}