using UnityEngine;

[RequireComponent(typeof(Vehicle), typeof(PathFollower), typeof(Vision))]
[RequireComponent(typeof(Hearing), typeof(SensoryMemory))]
public class Guard : MonoBehaviour, IResettable, IDebugInfo
{
    [Header("Sahne")]
    public PlayerController player;
    [Tooltip("Sırayla gezilir, sona gelince aynı yoldan geri dönülür")]
    public Transform[] patrolPoints;

    [Header("Hız (m/sn)")]
    public float patrolSpeed = 1.9f;
    public float suspiciousSpeed = 2.6f;
    public float chaseSpeed = 4.3f;

    [Header("Süreler (sn)")]
    [Tooltip("Oyuncu bu kadar aralıksız görünürse 'net gördü' sayılır")]
    public float clearSightTime = 0.6f;
    [Tooltip("Kovalarken bu kadar süre görmezse Ara'ya geçer")]
    public float loseTime = 1.2f;
    [Tooltip("Şüphelendiği noktada bakınma süresi")]
    public float suspiciousLookTime = 2.5f;
    public float patrolPause = 1f;

    [Header("Mesafeler (m)")]
    [Tooltip("Bu mesafede görülen oyuncu hemen kovalanır")]
    public float instantChaseDistance = 3f;
    public float catchDistance = 1f;
    [Tooltip("Ara durumunda son görülen noktanın çevresinde bakılan alan")]
    public float searchRadius = 4f;
    public float avoidLookDistance = 1.6f;

    public readonly GuardPatrol Patrol = new();
    public readonly GuardSuspicious Suspicious = new();
    public readonly GuardChase Chase = new();
    public readonly GuardSearch Search = new();

    public StateMachine<Guard> FSM { get; private set; }
    public Vehicle Vehicle { get; private set; }
    public PathFollower Path { get; private set; }
    public Vision Vision { get; private set; }
    public Hearing Hearing { get; private set; }
    public SensoryMemory Memory { get; private set; }

    public bool OffDuty { get; set; }

    public int PatrolIndex { get; set; }
    public int PatrolDirection { get; set; } = 1;

    Vector3 startPosition;
    Quaternion startRotation;

    void Awake()
    {
        Vehicle = GetComponent<Vehicle>();
        Path = GetComponent<PathFollower>();
        Vision = GetComponent<Vision>();
        Hearing = GetComponent<Hearing>();
        Memory = GetComponent<SensoryMemory>();
        startPosition = transform.position;
        startRotation = transform.rotation;

        FSM = new StateMachine<Guard>(this) { Global = new GuardGlobal() };
        Hearing.Heard += OnHeard;
    }

    void Start()
    {
        if (FSM.Current == null) FSM.ChangeState(Patrol);
    }

    void FixedUpdate() => FSM.Update();

    void OnHeard(Vector3 position)
    {
        if (OffDuty || FSM.IsIn(Chase)) return;
        Memory.Remember(position);
        if (!FSM.IsIn(Suspicious)) FSM.ChangeState(Suspicious);
    }

    public bool SeesPlayer => !OffDuty && Vision.SeesTarget;
    public float DistanceToPlayer => SteeringBehaviors.Flat(player.transform.position - transform.position).magnitude;

    public void WalkTo(Vector3 point) => Vehicle.Force = Path.MoveTo(point);

    public void Stand() => Vehicle.Force = SteeringBehaviors.Stop(Vehicle);

    public void LookAround(float time)
    {
        Stand();
        float swing = Mathf.Sin(time * 2.2f) > 0f ? 1f : -1f;
        Vehicle.FaceTowards(Quaternion.Euler(0f, swing * 4f, 0f) * transform.forward);
    }

    public void ResetToStart()
    {
        OffDuty = false;
        PatrolIndex = 0;
        PatrolDirection = 1;
        Memory.Forget();
        Vision.ResetSight();
        Path.Clear();
        Vehicle.Teleport(startPosition, startRotation);
        FSM.ChangeState(Patrol);
    }

    public string DebugText => OffDuty ? "Bekçi: mesai bitti" :
        $"Bekçi: {FSM.Current?.Name}\nBellek: {(Memory.Remembers ? $"{Memory.Age:0.0} sn önce" : "boş")}";
    public Vector3[] DebugPath => Path.Corners;
    public Transform DebugTransform => transform;
}
