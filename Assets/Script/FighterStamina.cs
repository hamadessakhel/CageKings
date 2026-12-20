using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FighterStamina : MonoBehaviour
{
    public float maxStamina = 100f;
    public float recoverySpeed = 15f;
    public float recoveryDelay = 1.5f;

    public RectTransform healthBar;

    [SerializeField]
    private float currentStamina;

    private float lastAttackTime;
    private RectTransform staminaFill;
    private Image fillImage;
    private TextMeshProUGUI staminaText;
    private FighterHealth health;

    void Start()
    {
        currentStamina = maxStamina;

        health = GetComponent<FighterHealth>();

        CreateStaminaBar();
        UpdateUI();
    }

    void Update()
    {
        if (health != null && health.isKnockedOut)
            return;

        if (Time.time > lastAttackTime + recoveryDelay)
        {
            currentStamina = Mathf.MoveTowards(
                currentStamina,
                maxStamina,
                recoverySpeed * Time.deltaTime
            );
        }

        UpdateUI();
    }

    public bool TrySpend(float amount)
    {
        if (health != null && health.isKnockedOut)
            return false;

        if (currentStamina < amount)
            return false;

        currentStamina -= amount;

        lastAttackTime = Time.time;

        UpdateUI();

        return true;
    }

    void CreateStaminaBar()
    {
        if (healthBar == null)
        {
            Debug.LogWarning(
                gameObject.name + " health bar missing."
            );
            return;
        }

        GameObject background = new GameObject(
            gameObject.name + "_StaminaBar",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image)
        );

        background.transform.SetParent(
            healthBar, false
        );

        RectTransform rect =
            background.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0, 0);
        rect.anchorMax = new Vector2(1, 0);
        rect.pivot = new Vector2(0.5f, 1);
        rect.anchoredPosition = new Vector2(0, -8);
        rect.sizeDelta = new Vector2(0, 14);

        Image bg = background.GetComponent<Image>();
        bg.color = new Color(0.12f, 0.12f, 0.15f);
        bg.raycastTarget = false;

        GameObject fill = new GameObject(
            "Fill",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image)
        );

        fill.transform.SetParent(
            background.transform, false
        );

        staminaFill =
            fill.GetComponent<RectTransform>();

        staminaFill.anchorMin = Vector2.zero;
        staminaFill.anchorMax = Vector2.one;
        staminaFill.offsetMin = Vector2.zero;
        staminaFill.offsetMax = Vector2.zero;

        fillImage = fill.GetComponent<Image>();

        fillImage.color =
            new Color(1f, 0.75f, 0.12f);

        fillImage.raycastTarget = false;

        GameObject label = new GameObject(
            "StaminaText",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI)
        );

        label.transform.SetParent(
            background.transform, false
        );

        staminaText =
            label.GetComponent<TextMeshProUGUI>();

        staminaText.fontSize = 18;
        staminaText.fontStyle = FontStyles.Bold;
        staminaText.color = Color.white;
        staminaText.raycastTarget = false;

        staminaText.alignment =
            TextAlignmentOptions.Center;

        RectTransform labelRect =
            label.GetComponent<RectTransform>();

        labelRect.anchorMin = new Vector2(0, 0);
        labelRect.anchorMax = new Vector2(1, 0);
        labelRect.pivot = new Vector2(0.5f, 1);
        labelRect.anchoredPosition =
            new Vector2(0, -3);

        labelRect.sizeDelta =
            new Vector2(0, 25);
    }

    void UpdateUI()
    {
        float percentage = maxStamina > 0
            ? Mathf.Clamp01(currentStamina / maxStamina)
            : 0;

        if (staminaFill != null)
        {
            staminaFill.anchorMax =
                new Vector2(percentage, 1);
        }

        if (fillImage != null)
        {
            fillImage.color = Color.Lerp(
                Color.red,
                new Color(1f, 0.75f, 0.12f),
                percentage
            );
        }

        if (staminaText != null)
        {
            staminaText.text = "STAMINA " +
                Mathf.CeilToInt(currentStamina);
        }
    }
}