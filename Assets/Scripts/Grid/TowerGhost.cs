using UnityEngine;

public class TowerGhost : MonoBehaviour
{
    [Tooltip("Assign a URP Transparent material (Surface Type: Transparent).")]
    [SerializeField] private Material ghostMaterial;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");

    private GameObject _currentVisual;
    private TowerData _currentData;
    private Renderer[] _renderers;
    private MaterialPropertyBlock _propBlock;

    private void Awake()
    {
        _propBlock = new MaterialPropertyBlock();

        // Fallback if no material is assigned in the Inspector
        if (ghostMaterial == null)
        {
            Shader urpUnlit = Shader.Find("Universal Render Pipeline/Unlit");
            ghostMaterial = new Material(urpUnlit != null ? urpUnlit : Shader.Find("Sprites/Default"));
        }
    }

    public void SetTower(TowerData data)
    {
        if (_currentData == data && _currentVisual != null) return;

        Clear();
        _currentData = data;
        if (data == null || data.prefab == null) return;

        _currentVisual = Instantiate(data.prefab.gameObject, transform);
        _currentVisual.name = $"Ghost_{data.towerName}";
        _currentVisual.transform.localPosition = Vector3.zero;
        _currentVisual.transform.localRotation = Quaternion.identity;

        // Disable and strip gameplay scripts & colliders so the ghost never shoots or blocks clicks
        foreach (MonoBehaviour mb in _currentVisual.GetComponentsInChildren<MonoBehaviour>(true))
        {
            mb.enabled = false;
            Destroy(mb);
        }

        foreach (Collider col in _currentVisual.GetComponentsInChildren<Collider>(true))
        {
            col.enabled = false;
            Destroy(col);
        }

        SetLayerRecursively(_currentVisual, LayerMask.NameToLayer("Ignore Raycast"));

        _renderers = _currentVisual.GetComponentsInChildren<Renderer>(true);
        foreach (Renderer r in _renderers)
        {
            Material[] mats = new Material[r.sharedMaterials.Length];
            for (int i = 0; i < mats.Length; i++)
            {
                mats[i] = ghostMaterial;
            }
            r.sharedMaterials = mats;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
        }

        Hide();
    }

    public void Show(Vector3 worldPos, Color tint)
    {
        if (_currentVisual == null) return;

        _currentVisual.SetActive(true);
        transform.position = worldPos;

        _propBlock.SetColor(BaseColorId, tint);
        _propBlock.SetColor(ColorId, tint);

        for (int i = 0; i < _renderers.Length; i++)
        {
            if (_renderers[i] != null)
                _renderers[i].SetPropertyBlock(_propBlock);
        }
    }

    public void Hide()
    {
        if (_currentVisual != null)
            _currentVisual.SetActive(false);
    }

    public void Clear()
    {
        if (_currentVisual != null)
        {
            Destroy(_currentVisual);
            _currentVisual = null;
        }
        _currentData = null;
        _renderers = null;
    }

    private static void SetLayerRecursively(GameObject obj, int layer)
    {
        if (layer < 0) return;
        obj.layer = layer;
        foreach (Transform child in obj.transform)
        {
            SetLayerRecursively(child.gameObject, layer);
        }
    }
}