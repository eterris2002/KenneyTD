using System;
using UnityEngine;

public class EnemyMover : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float waypointThreshold = 0.05f;

    private WaypointPath _path;
    private float _baseSpeed;
    private float _slowMultiplier = 1f;
    private float _slowTimer;
    private int _currentIndex;
    private bool _isMoving;

    public float DistanceTraveled { get; private set; }
    public event Action OnPathCompleted;

    public void Initialize(WaypointPath path, float moveSpeed)
    {
        _path = path;
        _baseSpeed = moveSpeed;
        _slowMultiplier = 1f;
        _slowTimer = 0f;
        _currentIndex = 0;
        DistanceTraveled = 0f;

        if (_path == null || _path.Count == 0)
        {
            _isMoving = false;
            return;
        }

        transform.position = _path.GetWaypointPosition(0);
        _currentIndex = 1;
        _isMoving = _path.Count > 1;
    }

    public void ApplySlow(float slowPercent, float duration)
    {
        if (slowPercent <= 0f || duration <= 0f) return;

        float newMultiplier = Mathf.Clamp(1f - slowPercent, 0.1f, 1f);
        // Keep the strongest slow; always refresh duration if equal or stronger
        if (newMultiplier <= _slowMultiplier)
        {
            _slowMultiplier = newMultiplier;
            _slowTimer = Mathf.Max(_slowTimer, duration);
        }
    }

    private void Update()
    {
        if (!_isMoving) return;

        if (_slowTimer > 0f)
        {
            _slowTimer -= Time.deltaTime;
            if (_slowTimer <= 0f)
            {
                _slowMultiplier = 1f;
            }
        }

        Vector3 target = _path.GetWaypointPosition(_currentIndex);
        Vector3 toTarget = target - transform.position;
        float step = _baseSpeed * _slowMultiplier * Time.deltaTime;

        // Rotate smoothly on the Y-axis toward the next waypoint
        Vector3 flatDir = new(toTarget.x, 0f, toTarget.z);
        if (flatDir.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(flatDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }

        transform.position = Vector3.MoveTowards(transform.position, target, step);
        DistanceTraveled += step;

        if ((target - transform.position).sqrMagnitude <= waypointThreshold * waypointThreshold)
        {
            _currentIndex++;
            if (_currentIndex >= _path.Count)
            {
                _isMoving = false;
                OnPathCompleted?.Invoke();
            }
        }
    }
}