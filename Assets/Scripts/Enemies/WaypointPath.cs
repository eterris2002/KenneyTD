using System.Collections.Generic;
using UnityEngine;

public class WaypointPath : MonoBehaviour
{
    private readonly List<Transform> _waypoints = new();

    public int Count => _waypoints.Count;

    private void Awake()
    {
        CacheWaypoints();
    }

    private void OnValidate()
    {
        CacheWaypoints();
    }

    private void CacheWaypoints()
    {
        _waypoints.Clear();
        for (int i = 0; i < transform.childCount; i++)
        {
            _waypoints.Add(transform.GetChild(i));
        }
    }

    public Vector3 GetWaypointPosition(int index)
    {
        return _waypoints[index].position;
    }

    private void OnDrawGizmos()
    {
        if (transform.childCount < 2) return;

        Gizmos.color = Color.green;
        for (int i = 0; i < transform.childCount; i++)
        {
            Vector3 current = transform.GetChild(i).position;
            Gizmos.DrawSphere(current, 0.15f);

            if (i < transform.childCount - 1)
            {
                Vector3 next = transform.GetChild(i + 1).position;
                Gizmos.DrawLine(current, next);
            }
        }
    }
}