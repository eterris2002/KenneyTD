using System.Collections.Generic;
using UnityEngine;

public class WaypointPath : MonoBehaviour
{
    private readonly List<Vector3> _positions = new();

    public int Count => _positions.Count;

    private void Awake()
    {
        if (_positions.Count == 0)
            CacheWaypoints();
    }

    private void OnValidate()
    {
        CacheWaypoints();
    }

    private void CacheWaypoints()
    {
        _positions.Clear();
        for (int i = 0; i < transform.childCount; i++)
        {
            _positions.Add(transform.GetChild(i).position);
        }
    }

    public void SetWaypoints(List<Vector3> worldPositions)
    {
        _positions.Clear();
        if (worldPositions != null)
        {
            _positions.AddRange(worldPositions);
        }
    }

    public Vector3 GetWaypointPosition(int index)
    {
        return _positions[index];
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        if (_positions.Count >= 2)
        {
            for (int i = 0; i < _positions.Count; i++)
            {
                Gizmos.DrawSphere(_positions[i], 0.15f);
                if (i < _positions.Count - 1)
                    Gizmos.DrawLine(_positions[i], _positions[i + 1]);
            }
            return;
        }

        if (transform.childCount < 2) return;

        for (int i = 0; i < transform.childCount; i++)
        {
            Vector3 current = transform.GetChild(i).position;
            Gizmos.DrawSphere(current, 0.15f);

            if (i < transform.childCount - 1)
                Gizmos.DrawLine(current, transform.GetChild(i + 1).position);
        }
    }
}
