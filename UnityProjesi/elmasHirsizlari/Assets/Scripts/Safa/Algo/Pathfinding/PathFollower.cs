using System;
using UnityEngine;

[RequireComponent(typeof(Vehicle))]
public class PathFollower : MonoBehaviour
{
    [Header("Yol takibi")]
    public float cornerRadius = 0.6f;
    public float slowingRadius = 1.8f;
    public float arriveDistance = 0.5f;
    public float repathInterval = 0.5f;

    [Header("Zemin maliyetleri")]
    public AreaCost[] areaCosts;

    public Vector3[] Corners { get; private set; } = Array.Empty<Vector3>();
    public int CornerIndex { get; private set; }
    public Vector3 Destination { get; private set; }
    public bool HasPath => Corners.Length > 0;

    Vehicle vehicle;
    float nextRepath;

    void Awake()
    {
        vehicle = GetComponent<Vehicle>();
    }

    public Vector3 MoveTo(Vector3 destination)
    {
        bool targetMoved = Vector3.Distance(destination, Destination) > 0.75f;
        // ÇALIŞ: yolu yeniden hesaplama
        if (!HasPath || targetMoved || Time.time >= nextRepath) Recalculate(destination);
        return Follow();
    }

    public bool Recalculate(Vector3 destination)
    {
        Destination = destination;
        nextRepath = Time.time + repathInterval;
        Corners = FindPath(transform.position, destination);
        CornerIndex = Corners.Length > 1 ? 1 : 0;
        return HasPath;
    }

    public void Clear()
    {
        Corners = Array.Empty<Vector3>();
        CornerIndex = 0;
    }

    public bool Arrived()
    {
        return SteeringBehaviors.Flat(Destination - transform.position).magnitude <= arriveDistance;
    }

    Vector3 Follow()
    {
        if (!HasPath) return SteeringBehaviors.Stop(vehicle);

        while (CornerIndex < Corners.Length - 1 && FlatDistance(transform.position, Corners[CornerIndex]) < cornerRadius)
            CornerIndex++;

        Vector3 corner = Corners[CornerIndex];
        bool last = CornerIndex == Corners.Length - 1;
        // ÇALIŞ: yol takibi (Seek, Arrive)
        return last ? SteeringBehaviors.Arrive(vehicle, corner, slowingRadius) : SteeringBehaviors.Seek(vehicle, corner);
    }

    public Vector3[] FindPath(Vector3 from, Vector3 to) => NavMeshRoute.FindPath(from, to, areaCosts);

    public float CostOf(Vector3[] corners) => NavMeshRoute.CostOf(corners, areaCosts);

    static float FlatDistance(Vector3 a, Vector3 b)
    {
        return SteeringBehaviors.Flat(a - b).magnitude;
    }
}
