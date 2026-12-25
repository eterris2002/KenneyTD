using UnityEngine;

public class Tower : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TowerData data;
    [SerializeField] private Transform turretPivot;
    [SerializeField] private Transform firePoint;
    [SerializeField] private LayerMask enemyLayer;

    [Header("Aiming")]
    [SerializeField] private float turnSpeed = 12f;

    private readonly Collider[] _hitBuffer = new Collider[32];
    private TargetingMode _targetingMode;
    private Enemy _currentTarget;
    private float _fireCooldown;

    public event System.Action OnFired;

    public TowerData Data => data;

    public void Initialize(TowerData towerData)
    {
        data = towerData;
        _targetingMode = data.defaultTargeting;
    }

    private void Start()
    {
        if (data != null)
        {
            _targetingMode = data.defaultTargeting;
        }
    }

    private void Update()
    {
        if (data == null) return;

        _fireCooldown -= Time.deltaTime;
        _currentTarget = AcquireTarget();

        if (_currentTarget == null) return;

        AimAt(_currentTarget.transform.position);

        if (_fireCooldown <= 0f)
        {
            Fire(_currentTarget);
            _fireCooldown = 1f / data.fireRate;
        }
    }

    private Enemy AcquireTarget()
    {
        int hitCount = Physics.OverlapSphereNonAlloc(transform.position, data.range, _hitBuffer, enemyLayer);
        Enemy bestTarget = null;
        float bestScore = float.MinValue;

        for (int i = 0; i < hitCount; i++)
        {
            Enemy enemy = _hitBuffer[i].GetComponentInParent<Enemy>();
            if (enemy == null || enemy.CurrentHealth <= 0f)
                continue;

            float score = EvaluateTarget(enemy);
            if (score > bestScore)
            {
                bestScore = score;
                bestTarget = enemy;
            }
        }

        return bestTarget;
    }

    private float EvaluateTarget(Enemy enemy)
    {
        return _targetingMode switch
        {
            TargetingMode.First     => enemy.Mover.DistanceTraveled,
            TargetingMode.Closest   => -(enemy.transform.position - transform.position).sqrMagnitude,
            TargetingMode.Strongest => enemy.CurrentHealth,
            TargetingMode.Weakest   => -enemy.CurrentHealth,
            _                       => enemy.Mover.DistanceTraveled
        };
    }

    private void AimAt(Vector3 targetPos)
    {
        if (turretPivot == null) return;

        Vector3 flatDir = targetPos - turretPivot.position;
        flatDir.y = 0f;

        if (flatDir.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(flatDir);
            turretPivot.rotation = Quaternion.Slerp(turretPivot.rotation, targetRot, turnSpeed * Time.deltaTime);
        }
    }

    private void Fire(Enemy target)
    {
        if (data.projectilePrefab == null || PoolManager.Instance == null) return;

        Transform origin = firePoint != null ? firePoint : transform;
        Projectile proj = PoolManager.Instance.GetProjectile(data.projectilePrefab, origin.position, origin.rotation);
        proj.Launch(target, data, enemyLayer);
        OnFired?.Invoke();
        AudioManager.Instance?.PlaySFX(data.fireSound);
    }

    private void OnDrawGizmosSelected()
    {
        if (data == null) return;
        Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.5f);
        Gizmos.DrawWireSphere(transform.position, data.range);
    }

public int TotalInvestedGold { get; private set; }
public TargetingMode CurrentTargeting => _targetingMode;

public void Initialize(TowerData towerData, int priorInvestedGold = 0, TargetingMode? overrideTargeting = null)
{
    data = towerData;
    TotalInvestedGold = priorInvestedGold + towerData.buildCost;
    _targetingMode = overrideTargeting ?? data.defaultTargeting;
}

public int GetSellValue(float refundRate = 0.7f)
{
    return Mathf.RoundToInt(TotalInvestedGold * refundRate);
}

public TargetingMode CycleTargetingMode()
{
    int next = ((int)_targetingMode + 1) % System.Enum.GetValues(typeof(TargetingMode)).Length;
    _targetingMode = (TargetingMode)next;
    return _targetingMode;
}
}