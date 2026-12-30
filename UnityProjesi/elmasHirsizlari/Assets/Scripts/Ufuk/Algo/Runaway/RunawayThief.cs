using UnityEngine;

[RequireComponent(typeof(Vehicle), typeof(PathFollower))]
public class RunawayThief : MonoBehaviour, IResettable, IDebugInfo
{
    [Header("Sahne")]
    public PlayerController player;
    public Vehicle companion;
    [Tooltip("Arkasına saklanılan panolar")]
    public Collider[] hidingObstacles;
    [Tooltip("Ana holün ortası; elması kapınca buraya koşar")]
    public Transform hallCenter;
    [Tooltip("Elinde taşıdığı elmas")]
    public GameObject carriedDiamond;
    public LayerMask obstacles;

    [Header("Mesafeler (m)")]
    public float panicDistance = 9f;
    [Tooltip("Saklanmaya karar vermek için oyuncudan en az bu kadar uzak olmalı")]
    public float hideDistance = 5f;
    [Tooltip("Saklanırken oyuncu bu kadar yaklaşırsa yeniden kaçar")]
    public float exposedDistance = 3.2f;
    public float catchDistance = 1.15f;
    public float hideMargin = 0.9f;

    [Header("Süreler (sn)")]
    [Tooltip("En az bu kadar kaçtıktan sonra saklanmayı dener")]
    public float minEvadeTime = 1.6f;
    [Tooltip("Oyuncu bu süre uzak kalırsa yeniden dolaşır")]
    public float calmTime = 3f;

    [Header("Hız (m/sn)")]
    public float runSpeed = 5.5f;
    public float wanderSpeed = 2.2f;
    [Tooltip("Elması kapıp ana hole kaçarken")]
    public float dashSpeed = 7.5f;

    [Header("Wander")]
    public float wanderRadius = 1.2f;
    public float wanderDistance = 2f;
    public float wanderJitter = 40f;

    [Header("Engelden kaçınma")]
    public float avoidLookDistance = 2.2f;
    public float avoidWeight = 1.6f;

    [Header("Kaçış noktaları")]
    [Tooltip("Salona dağılmış noktalar; hırsız oyuncudan önce varabileceğine koşar")]
    public Transform[] escapePoints;
    [Tooltip("Noktaya bu kadar yaklaşınca yenisini seçer (m)")]
    public float escapeReach = 2.5f;
    [Tooltip("Seçimini en geç bu kadar sürede bir gözden geçirir (sn)")]
    public float escapeInterval = 0.5f;
    [Tooltip("Oyuncuya doğru başlayan yolların cezası (m)")]
    public float towardsPenalty = 12f;
    [Tooltip("Büyüdükçe ortağın kestiği yolları daha az önemser (m)")]
    public float companionMargin = 2f;

    public readonly RunawayDash Dash = new();
    public readonly RunawayWander Wander = new();
    public readonly RunawayEvade Evade = new();
    public readonly RunawayHide Hide = new();

    public StateMachine<RunawayThief> FSM { get; private set; }
    public Vehicle Vehicle { get; private set; }
    public PathFollower Path { get; private set; }

    public float HiddenTime { get; set; }
    public bool Caught { get; private set; }

    Vector3 startPosition;
    Quaternion startRotation;

    void Awake()
    {
        Vehicle = GetComponent<Vehicle>();
        Path = GetComponent<PathFollower>();
        startPosition = transform.position;
        startRotation = transform.rotation;
        FSM = new StateMachine<RunawayThief>(this);
    }

    void FixedUpdate()
    {
        if (Caught) return;
        FSM.Update();
        if (!FSM.IsIn(Dash) && DistanceToPlayer < catchDistance) Caught = true;
    }

    public float DistanceToPlayer => SteeringBehaviors.Flat(player.transform.position - transform.position).magnitude;

    public Vector3 AvoidForce()
    {
        return SteeringBehaviors.AvoidObstacles(Vehicle, avoidLookDistance, 0.35f, obstacles) * avoidWeight;
    }

    public Vector3 PickEscapePoint(Vector3? current)
    {
        // ÇALIŞ: oyuncunun yerini tahmin (Evade)
        float lookAhead = DistanceToPlayer / (Vehicle.maxSpeed + player.Velocity.magnitude);
        Vector3 threat = player.transform.position + player.Velocity * lookAhead;
        Vector3 best = hallCenter.position;
        float bestScore = float.NegativeInfinity;
        foreach (Transform point in escapePoints)
        {
            Vector3 p = point.position;
            if (SteeringBehaviors.Flat(p - transform.position).magnitude < escapeReach) continue;
            Vector3[] path = Path.FindPath(transform.position, p);
            if (path.Length < 2) continue;
            float mine = Length(path);
            float his = Length(Path.FindPath(threat, p));
            if (companion.isActiveAndEnabled)
                his = Mathf.Min(his, Length(Path.FindPath(companion.transform.position, p)) + companionMargin);

            // ÇALIŞ: kaçış noktası puanı
            float score = his - mine + his * 0.2f;
            Vector3 firstStep = SteeringBehaviors.Flat(path[1] - path[0]).normalized;
            Vector3 toThreat = SteeringBehaviors.Flat(threat - transform.position).normalized;
            score -= Mathf.Max(0f, Vector3.Dot(firstStep, toThreat)) * towardsPenalty;
            if (p == current) score += 2f;
            if (score <= bestScore) continue;
            bestScore = score;
            best = p;
        }
        return best;
    }

    static float Length(Vector3[] corners)
    {
        float total = 0f;
        for (int i = 1; i < corners.Length; i++) total += Vector3.Distance(corners[i - 1], corners[i]);
        return total;
    }

    public bool FindHidingPoint(out Vector3 best)
    {
        best = Vector3.zero;
        float bestScore = float.PositiveInfinity;
        Vector3 hunter = player.transform.position;
        Vector3 toHunter = SteeringBehaviors.Flat(hunter - transform.position).normalized;

        foreach (Collider obstacle in hidingObstacles)
        {
            Vector3 point = SteeringBehaviors.HidingPoint(obstacle, hunter, hideMargin);
            Vector3 toPoint = SteeringBehaviors.Flat(point - transform.position);
            if (SteeringBehaviors.Flat(point - hunter).magnitude < exposedDistance) continue;
            if (toPoint.magnitude > 2f && Vector3.Dot(toPoint.normalized, toHunter) > 0.6f) continue;

            if (toPoint.magnitude >= bestScore) continue;
            bestScore = toPoint.magnitude;
            best = point;
        }
        return bestScore < float.PositiveInfinity;
    }

    public void StartDash(Vector3 from)
    {
        Caught = false;
        HiddenTime = 0f;
        gameObject.SetActive(true);
        carriedDiamond.SetActive(true);
        Vehicle.Teleport(from, transform.rotation);
        Path.Clear();
        FSM.ChangeState(Dash);
    }

    public void ResetToStart()
    {
        Caught = false;
        HiddenTime = 0f;
        carriedDiamond.SetActive(true);
        Path.Clear();
        Vehicle.Teleport(startPosition, startRotation);
        FSM.ChangeState(Wander);
    }

    public string DebugText => $"Rakip: {FSM.Current?.Name}\nOyuncuya uzaklık: {DistanceToPlayer:0.0} m";
    public Vector3[] DebugPath => Path.Corners;
    public Transform DebugTransform => transform;
}
