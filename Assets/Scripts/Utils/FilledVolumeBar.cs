using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Thanh chỉnh âm lượng dùng 2 Image chồng lên nhau (nền dưới + fill Image Type = Filled bên trên),
/// hỗ trợ cả click/kéo chuột trên PC lẫn chạm/kéo ngón tay trên điện thoại.
/// </summary>
public class FilledVolumeBar : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    [SerializeField] private Image fillImage;
    [SerializeField] private float minValue = 0.0001f;
    [SerializeField] private float maxValue = 1f;

    private RectTransform barRect;
    public float Value { get; private set; } = 1f;
    public event Action<float> OnValueChanged;

    private void Awake()
    {
        barRect = GetComponent<RectTransform>();
        ConfigureFillImage();
    }

    private void ConfigureFillImage()
    {
        if (fillImage == null)
        {
            Image[] images = GetComponentsInChildren<Image>(true);
            if (images.Length > 0)
            {
                fillImage = images[images.Length - 1];
            }
        }

        if (fillImage != null)
        {
            fillImage.type = Image.Type.Filled;
            fillImage.fillMethod = Image.FillMethod.Horizontal;
            fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
            fillImage.raycastTarget = false;
        }
    }

    public void SetValueWithoutNotify(float value)
    {
        ConfigureFillImage();
        Value = Mathf.Clamp(value, minValue, maxValue);
        if (fillImage != null)
        {
            fillImage.fillAmount = Mathf.InverseLerp(0f, maxValue, Value);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        UpdateFromPointer(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        UpdateFromPointer(eventData);
    }

    private void UpdateFromPointer(PointerEventData eventData)
    {
        if (barRect == null) barRect = GetComponent<RectTransform>();
        if (barRect == null || eventData == null) return;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(barRect, eventData.position, eventData.pressEventCamera, out Vector2 localPos))
        {
            return;
        }

        Rect rect = barRect.rect;
        if (rect.width <= 0.01f) return;

        float normalized = Mathf.Clamp01((localPos.x - rect.xMin) / rect.width);
        float newValue = Mathf.Clamp(normalized * maxValue, minValue, maxValue);
        SetValueWithoutNotify(newValue);
        OnValueChanged?.Invoke(Value);

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }
}
