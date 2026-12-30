using UnityEngine;

public static class Areas
{
    public static Vector3 Clamp(Bounds area, Vector3 point, float margin)
    {
        return new Vector3(
            Mathf.Clamp(point.x, area.min.x + margin, area.max.x - margin), 0f,
            Mathf.Clamp(point.z, area.min.z + margin, area.max.z - margin));
    }
}
