using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Tiện ích UI dùng chung cho các hộp thoại pixel-art phong cách Pokémon (Main Menu, Tutorial, Pause, Game Over):
/// dựng cửa sổ bo góc bậc thang, nút pixel nổi 3D, con trỏ chọn ▶ và chữ có bóng đổ sắc nét.
/// </summary>
public static class PixelModalUIHelper
{
    public static readonly Color PaletteCreamWhite = new Color(0.96f, 0.94f, 0.87f, 1f);
    public static readonly Color PaletteSoftSteel = new Color(0.76f, 0.82f, 0.90f, 1f);
    public static readonly Color PaletteGoldAccent = new Color(0.96f, 0.83f, 0.45f, 1f);
    public static readonly Color PaletteSageAccent = new Color(0.62f, 0.86f, 0.68f, 1f);
    public static readonly Color PaletteSubWindowFill = new Color(0.08f, 0.12f, 0.19f, 0.98f);
    public static readonly Color PaletteSubRimLight = new Color(0.40f, 0.51f, 0.65f, 1f);
    public static readonly Color PaletteSubRimMid = new Color(0.18f, 0.26f, 0.38f, 1f);

    private static readonly Dictionary<ProceduralArtHelper.PokemonButtonTone, Sprite> cachedButtonSprites
        = new Dictionary<ProceduralArtHelper.PokemonButtonTone, Sprite>();
    private static Sprite cachedDefaultWindowSprite;
    private static Sprite cachedSubWindowSprite;
    private static Sprite cachedCursorSprite;

    public static Sprite GetDefaultWindowSprite()
    {
        if (cachedDefaultWindowSprite == null)
        {
            cachedDefaultWindowSprite = ProceduralArtHelper.CreatePokemonWindowSprite();
        }
        return cachedDefaultWindowSprite;
    }

    public static Sprite GetSubWindowSprite()
    {
        if (cachedSubWindowSprite == null)
        {
            cachedSubWindowSprite = ProceduralArtHelper.CreatePokemonWindowSprite(
                PaletteSubWindowFill,
                PaletteSubRimLight,
                PaletteSubRimMid);
        }
        return cachedSubWindowSprite;
    }

    public static Sprite GetButtonSprite(ProceduralArtHelper.PokemonButtonTone tone)
    {
        if (!cachedButtonSprites.TryGetValue(tone, out Sprite sprite) || sprite == null)
        {
            sprite = ProceduralArtHelper.CreatePokemonButtonSprite(tone);
            cachedButtonSprites[tone] = sprite;
        }
        return sprite;
    }

    public static Sprite GetCursorSprite()
    {
        if (cachedCursorSprite == null)
        {
            cachedCursorSprite = ProceduralArtHelper.CreatePokemonCursorSprite();
        }
        return cachedCursorSprite;
    }

    public class ButtonHoverScale : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler
    {
        private Button ownerButton;
        private RectTransform rectTransform;
        private RectTransform cursorRect;
        private bool isHovered;
        private bool isSelected;
        private bool isPressed;
        private bool persistentCursor;
        private bool cursorEnabled = true;
        private Vector2 appliedPressOffset;
        private Vector2 cursorBasePos = new Vector2(18f, 1f);

        private void Awake()
        {
            ownerButton = GetComponent<Button>();
            rectTransform = GetComponent<RectTransform>();
        }

        public void ConfigureCursor(RectTransform cursor, bool forceVisible, bool allowCursor = true)
        {
            cursorRect = cursor;
            persistentCursor = forceVisible;
            cursorEnabled = allowCursor;
            if (cursorRect != null)
            {
                cursorBasePos = cursorRect.anchoredPosition;
            }
            UpdateVisualState();
        }

        private void OnDisable()
        {
            isHovered = false;
            isSelected = false;
            isPressed = false;
            ResetPressOffset();
            if (cursorRect != null)
            {
                cursorRect.gameObject.SetActive(persistentCursor && cursorEnabled && (ownerButton == null || ownerButton.IsInteractable()));
                cursorRect.anchoredPosition = cursorBasePos;
            }
        }

        private void Update()
        {
            UpdateVisualState();
        }

        private void UpdateVisualState()
        {
            bool interactable = ownerButton == null || ownerButton.IsInteractable();

            Vector2 desiredOffset = (interactable && isPressed) ? new Vector2(0f, -3f) : Vector2.zero;
            if (rectTransform != null && desiredOffset != appliedPressOffset)
            {
                rectTransform.anchoredPosition += (desiredOffset - appliedPressOffset);
                appliedPressOffset = desiredOffset;
            }

            if (cursorRect != null)
            {
                bool show = cursorEnabled && interactable && (persistentCursor || isHovered || isSelected);
                if (cursorRect.gameObject.activeSelf != show)
                {
                    cursorRect.gameObject.SetActive(show);
                }

                if (show)
                {
                    // Rung 2 nấc pixel cố định khi trỏ chuột hoặc chọn nút, giống menu Pokémon GBA
                    float bob = (persistentCursor || isHovered || isSelected)
                        ? Mathf.Round((Mathf.Sin(Time.unscaledTime * 8f) > 0f) ? 3f : 0f)
                        : 0f;
                    cursorRect.anchoredPosition = cursorBasePos + new Vector2(bob, 0f);
                }
            }
        }

        private void ResetPressOffset()
        {
            if (rectTransform != null && appliedPressOffset != Vector2.zero)
            {
                rectTransform.anchoredPosition -= appliedPressOffset;
                appliedPressOffset = Vector2.zero;
            }
        }

        public void OnPointerEnter(PointerEventData eventData) => isHovered = true;
        public void OnPointerExit(PointerEventData eventData) { isHovered = false; isPressed = false; }
        public void OnPointerDown(PointerEventData eventData) => isPressed = true;
        public void OnPointerUp(PointerEventData eventData) => isPressed = false;
        public void OnSelect(BaseEventData eventData) => isSelected = true;
        public void OnDeselect(BaseEventData eventData) => isSelected = false;
    }

    public class ModalPopInAnimator : MonoBehaviour
    {
        private const float AnimDuration = 0.13f;

        private RectTransform targetCardRect;
        private CanvasGroup targetCanvasGroup;
        private Image targetBackdrop;
        private Color targetBackdropColor;
        private bool isConfigured;
        private float animElapsed;
        private bool isAnimating;

        public void Configure(RectTransform cardRect, CanvasGroup canvasGroup, Image backdrop, Color backdropColor, Image unusedAura = null)
        {
            targetCardRect = cardRect;
            targetCanvasGroup = canvasGroup;
            targetBackdrop = backdrop;
            targetBackdropColor = backdropColor;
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
            if (!isConfigured || !isAnimating) return;

            animElapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(animElapsed / AnimDuration);
            ApplyProgress(progress);
            if (progress >= 1f) isAnimating = false;
        }

        private void ApplyProgress(float progress)
        {
            float eased = Mathf.SmoothStep(0f, 1f, progress);

            if (targetCardRect != null)
            {
                float scale = Mathf.Lerp(0.94f, 1f, eased);
                targetCardRect.localScale = new Vector3(scale, scale, 1f);
            }
            if (targetCanvasGroup != null) targetCanvasGroup.alpha = eased;
            if (targetBackdrop != null)
            {
                targetBackdrop.color = new Color(targetBackdropColor.r, targetBackdropColor.g, targetBackdropColor.b, targetBackdropColor.a * eased);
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
        return CreatePokemonModalCard(parent, cardName, cardSize);
    }

    public static ModalFrameRefs CreatePokemonModalCard(
        Transform parent,
        string cardName,
        Vector2 cardSize,
        Color? customFill = null,
        Color? customRimLight = null,
        Color? customRimMid = null)
    {
        GameObject cardObj = new GameObject(cardName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup));
        cardObj.transform.SetParent(parent, false);
        RectTransform cardRect = cardObj.GetComponent<RectTransform>();
        cardRect.anchorMin = new Vector2(0.5f, 0.5f);
        cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.anchoredPosition = Vector2.zero;
        cardRect.sizeDelta = cardSize;

        Image cardBg = cardObj.GetComponent<Image>();
        cardBg.sprite = (customFill.HasValue || customRimLight.HasValue || customRimMid.HasValue)
            ? ProceduralArtHelper.CreatePokemonWindowSprite(customFill, customRimLight, customRimMid)
            : GetDefaultWindowSprite();
        cardBg.type = Image.Type.Sliced;
        cardBg.pixelsPerUnitMultiplier = 1.6f;
        cardBg.color = Color.white;
        cardBg.raycastTarget = true;

        CanvasGroup cg = cardObj.GetComponent<CanvasGroup>();
        cg.alpha = 1f;

        return new ModalFrameRefs
        {
            CardRect = cardRect,
            CanvasGroup = cg,
            AuraImage = null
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
        ProceduralArtHelper.PokemonButtonTone inferredTone = InferButtonTone(fillColor, borderColor, button != null && !button.IsInteractable());
        ConfigurePokemonButton(button, label, inferredTone, textColor, pos, size, fontSize, overrideFont);
    }

    public static void ConfigurePokemonButton(
        Button button,
        string label,
        ProceduralArtHelper.PokemonButtonTone tone,
        Color textColor,
        Vector2 pos,
        Vector2 size,
        float fontSize,
        TMP_FontAsset overrideFont = null,
        bool persistentCursor = false,
        bool enableCursor = true)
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

        Image btnImage = button.GetComponent<Image>();
        if (btnImage != null)
        {
            btnImage.sprite = GetButtonSprite(tone);
            btnImage.type = Image.Type.Sliced;
            btnImage.pixelsPerUnitMultiplier = 1.5f;
            btnImage.color = Color.white;
            btnImage.raycastTarget = true;
        }

        ColorBlock cb = button.colors;
        cb.normalColor = new Color(0.95f, 0.96f, 0.99f, 1f);
        cb.highlightedColor = Color.white;
        cb.pressedColor = new Color(0.84f, 0.87f, 0.92f, 1f);
        cb.selectedColor = Color.white;
        cb.disabledColor = new Color(0.80f, 0.83f, 0.88f, 0.92f);
        cb.fadeDuration = 0.06f;
        button.colors = cb;

        TMP_Text btnText = button.GetComponentInChildren<TMP_Text>(true);
        if (btnText == null && label != null)
        {
            btnText = CreateText("Label", rt, label, fontSize, textColor, Vector2.zero, size - new Vector2(44f, 10f), overrideFont);
        }

        if (btnText != null)
        {
            RectTransform trt = btnText.rectTransform;
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.anchoredPosition = new Vector2(enableCursor ? 8f : 0f, 2f);
            trt.sizeDelta = new Vector2(enableCursor ? -44f : -20f, -10f);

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
            btnText.characterSpacing = 1f;
            btnText.alignment = TextAlignmentOptions.Center;
            btnText.raycastTarget = false;
            ApplyPixelShadow(btnText, new Vector2(2f, -2f));
        }

        RectTransform cursorRt = EnsureButtonCursor(rt);
        ButtonHoverScale feedback = button.GetComponent<ButtonHoverScale>();
        if (feedback == null)
        {
            feedback = button.gameObject.AddComponent<ButtonHoverScale>();
        }
        feedback.ConfigureCursor(cursorRt, persistentCursor, enableCursor);
    }

    private static RectTransform EnsureButtonCursor(RectTransform buttonRect)
    {
        Transform existing = buttonRect.Find("PokemonCursor");
        Image cursorImg;
        if (existing != null && existing.TryGetComponent(out Image found))
        {
            cursorImg = found;
        }
        else
        {
            GameObject cursorObj = new GameObject("PokemonCursor", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            cursorObj.transform.SetParent(buttonRect, false);
            cursorImg = cursorObj.GetComponent<Image>();
        }

        cursorImg.sprite = GetCursorSprite();
        cursorImg.type = Image.Type.Simple;
        cursorImg.preserveAspect = true;
        cursorImg.color = Color.white;
        cursorImg.raycastTarget = false;

        RectTransform crt = cursorImg.rectTransform;
        crt.anchorMin = new Vector2(0f, 0.5f);
        crt.anchorMax = new Vector2(0f, 0.5f);
        crt.pivot = new Vector2(0.5f, 0.5f);
        crt.anchoredPosition = new Vector2(20f, 1f);
        crt.sizeDelta = new Vector2(18f, 18f);
        cursorImg.gameObject.SetActive(false);
        return crt;
    }

    private static ProceduralArtHelper.PokemonButtonTone InferButtonTone(Color fillColor, Color borderColor, bool isDisabled)
    {
        if (isDisabled) return ProceduralArtHelper.PokemonButtonTone.Disabled;
        if (fillColor.r > fillColor.b + 0.10f && fillColor.g < 0.20f) return ProceduralArtHelper.PokemonButtonTone.MutedDanger;
        if (fillColor.g > fillColor.r + 0.08f && fillColor.g > fillColor.b) return ProceduralArtHelper.PokemonButtonTone.Primary;
        if (fillColor.r > 0.25f && fillColor.g > 0.18f && fillColor.b < 0.16f) return ProceduralArtHelper.PokemonButtonTone.Highlight;
        return ProceduralArtHelper.PokemonButtonTone.Standard;
    }

    public static void ApplyPixelShadow(Graphic graphic, Vector2? distance = null)
    {
        if (graphic == null) return;
        Shadow shadow = graphic.GetComponent<Shadow>();
        if (shadow == null) shadow = graphic.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0.03f, 0.05f, 0.09f, 0.96f);
        shadow.effectDistance = distance ?? new Vector2(2f, -2f);
        shadow.useGraphicAlpha = true;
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
