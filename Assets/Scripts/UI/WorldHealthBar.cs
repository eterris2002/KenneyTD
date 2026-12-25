using UnityEngine;
using UnityEngine.UI;

public class WorldHealthBar : MonoBehaviour
{
    [SerializeField] private Enemy enemy;
    [SerializeField] private Image fillImage;
    [SerializeField] private GameObject barRoot;
    [SerializeField] private bool hideWhenFull = false;

    [Header("Colors")]
    [SerializeField] private Color fullHealthColor = new(0.2f, 0.85f, 0.35f);
    [Tooltip("Keep green if using a red Background, or switch to red/orange when damaged.")]
    [SerializeField] private Color damagedColor = new(0.2f, 0.85f, 0.35f);

    private Camera _mainCamera;

    private void Awake()
    {
        _mainCamera = Camera.main;
        if (enemy == null)
            enemy = GetComponentInParent<Enemy>();
    }

    private void OnEnable()
    {
        if (enemy != null)
            enemy.OnHealthChanged += HandleHealthChanged;
    }

    private void OnDisable()
    {
        if (enemy != null)
            enemy.OnHealthChanged -= HandleHealthChanged;
    }

    private void HandleHealthChanged(float current, float max)
    {
        float ratio = max > 0f ? Mathf.Clamp01(current / max) : 0f;

        if (barRoot != null)
            barRoot.SetActive(!hideWhenFull || ratio < 0.999f);

        if (fillImage != null)
        {
            RectTransform rt = fillImage.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = new Vector2(ratio, 1f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            fillImage.color = ratio >= 0.999f ? fullHealthColor : damagedColor;
        }
    }

    private void LateUpdate()
    {
        if (_mainCamera == null) return;
        transform.rotation = _mainCamera.transform.rotation;
    }
}