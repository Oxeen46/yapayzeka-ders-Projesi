using System;
using UnityEngine;
using UnityEngine.AI;

[Serializable]
public struct AreaCost
{
    [Tooltip("NavMesh alanının adı (örneğin Islak)")]
    public string area;
    [Tooltip("Bu alanda 1 metre yürümenin maliyeti. Kuru zemin 1'dir.")]
    public float cost;
}

public static class NavMeshRoute
{
    public static Vector3[] FindPath(Vector3 from, Vector3 to, AreaCost[] areaCosts)
    {
        var path = new NavMeshPath();
        if (!NavMesh.SamplePosition(from, out NavMeshHit start, 2f, NavMesh.AllAreas)) return Array.Empty<Vector3>();
        if (!NavMesh.SamplePosition(to, out NavMeshHit end, 2f, NavMesh.AllAreas)) return Array.Empty<Vector3>();

        // ÇALIŞ: en ucuz yol (NavMesh, A*)
        NavMesh.CalculatePath(start.position, end.position, Filter(areaCosts), path);
        return path.status == NavMeshPathStatus.PathInvalid ? Array.Empty<Vector3>() : path.corners;
    }

    public static float CostOf(Vector3[] corners, AreaCost[] areaCosts)
    {
        const float step = 0.5f;
        float total = 0f;
        for (int i = 1; i < corners.Length; i++)
        {
            float length = Vector3.Distance(corners[i - 1], corners[i]);
            int pieces = Mathf.Max(1, Mathf.CeilToInt(length / step));
            for (int k = 0; k < pieces; k++)
            {
                Vector3 point = Vector3.Lerp(corners[i - 1], corners[i], (k + 0.5f) / pieces);
                // ÇALIŞ: yol maliyeti
                total += length / pieces * GroundCost(point, areaCosts);
            }
        }
        return total;
    }

    static float GroundCost(Vector3 point, AreaCost[] areaCosts)
    {
        if (!NavMesh.SamplePosition(point, out NavMeshHit hit, 1f, NavMesh.AllAreas)) return 1f;
        if (areaCosts == null) return 1f;
        foreach (AreaCost a in areaCosts)
            if (hit.mask == 1 << NavMesh.GetAreaFromName(a.area)) return a.cost;
        return 1f;
    }

    static NavMeshQueryFilter Filter(AreaCost[] areaCosts)
    {
        var filter = new NavMeshQueryFilter { agentTypeID = 0, areaMask = NavMesh.AllAreas };
        if (areaCosts == null) return filter;
        foreach (AreaCost a in areaCosts)
        {
            int index = NavMesh.GetAreaFromName(a.area);
            // ÇALIŞ: alan maliyeti
            if (index >= 0) filter.SetAreaCost(index, a.cost);
        }
        return filter;
    }
}
