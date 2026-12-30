using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Vehicle))]
public class Butterfly : MonoBehaviour
{
    public Vehicle Vehicle { get; private set; }

    public bool Caged { get; private set; }

    Flock flock;
    Vector3 wanderTarget = Vector3.forward;
    float insideTime, scatterUntil, lastFlee;
    readonly List<Vehicle> neighbours = new();
    readonly List<Vehicle> tooClose = new();

    public void Init(Flock owner)
    {
        flock = owner;
        Vehicle = GetComponent<Vehicle>();
    }

    void FixedUpdate()
    {
        if (flock == null) return;
        FlockSettings s = flock.settings;
        Vector3 position = transform.position;

        Vector3 wander = SteeringBehaviors.Wander(Vehicle, ref wanderTarget, s.wanderRadius, s.wanderDistance, s.wanderJitter);
        UpdateCaged(position, s);
        if (Caged)
        {
            Vehicle.maxSpeed = s.calmSpeed;
            Vehicle.Force = wander * s.wanderWeight + StayInside(flock.CageBounds, 1.2f) * s.wallWeight;
            return;
        }

        flock.Grid.FindNeighbours(Vehicle, s.neighbourRadius, neighbours);
        flock.Grid.FindNeighbours(Vehicle, s.separationRadius, tooClose);

        Vector3 flee = Vector3.zero;
        foreach (Transform threat in flock.threats)
            if (threat.gameObject.activeInHierarchy)
                flee += SteeringBehaviors.Flee(Vehicle, threat.position, s.fleeDistance);

        if (flee != Vector3.zero) lastFlee = Time.time;
        bool scared = flee != Vector3.zero || Time.time < scatterUntil;
        Vehicle.maxSpeed = scared ? s.fleeSpeed : s.calmSpeed;

        // ÇALIŞ: sürü kuvvetlerinin ağırlıklı toplamı
        Vehicle.Force = FlockBehaviors.Separation(Vehicle, tooClose) * s.separationWeight
                      + FlockBehaviors.Alignment(Vehicle, neighbours) * s.alignmentWeight
                      + FlockBehaviors.Cohesion(Vehicle, neighbours) * s.cohesionWeight
                      + flee * s.fleeWeight
                      + wander * s.wanderWeight
                      + AvoidCage(s) * s.wallWeight
                      + StayInside(flock.HallBounds, s.wallDistance) * s.wallWeight;
    }

    bool Herded(FlockSettings s) => Time.time - lastFlee < s.herdMemory;

    Vector3 AvoidCage(FlockSettings s)
    {
        if (Herded(s)) return Vector3.zero;
        Vector3 away = SteeringBehaviors.Flat(transform.position - flock.CageBounds.center);
        return away.normalized * Mathf.Max(0f, s.cageAvoidDistance - away.magnitude);
    }

    void UpdateCaged(Vector3 position, FlockSettings s)
    {
        if (Caged) return;
        bool inside = Time.time > scatterUntil && Herded(s) && flock.CageBounds.Contains(new Vector3(position.x, flock.CageBounds.center.y, position.z));
        insideTime = inside ? insideTime + Time.fixedDeltaTime : 0f;
        if (insideTime < s.settleTime) return;
        Caged = true;
        SoundManager.Play(Sound.Chime, position);
    }

    Vector3 StayInside(Bounds area, float margin)
    {
        Vector3 p = transform.position;
        Vector3 push = Vector3.zero;
        push.x += Mathf.Max(0f, area.min.x + margin - p.x) - Mathf.Max(0f, p.x - (area.max.x - margin));
        push.z += Mathf.Max(0f, area.min.z + margin - p.z) - Mathf.Max(0f, p.z - (area.max.z - margin));
        return push;
    }

    public void Scatter(float duration)
    {
        Caged = false;
        insideTime = 0f;
        scatterUntil = Time.time + duration;
        transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        wanderTarget = Vector3.forward;
    }

    public void Place(Vector3 position)
    {
        Caged = false;
        insideTime = 0f;
        scatterUntil = 0f;
        lastFlee = float.NegativeInfinity;
        Vehicle.Teleport(position, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
    }
}
