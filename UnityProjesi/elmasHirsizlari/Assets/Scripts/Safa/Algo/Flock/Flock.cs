using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-50)]
public class Flock : MonoBehaviour, IResettable
{
    public Butterfly prefab;
    public FlockSettings settings;
    [Tooltip("Rapordaki ölçüm için 10, 50, 100 yapılabilir")]
    public int count = 12;
    [Tooltip("Komşu aramada ızgara kullanılsın mı?")]
    public bool useGrid = true;

    [Header("Sahne")]
    public BoxCollider hallArea;
    public BoxCollider cageArea;
    [Tooltip("Kelebeklerin kaçtığı karakterler: oyuncu ve ortak")]
    public Transform[] threats;

    public FlockGrid Grid { get; private set; }
    public List<Butterfly> Butterflies { get; } = new();
    public Bounds HallBounds { get; private set; }
    public Bounds CageBounds { get; private set; }

    public int CagedCount
    {
        get
        {
            int n = 0;
            foreach (Butterfly b in Butterflies) if (b.Caged) n++;
            return n;
        }
    }

    void Awake()
    {
        HallBounds = hallArea.bounds;
        CageBounds = cageArea.bounds;
        Grid = new FlockGrid(settings.neighbourRadius);
        for (int i = 0; i < count; i++)
        {
            Butterfly b = Instantiate(prefab, new Vector3(HallBounds.center.x, transform.position.y, HallBounds.center.z), Quaternion.identity, transform);
            b.name = "Kelebek " + (i + 1);
            b.Init(this);
            Butterflies.Add(b);
        }
        ResetToStart();
    }

    void FixedUpdate()
    {
        Grid.useGrid = useGrid;
        Grid.Rebuild(Butterflies);
    }

    public void ResetToStart()
    {
        foreach (Butterfly b in Butterflies)
        {
            Vector3 p;
            do
            {
                p = new Vector3(Random.Range(HallBounds.min.x + 3f, HallBounds.max.x - 3f), 0f,
                                Random.Range(HallBounds.min.z + 5f, HallBounds.max.z - 3f));
            } while (SteeringBehaviors.Flat(p - CageBounds.center).magnitude < 5.5f);
            b.Place(p);
        }
    }

    public void ScatterAll(float duration)
    {
        foreach (Butterfly b in Butterflies) b.Scatter(duration);
    }
}
