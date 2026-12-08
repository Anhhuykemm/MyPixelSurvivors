using TMPro;
using UnityEngine;

public class DamageNumber : MonoBehaviour
{
    [SerializeField] private TMP_Text damageText;
    private float floatSpeed;
    private float age;
    private Color baseColor = Color.white;
    private bool hasBaseColor;

    void Start()
    {
        floatSpeed = Random.Range(0.45f, 1.35f);
        if (!hasBaseColor && damageText != null)
        {
            baseColor = damageText.color;
            hasBaseColor = true;
        }
        Destroy(gameObject, 1f);
    }

    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * floatSpeed;
        age += Time.deltaTime;
        if (damageText != null && age > 0.55f)
        {
            Color c = baseColor;
            c.a *= Mathf.Clamp01((1f - age) / 0.45f);
            damageText.color = c;
        }
    }

    public void SetValue(int value){
        SetDisplay(value.ToString(), Color.white, 1f);
    }

    public void SetDisplay(string text, Color color, float scaleMultiplier = 1f){
        if (damageText == null) return;
        damageText.text = text;
        baseColor = color;
        hasBaseColor = true;
        damageText.color = color;
        transform.localScale = Vector3.one * scaleMultiplier;
    }
}
