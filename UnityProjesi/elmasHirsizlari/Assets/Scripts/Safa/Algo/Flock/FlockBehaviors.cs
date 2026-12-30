// Kaynak: ders, 10. hafta
using System.Collections.Generic;
using UnityEngine;

public static class FlockBehaviors
{
    public static Vector3 Separation(Vehicle v, List<Vehicle> neighbours)
    {
        Vector3 force = Vector3.zero;
        foreach (Vehicle other in neighbours)
        {
            Vector3 away = SteeringBehaviors.Flat(v.transform.position - other.transform.position);
            float distance = Mathf.Max(away.magnitude, 0.1f);
            // ÇALIŞ: ayrılma (Separation)
            force += away.normalized / distance;
        }
        return force;
    }

    public static Vector3 Alignment(Vehicle v, List<Vehicle> neighbours)
    {
        if (neighbours.Count == 0) return Vector3.zero;
        Vector3 heading = Vector3.zero;
        foreach (Vehicle other in neighbours) heading += other.transform.forward;
        // ÇALIŞ: hizalanma (Alignment)
        return SteeringBehaviors.Flat(heading / neighbours.Count - v.transform.forward);
    }

    public static Vector3 Cohesion(Vehicle v, List<Vehicle> neighbours)
    {
        if (neighbours.Count == 0) return Vector3.zero;
        Vector3 center = Vector3.zero;
        foreach (Vehicle other in neighbours) center += other.transform.position;
        // ÇALIŞ: birleşme (Cohesion)
        return SteeringBehaviors.Seek(v, center / neighbours.Count).normalized;
    }
}
