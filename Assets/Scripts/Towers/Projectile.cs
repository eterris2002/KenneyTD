using System;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float hitThreshold = 0.2f;

    private static readonly Collider[] SplashBuffer = new Collider[24];

    private Enemy _target;
    private Vector3 _lastTargetPosition;
    private TowerData _data;
    private LayerMask _enemyLayer;
    private Action<Projectile> _releaseCallback;
    private bool _isReleased;

    public void SetReleaseCallback(Action<Projectile> callback)
    {
        _releaseCallback = callback;
    }

    public void Launch(Enemy target, TowerData data, LayerMask enemyLayer)
    {
        _target = target;
        _lastTargetPosition = target.transform.position;
        _data = data;
        _enemyLayer = enemyLayer;
        _isReleased = false;
    }

    private void Update()
    {
        if (_isReleased || _data == null) return;

        bool targetAlive = _target != null && _target.CurrentHealth > 0f;
        if (targetAlive)
        {
            _lastTargetPosition = _target.transform.position;
        }

        Vector3 toTarget = _lastTargetPosition - transform.position;
        float step = _data.projectileSpeed * Time.deltaTime;

        if (toTarget.sqrMagnitude <= hitThreshold * hitThreshold || step * step >= toTarget.sqrMagnitude)
        {
            ApplyImpact(targetAlive);
            Release();
            return;
        }

        transform.position += toTarget.normalized * step;
        transform.forward = toTarget.normalized;
    }

    private void ApplyImpact(bool targetAlive)
    {
        if (_data.impactSound != null)
            AudioManager.Instance?.PlaySFX(_data.impactSound, 0.85f);

        if (_data.impactVfxPrefab != null)
        {
            GameObject vfx = Instantiate(_data.impactVfxPrefab, _lastTargetPosition, Quaternion.identity);
            Destroy(vfx, 2f);
        }
        
        if (_data.splashRadius > 0f)
        {
            int hits = Physics.OverlapSphereNonAlloc(_lastTargetPosition, _data.splashRadius, SplashBuffer, _enemyLayer);
            for (int i = 0; i < hits; i++)
            {
                Enemy enemy = SplashBuffer[i].GetComponentInParent<Enemy>();
                if (enemy != null && enemy.CurrentHealth > 0f)
                {
                    ApplyEffectsTo(enemy);
                }
            }
        }
        else if (targetAlive)
        {
            ApplyEffectsTo(_target);
        }
    }

    private void ApplyEffectsTo(Enemy enemy)
    {
        enemy.TakeDamage(_data.damage);
        if (_data.slowPercent > 0f && _data.slowDuration > 0f)
        {
            enemy.ApplySlow(_data.slowPercent, _data.slowDuration);
        }
    }

    private void Release()
    {
        if (_isReleased) return;
        _isReleased = true;
        _target = null;

        if (_releaseCallback != null)
            _releaseCallback.Invoke(this);
        else
            Destroy(gameObject);
    }
}