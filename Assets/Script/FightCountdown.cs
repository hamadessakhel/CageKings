using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class FightCountdown : MonoBehaviour
{
    public GameObject player;
    public GameObject opponent;
    public Canvas fightHUD;

    public int countdownSeconds = 3;

    private GameObject countdownPanel;
    private TextMeshProUGUI countdownText;

    private Behaviour[] lockedScripts;
    private bool[] previousStates;

    private bool controlsLocked;

    void Awake()
    {
        GameManager manager =
            GetComponent<GameManager>();

        if (player == null ||
            opponent == null ||
            fightHUD == null ||
            manager == null)
        {
            Debug.LogWarning(
                "FightCountdown references are missing."
            );

            enabled = false;
            return;
        }

        lockedScripts = new Behaviour[]
        {
            player.GetComponent<PlayerMovement>(),
            player.GetComponent<PlayerCombat>(),
            opponent.GetComponent<OpponentAI>(),
            manager
        };

        previousStates =
            new bool[lockedScripts.Length];

        for (int i = 0; i < lockedScripts.Length; i++)
        {
            if (lockedScripts[i] != null)
            {
                previousStates[i] =
                    lockedScripts[i].enabled;

                lockedScripts[i].enabled = false;
            }
        }

        controlsLocked = true;
    }

    IEnumerator Start()
    {
        CreateCountdownUI();

        for (int i = countdownSeconds; i > 0; i--)
        {
            countdownText.text = i.ToString();

            yield return new WaitForSecondsRealtime(1f);
        }

        countdownText.text = "FIGHT!";

        countdownText.color =
            new Color(1f, 0.25f, 0.15f);

        UnlockControls();

        yield return new WaitForSecondsRealtime(0.8f);

        Destroy(countdownPanel);
    }

    void UnlockControls()
    {
        if (!controlsLocked)
            return;

        for (int i = 0; i < lockedScripts.Length; i++)
        {
            if (lockedScripts[i] != null)
            {
                lockedScripts[i].enabled =
                    previousStates[i];
            }
        }

        controlsLocked = false;
    }

    void OnDisable()
    {
        UnlockControls();

        if (lockedScripts != null)
            StopAllCoroutines();

        if (countdownPanel != null)
            Destroy(countdownPanel);
    }

    void CreateCountdownUI()
    {
        countdownPanel = new GameObject(
            "FightCountdownPanel",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image)
        );

        countdownPanel.transform.SetParent(
            fightHUD.transform, false
        );

        countdownPanel.transform.SetAsLastSibling();

        RectTransform panelRect =
            countdownPanel.GetComponent<RectTransform>();

        panelRect.anchorMin =
            new Vector2(0.32f, 0.37f);

        panelRect.anchorMax =
            new Vector2(0.68f, 0.63f);

        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        Image background =
            countdownPanel.GetComponent<Image>();

        background.color =
            new Color(0.02f, 0.025f, 0.04f, 0.85f);

        background.raycastTarget = false;

        CreateText(
            "RoundTitle",
            "ROUND 1",
            new Vector2(0, 0.72f),
            new Vector2(1, 1),
            40
        );

        countdownText = CreateText(
            "CountdownNumber",
            "3",
            new Vector2(0, 0),
            new Vector2(1, 0.72f),
            120
        );
    }

    TextMeshProUGUI CreateText(
        string objectName,
        string content,
        Vector2 anchorMin,
        Vector2 anchorMax,
        float size)
    {
        GameObject obj = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI)
        );

        obj.transform.SetParent(
            countdownPanel.transform, false
        );

        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;

        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        TextMeshProUGUI text =
            obj.GetComponent<TextMeshProUGUI>();

        text.text = content;
        text.fontStyle = FontStyles.Bold;

        text.enableAutoSizing = true;
        text.fontSizeMin = 18;
        text.fontSizeMax = size;

        text.alignment = TextAlignmentOptions.Center;

        text.color =
            new Color(1f, 0.78f, 0.2f);

        text.raycastTarget = false;

        return text;
    }
}