using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class RangeIndicator : MonoBehaviour
{
    [SerializeField] private int segments = 48;
    [SerializeField] private float lineWidth = 0.08f;
    [SerializeField] private float yOffset = 0.12f;

    private LineRenderer _line;

    private void Awake()
    {
        _line = GetComponent<LineRenderer>();
        _line.useWorldSpace = false;
        _line.loop = true;
        _line.startWidth = lineWidth;
        _line.endWidth = lineWidth;
        _line.positionCount = segments;
        _line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        _line.receiveShadows = false;

        if (_line.sharedMaterial == null)
        {
            _line.material = new Material(Shader.Find("Sprites/Default"));
        }

        Hide();
    }

    public void Show(Vector3 worldCenter, float radius, Color color)
    {
        gameObject.SetActive(true);
        transform.position = new Vector3(worldCenter.x, worldCenter.y + yOffset, worldCenter.z);

        _line.startColor = color;
        _line.endColor = color;

        float angleStep = 360f / segments;
        for (int i = 0; i < segments; i++)
        {
            float rad = Mathf.Deg2Rad * (i * angleStep);
            _line.SetPosition(i, new Vector3(Mathf.Cos(rad) * radius, 0f, Mathf.Sin(rad) * radius));
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}