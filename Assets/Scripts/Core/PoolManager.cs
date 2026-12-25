using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance { get; private set; }

    private readonly Dictionary<Projectile, ObjectPool<Projectile>> _projectilePools = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public Projectile GetProjectile(Projectile prefab, Vector3 position, Quaternion rotation)
    {
        if (!_projectilePools.TryGetValue(prefab, out ObjectPool<Projectile> pool))
        {
            pool = new ObjectPool<Projectile>(
                createFunc: () => Instantiate(prefab, transform),
                actionOnGet: p => p.gameObject.SetActive(true),
                actionOnRelease: p => p.gameObject.SetActive(false),
                actionOnDestroy: p => Destroy(p.gameObject),
                collectionCheck: true,
                defaultCapacity: 16,
                maxSize: 128
            );
            _projectilePools[prefab] = pool;
        }

        Projectile instance = pool.Get();
        instance.transform.SetPositionAndRotation(position, rotation);
        instance.SetReleaseCallback(p => pool.Release(p));
        return instance;
    }
}