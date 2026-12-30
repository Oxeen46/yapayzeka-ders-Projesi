// Kaynak: ders, 8. ve 9. hafta
using UnityEngine;

public static class SteeringBehaviors
{
    public static Vector3 Flat(Vector3 a)
    {
        return new Vector3(a.x, 0f, a.z);
    }

    public static Vector3 Seek(Vehicle v, Vector3 target)
    {
        Vector3 desired = Flat(target - v.transform.position).normalized * v.maxSpeed;
        // ÇALIŞ: Seek
        return desired - v.Velocity;
    }

    public static Vector3 Flee(Vehicle v, Vector3 threat, float panicDistance)
    {
        Vector3 away = Flat(v.transform.position - threat);
        if (away.magnitude > panicDistance) return Vector3.zero;
        // ÇALIŞ: Flee
        return away.normalized * v.maxSpeed - v.Velocity;
    }

    public static Vector3 Arrive(Vehicle v, Vector3 target, float slowingRadius)
    {
        Vector3 toTarget = Flat(target - v.transform.position);
        float distance = toTarget.magnitude;
        if (distance < 0.05f) return -v.Velocity;

        // ÇALIŞ: Arrive
        float speed = v.maxSpeed * Mathf.Min(distance / slowingRadius, 1f);
        return toTarget / distance * speed - v.Velocity;
    }

    public static Vector3 Stop(Vehicle v)
    {
        return -v.Velocity;
    }

    public static Vector3 Pursuit(Vehicle v, Vector3 targetPos, Vector3 targetVel)
    {
        Vector3 toTarget = Flat(targetPos - v.transform.position);
        bool ahead = Vector3.Dot(toTarget, v.transform.forward) > 0f;
        bool facing = Vector3.Dot(v.transform.forward, targetVel.normalized) < -0.95f;
        if (ahead && facing) return Seek(v, targetPos);

        float lookAhead = toTarget.magnitude / (v.maxSpeed + targetVel.magnitude);
        // ÇALIŞ: Pursuit
        return Seek(v, targetPos + targetVel * lookAhead);
    }

    public static Vector3 Evade(Vehicle v, Vector3 threatPos, Vector3 threatVel, float panicDistance)
    {
        Vector3 toThreat = Flat(threatPos - v.transform.position);
        float lookAhead = toThreat.magnitude / (v.maxSpeed + threatVel.magnitude);
        // ÇALIŞ: Evade
        return Flee(v, threatPos + threatVel * lookAhead, panicDistance);
    }

    public static Vector3 Wander(Vehicle v, ref Vector3 wanderTarget, float radius, float distance, float jitter)
    {
        float step = jitter * Time.fixedDeltaTime;
        wanderTarget += new Vector3(Random.Range(-1f, 1f) * step, 0f, Random.Range(-1f, 1f) * step);
        // ÇALIŞ: Wander
        wanderTarget = wanderTarget.normalized * radius;
        Vector3 local = wanderTarget + Vector3.forward * distance;
        return Flat(v.transform.rotation * local);
    }

    public static Vector3 AvoidObstacles(Vehicle v, float lookDistance, float radius, LayerMask obstacles)
    {
        Vector3 forward = v.Velocity.magnitude > 0.1f ? v.Velocity.normalized : v.transform.forward;
        Vector3 origin = v.transform.position + Vector3.up * 0.6f;
        Vector3 push = Vector3.zero;

        for (int i = -1; i <= 1; i++)
        {
            Vector3 direction = Quaternion.Euler(0f, i * 35f, 0f) * forward;
            float length = i == 0 ? lookDistance : lookDistance * 0.7f;
            if (!Physics.SphereCast(origin, radius, direction, out RaycastHit hit, length, obstacles)) continue;

            // ÇALIŞ: engelden kaçınma
            float closeness = 1f - hit.distance / length;
            Vector3 normal = Flat(hit.normal).normalized;
            Vector3 side = Vector3.Cross(Vector3.up, normal);
            if (Vector3.Dot(side, forward) < 0f) side = -side;
            push += (normal + side * 0.6f) * closeness * v.maxForce;
        }
        return push;
    }

    public static Vector3 HidingPoint(Collider obstacle, Vector3 hunter, float margin)
    {
        Vector3 center = Flat(obstacle.bounds.center);
        // ÇALIŞ: saklanma noktası (Hide)
        Vector3 away = (center - Flat(hunter)).normalized;
        Vector3 backSide = obstacle.ClosestPoint(center + away * 50f + Vector3.up * 0.5f);
        return Flat(backSide) + away * margin;
    }
}
