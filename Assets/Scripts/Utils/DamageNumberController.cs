using UnityEngine;

public class DamageNumberController : MonoBehaviour
{
    public static DamageNumberController Instance;
    public DamageNumber prefab;

    private void Awake(){
        if (Instance != null && Instance != this){
            Destroy(this);
        } else {
            Instance = this;
        }
    }

    public void CreateNumber(float value, Vector3 location){
        if (prefab == null) return;
        DamageNumber damageNumber = Instantiate(prefab, location, transform.rotation, transform);
        damageNumber.SetValue(Mathf.RoundToInt(value));
    }

    /// <summary>
    /// Hiển thị sát thương người chơi vừa nhận bằng chữ nổi màu đỏ/cam trên đầu nhân vật.
    /// </summary>
    public void CreatePlayerDamageNumber(float value, Vector3 location, bool isBurn = false){
        if (prefab == null) return;
        float clamped = Mathf.Max(0.1f, value);
        string text = Mathf.Abs(clamped - Mathf.Round(clamped)) >= 0.05f
            ? $"-{clamped:0.#}"
            : $"-{Mathf.Max(1, Mathf.RoundToInt(clamped))}";
        Color color = isBurn ? new Color(1f, 0.52f, 0.16f, 1f) : new Color(1f, 0.22f, 0.24f, 1f);
        float scale = isBurn ? 0.95f : 1.18f;

        DamageNumber damageNumber = Instantiate(prefab, location, transform.rotation, transform);
        damageNumber.SetDisplay(text, color, scale);
    }
}
