using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Tiện ích UI dùng chung cho các hộp thoại pixel-art (Pause, Game Over, Cutscene):
/// dựng khung modal có viền góc, nút vát cạnh, chữ TMP và đường cong EaseOutBack.
/// </summary>
public static class PixelModalUIHelper
{
    public class ButtonHoverScale : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        private Button ownerButton;
        private bool isHovered;
        private bool isPressed;
        private float currentScale = 1f;

        private void Awake()
        {
            ownerButton = GetComponent<Button>();
        }

        private void OnDisable()
        {
            isHovered = false;
            isPressed = false;
            currentScale = 1f;
            transform.localScale = Vector3.one;
        }

        private void Update()
        {
            bool interactable = ownerButton == null || ownerButton.IsInteractable();
            float target = !interactable ? 1f : (isPressed ? 0.96f : (isHovered ? 1.045f : 1f));
            if (Mathf.Abs(currentScale - target) > 0.001f)
            {
                currentScale = Mathf.Lerp(currentScale, target, Mathf.Clamp01(Time.unscaledDeltaTime * 18f));
                transform.localScale = new Vector3(currentScale, currentScale, 1f);
            }
        }

        public void OnPointerEnter(PointerEventData eventData) => isHovered = true;
        public void OnPointerExit(PointerEventData eventData) { isHovered = false; isPressed = false; }
        public void OnPointerDown(PointerEventData eventData) => isPressed = true;
        public void OnPointerUp(PointerEventData eventData) => isPressed = false;
    }

    public class ModalPopInAnimator : MonoBehaviour
    {
        private const float AnimDuration = 0.16f;

        private RectTransform targetCardRect;
        private CanvasGroup targetCanvasGroup;
        private Image targetBackdrop;
        private Color targetBackdropColor;
        private Image targetAura;
        private Color baseAuraColor;
        private bool isConfigured;
        private float animElapsed;
        private bool isAnimating;

        public void Configure(RectTransform cardRect, CanvasGroup canvasGroup, Image backdrop, Color backdropColor, Image aura = null)
        {
            targetCardRect = cardRect;
            targetCanvasGroup = canvasGroup;
            targetBackdrop = backdrop;
            targetBackdropColor = backdropColor;
            targetAura = aura;
            if (aura != null) baseAuraColor = aura.color;
            isConfigured = true;
            animElapsed = 0f;
            isAnimating = true;
            ApplyProgress(0f);
        }

        private void OnEnable()
        {
            if (!isConfigured) return;
            animElapsed = 0f;
            isAnimating = true;
            ApplyProgress(0f);
        }

        private void Update()
        {
            if (!isConfigured) return;

            if (isAnimating)
            {
                animElapsed += Time.unscaledDeltaTime;
                float progress = Mathf.Clamp01(animElapsed / AnimDuration);
                ApplyProgress(progress);
                if (progress >= 1f) isAnimating = false;
            }
            else if (targetAura != null)
            {
                Color c = baseAuraColor;
                c.a = baseAuraColor.a * (0.82f + 0.24f * Mathf.Sin(Time.unscaledTime * 2f));
                targetAura.color = c;
            }
        }

        private void ApplyProgress(float progress)
        {
            float eased = EaseOutBack(progress);
            float alpha = Mathf.SmoothStep(0f, 1f, progress);

            if (targetCardRect != null)
            {
                float scale = Mathf.Lerp(0.88f, 1f, eased);
                targetCardRect.localScale = new Vector3(scale, scale, 1f);
            }
            if (targetCanvasGroup != null) targetCanvasGroup.alpha = alpha;
            if (targetBackdrop != null)
            {
                targetBackdrop.color = new Color(targetBackdropColor.r, targetBackdropColor.g, targetBackdropColor.b, targetBackdropColor.a * alpha);
            }
        }
    }
    public struct ModalFrameRefs
    {
        public RectTransform CardRect;
        public CanvasGroup CanvasGroup;
        public Image AuraImage;
    }

    public static float EaseOutBack(float t)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float x = t - 1f;
        return 1f + c3 * x * x * x + c1 * x * x;
    }

    public static void ConfigureFullScreenBackdrop(RectTransform rootRect, Image backdropImage, Sprite squareSprite, Color backdropColor)
    {
        if (rootRect != null)
        {
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.one;
            rootRect.anchoredPosition = Vector2.zero;
            rootRect.sizeDelta = Vector2.zero;
            rootRect.pivot = new Vector2(0.5f, 0.5f);
        }

        if (backdropImage != null)
        {
            backdropImage.sprite = squareSprite;
            backdropImage.type = Image.Type.Simple;
            backdropImage.color = backdropColor;
            backdropImage.raycastTarget = true;
        }
    }

    public static ModalFrameRefs CreateFramedModalCard(
        Transform parent,
        string cardName,
        Vector2 cardSize,
        Color borderColor,
        Color fillColor,
        Color trimColor,
        Color cornerColor,
        Color auraColor,
        Sprite squareSprite,
        Sprite diskSprite)
    {
        GameObject auraObj = new GameObject(cardName + "Aura", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        auraObj.transform.SetParent(parent, false);
        RectTransform auraRect = auraObj.GetComponent<RectTransform>();
        auraRect.anchorMin = new Vector2(0.5f, 0.5f);
        auraRect.anchorMax = new Vector2(0.5f, 0.5f);
        auraRect.anchoredPosition = Vector2.zero;
        auraRect.sizeDelta = cardSize + new Vector2(160f, 140f);
        Image auraImg = auraObj.GetComponent<Image>();
        auraImg.sprite = diskSprite;
        auraImg.color = auraColor;
        auraImg.raycastTarget = false;

        GameObject cardObj = new GameObject(cardName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup));
        cardObj.transform.SetParent(parent, false);
        RectTransform cardRect = cardObj.GetComponent<RectTransform>();
        cardRect.anchorMin = new Vector2(0.5f, 0.5f);
        cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.anchoredPosition = Vector2.zero;
        cardRect.sizeDelta = cardSize;

        Image cardBg = cardObj.GetComponent<Image>();
        cardBg.sprite = ProceduralArtHelper.CreatePixelCardSprite(40, 40, 3, borderColor, fillColor, bevelTop: true);
        cardBg.type = Image.Type.Sliced;
        cardBg.color = Color.white;
        cardBg.raycastTarget = true;

        CanvasGroup cg = cardObj.GetComponent<CanvasGroup>();
        cg.alpha = 1f;

        float halfW = cardSize.x * 0.5f - 14f;
        float halfH = cardSize.y * 0.5f - 14f;

        CreateImage("TopTrimBar", cardRect, squareSprite, trimColor, new Vector2(0f, halfH + 2f), new Vector2(cardSize.x - 48f, 4f)).raycastTarget = false;
        CreateImage("CornerTL", cardRect, squareSprite, cornerColor, new Vector2(-halfW, halfH), new Vector2(10f, 10f)).raycastTarget = false;
        CreateImage("CornerTR", cardRect, squareSprite, cornerColor, new Vector2(halfW, halfH), new Vector2(10f, 10f)).raycastTarget = false;
        CreateImage("CornerBL", cardRect, squareSprite, cornerColor, new Vector2(-halfW, -halfH), new Vector2(10f, 10f)).raycastTarget = false;
        CreateImage("CornerBR", cardRect, squareSprite, cornerColor, new Vector2(halfW, -halfH), new Vector2(10f, 10f)).raycastTarget = false;

        return new ModalFrameRefs
        {
            CardRect = cardRect,
            CanvasGroup = cg,
            AuraImage = auraImg
        };
    }

    public static void ConfigureActionButton(
        Button button,
        string label,
        Color fillColor,
        Color borderColor,
        Color textColor,
        Vector2 pos,
        Vector2 size,
        float fontSize,
        TMP_FontAsset overrideFont = null)
    {
        if (button == null) return;

        if (button.TryGetComponent(out Animator animator))
        {
            animator.enabled = false;
        }
        button.transition = Selectable.Transition.ColorTint;

        RectTransform rt = button.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        rt.localScale = Vector3.one;

        if (button.GetComponent<ButtonHoverScale>() == null)
        {
            button.gameObject.AddComponent<ButtonHoverScale>();
        }

        Image btnImage = button.GetComponent<Image>();
        if (btnImage != null)
        {
            btnImage.sprite = ProceduralArtHelper.CreatePixelCardSprite(36, 18, 2, borderColor, fillColor, bevelTop: true);
            btnImage.type = Image.Type.Sliced;
            btnImage.pixelsPerUnitMultiplier = 1.5f;
            btnImage.color = Color.white;
            btnImage.raycastTarget = true;
        }

        ColorBlock cb = button.colors;
        cb.normalColor = new Color(0.92f, 0.95f, 1f, 1f);
        cb.highlightedColor = Color.white;
        cb.pressedColor = new Color(0.72f, 0.76f, 0.84f, 1f);
        cb.selectedColor = Color.white;
        cb.disabledColor = new Color(0.85f, 0.88f, 0.92f, 0.90f);
        cb.fadeDuration = 0.08f;
        button.colors = cb;

        TMP_Text btnText = button.GetComponentInChildren<TMP_Text>(true);
        if (btnText == null && label != null)
        {
            btnText = CreateText("Label", rt, label, fontSize, textColor, Vector2.zero, size - new Vector2(16f, 8f), overrideFont);
            btnText.rectTransform.anchorMin = Vector2.zero;
            btnText.rectTransform.anchorMax = Vector2.one;
            btnText.rectTransform.anchoredPosition = Vector2.zero;
            btnText.rectTransform.sizeDelta = new Vector2(-20f, -8f);
        }

        if (btnText != null)
        {
            if (overrideFont != null)
            {
                btnText.font = overrideFont;
                btnText.fontSharedMaterial = overrideFont.material;
            }
            if (label != null)
            {
                btnText.text = label;
            }
            btnText.enableAutoSizing = false;
            btnText.fontSize = fontSize;
            btnText.fontStyle = FontStyles.Bold;
            btnText.color = textColor;
            btnText.characterSpacing = 1.5f;
            btnText.alignment = TextAlignmentOptions.Center;
            btnText.raycastTarget = false;
        }
    }

    public static Image CreateImage(string objName, Transform parent, Sprite sprite, Color color, Vector2 pos, Vector2 size)
    {
        GameObject obj = new GameObject(objName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Image img = obj.GetComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        return img;
    }

    public static TMP_Text CreateText(
        string objName,
        Transform parent,
        string text,
        float fontSize,
        Color color,
        Vector2 pos,
        Vector2 size,
        TMP_FontAsset font = null,
        Material fontMaterial = null)
    {
        GameObject obj = new GameObject(objName, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        if (fontMaterial != null) tmp.fontSharedMaterial = fontMaterial;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
        return tmp;
    }
}
