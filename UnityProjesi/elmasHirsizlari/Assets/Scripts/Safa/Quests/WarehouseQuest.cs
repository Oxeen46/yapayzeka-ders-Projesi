using UnityEngine;

public class WarehouseQuest : Quest
{
    [Header("Depo")]
    public Transform exitPoint;
    public SlidingDoor middleDoor;
    public float exitRadius = 2.2f;

    [Header("Yolların x aralığı (F1 ve ortağın cümlesi için)")]
    public float laneAEnd = 7f;
    public float laneBEnd = 16f;
    [Tooltip("Üç yolu ayırt etmek için bakılan z değeri")]
    public float laneCheckZ = 30f;
    public Transform laneA, laneB, laneC;

    [Header("Ortağın yol göstermesi")]
    public float leadDistance = 5.5f;
    [Tooltip("Oyuncu bundan uzaktaysa 'izlemiyor' sayılır")]
    public float lostDistance = 8f;
    [Tooltip("Bu kadar süre izlemezse zorlanma 1 olur (sn)")]
    public float lostTime = 6f;

    public override string Goal => "Ortağını izle ve depodan müzeye geç.";

    public string RouteCosts { get; private set; } = "";
    float nextCostUpdate;

    void Awake() => Role = new WarehouseRole(this);

    public override void Restart() => middleDoor.SetOpen(true, true);

    public override void Tick()
    {
        if (Time.time >= nextCostUpdate)
        {
            nextCostUpdate = Time.time + 1f;
            UpdateRouteCosts();
        }
        if (PlayerDistance(exitPoint.position) < exitRadius) Complete();
    }

    public string RouteName(Vector3[] corners)
    {
        for (int i = 1; i < corners.Length; i++)
        {
            Vector3 a = corners[i - 1], b = corners[i];
            if ((a.z - laneCheckZ) * (b.z - laneCheckZ) > 0f || Mathf.Approximately(a.z, b.z)) continue;
            float x = Mathf.Lerp(a.x, b.x, Mathf.InverseLerp(a.z, b.z, laneCheckZ));
            return x < laneAEnd ? "A" : x < laneBEnd ? "B" : "C";
        }
        return null;
    }

    void UpdateRouteCosts()
    {
        PathFollower path = Companion.Path;
        if (path == null) return;
        string b = middleDoor.IsOpen ? CostThrough(path, laneB).ToString("0") : "kapalı";
        RouteCosts = $"Maliyet A {CostThrough(path, laneA):0} / B {b} / C {CostThrough(path, laneC):0}";
    }

    public float CostThrough(PathFollower path, Transform lane)
    {
        // ÇALIŞ: üç yolun maliyet karşılaştırması
        return path.CostOf(path.FindPath(playerCheckpoint.position, lane.position))
             + path.CostOf(path.FindPath(lane.position, exitPoint.position));
    }
}
