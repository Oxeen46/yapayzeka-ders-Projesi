using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Vehicle), typeof(PathFollower), typeof(Vision))]
public partial class GoapThief : MonoBehaviour, IResettable, IDebugInfo
{
    enum Mode { Waiting, FollowingPlan, Hiding }

    [Header("Sahne")]
    public PlayerController player;
    public Companion companion;
    [Tooltip("Girebileceği yerler; oyuncuya en uzak olandan girer")]
    public Transform[] entrances;
    public Transform booth, vanDoor, toolBox, vanWindow, rampExit;
    public Collider[] hidingObstacles;
    public LayerMask obstacles;

    [Header("Görünen eşyalar")]
    public GameObject carriedDiamond;
    public GameObject vanDiamond;
    public GameObject keyOnHook;
    public GameObject crowbarOnBox;

    [Header("Eylem maliyetleri (öneri belgesindeki tablo)")]
    public float takeKeyCost = 2f;
    public float openVanCost = 1f;
    public float takeCrowbarCost = 2f;
    public float breakWindowCost = 3f;
    public float takeDiamondCost = 1f;
    public float escapeCost = 2f;

    [Header("Tehlikeye göre maliyet")]
    [Tooltip("Oyuncu bir eylemin yerine bu kadar yakınsa o eylem pahalılaşır (m)")]
    public float dangerRadius = 7f;
    public float dangerCost = 6f;

    [Header("Süreler (sn)")]
    [Tooltip("Bir eylemi yerinde yapma süresi")]
    public float workTime = 2f;
    [Tooltip("Oyuncuyu görünce en az bu kadar saklanır")]
    public float hideTime = 4f;
    [Tooltip("Yakalanınca girişte bu kadar bekler")]
    public float regroupTime = 6f;
    public float firstDelay = 5f;

    [Header("Mesafeler ve hız")]
    [Tooltip("Gördüğü oyuncu bu kadar yaklaşınca saklanır (m)")]
    public float alertDistance = 5f;
    public float catchDistance = 1.2f;
    public float hideMargin = 0.9f;
    [Tooltip("Ortak bu kadar yakındaysa hırsız ondan sakınır; ortak böylece yolunu keser")]
    public float companionBlockDistance = 2.5f;
    [Tooltip("Ortak onu toplam bu kadar oyalayabilir, sonra yanından sıyrılır (sn)")]
    public float companionBlockTime = 5f;
    public float walkSpeed = 3f;
    public float runSpeed = 4.6f;
    [Tooltip("Elmas ağırdır: onu taşırken hız")]
    public float carrySpeed = 3.4f;

    public bool HasEscaped => state.Is(Fact.Escaped);
    public bool HasDiamond => state.Is(Fact.HasDiamond);
    public IReadOnlyList<GoapAction> CurrentPlan => plan;
    public Vehicle Vehicle { get; private set; }

    Mode mode;
    float workTimer, modeUntil, blockedTime;

    PathFollower path;
    Vision vision;
    Vector3 startPosition;
    Quaternion startRotation;

    void Awake()
    {
        Vehicle = GetComponent<Vehicle>();
        path = GetComponent<PathFollower>();
        vision = GetComponent<Vision>();
        startPosition = transform.position;
        startRotation = transform.rotation;
        BuildActions();
    }

    void FixedUpdate()
    {
        if (HasEscaped) return;
        Sense();

        switch (mode)
        {
            case Mode.Waiting: Wait(); break;
            case Mode.FollowingPlan: FollowPlan(); break;
            case Mode.Hiding: Hide(); break;
        }
    }

    void Sense()
    {
        bool companionAtBooth = companion != null && companion.isActiveAndEnabled && companion.IsGuardingBooth;
        if (companionAtBooth && vision.CanSee(companion.transform.position)) state.Set(Fact.BoothGuarded, true);
        else if (!companionAtBooth && vision.CanSee(booth.position)) state.Set(Fact.BoothGuarded, false);

        if (mode == Mode.Waiting) return;

        float distance = SteeringBehaviors.Flat(player.transform.position - transform.position).magnitude;
        if (distance < catchDistance) DropEverything();
        else if (vision.SeesTarget && distance < alertDistance && mode != Mode.Hiding && !HasDiamond) StartHiding();
    }

    Vector3 AvoidCompanion()
    {
        if (companion == null || !companion.isActiveAndEnabled) return Vector3.zero;
        float distance = SteeringBehaviors.Flat(companion.transform.position - transform.position).magnitude;
        if (distance > companionBlockDistance || blockedTime > companionBlockTime) return Vector3.zero;
        blockedTime += Time.fixedDeltaTime;
        return SteeringBehaviors.Flee(Vehicle, companion.transform.position, companionBlockDistance);
    }

    void ShowEffect(GoapAction action)
    {
        UpdateProps();
        Sound sound = action.effects == Fact.WindowBroken ? Sound.Glass
                    : action.effects == Fact.DoorOpen ? Sound.Door
                    : Sound.Pickup;
        SoundManager.Play(sound, transform.position);
    }

    void UpdateProps()
    {
        carriedDiamond.SetActive(HasDiamond);
        vanDiamond.SetActive(!HasDiamond);
        keyOnHook.SetActive(!state.Is(Fact.HasKey));
        crowbarOnBox.SetActive(!state.Is(Fact.HasCrowbar));
    }

    void StartHiding()
    {
        mode = Mode.Hiding;
        modeUntil = Time.time + hideTime;
        plan = null;
        path.Clear();
    }

    void Hide()
    {
        bool close = SteeringBehaviors.Flat(player.transform.position - transform.position).magnitude < alertDistance;
        if (vision.SeesTarget && close) modeUntil = Time.time + hideTime;
        if (Time.time > modeUntil)
        {
            Replan();
            return;
        }
        Vehicle.maxSpeed = HasDiamond ? carrySpeed : runSpeed;
        Vehicle.Force = path.MoveTo(BestHidingPoint());
    }

    Vector3 BestHidingPoint()
    {
        Vector3 hunter = player.transform.position;
        Vector3 best = transform.position;
        float bestScore = float.PositiveInfinity;
        foreach (Collider obstacle in hidingObstacles)
        {
            Vector3 point = SteeringBehaviors.HidingPoint(obstacle, hunter, hideMargin);
            float walk = SteeringBehaviors.Flat(point - transform.position).magnitude;
            float safety = SteeringBehaviors.Flat(point - hunter).magnitude;
            float score = walk - safety * 0.8f;
            if (score >= bestScore) continue;
            bestScore = score;
            best = point;
        }
        return best;
    }

    void DropEverything()
    {
        blockedTime = 0f;
        state.Set(Fact.HasDiamond, false);
        state.Set(Fact.HasKey, false);
        state.Set(Fact.HasCrowbar, false);
        UpdateProps();
        plan = null;
        path.Clear();
        SoundManager.Play(Sound.Catch, transform.position);
        Effects.Smoke(transform.position);
        Vehicle.Teleport(FarthestEntrance(), startRotation);
        mode = Mode.Waiting;
        modeUntil = Time.time + regroupTime;
        ShowBody(false);
    }

    Vector3 FarthestEntrance()
    {
        Vector3 best = startPosition;
        float farthest = 0f;
        foreach (Transform entrance in entrances)
        {
            float distance = SteeringBehaviors.Flat(entrance.position - player.transform.position).magnitude;
            if (distance <= farthest) continue;
            farthest = distance;
            best = entrance.position;
        }
        return best;
    }

    void ShowBody(bool visible)
    {
        foreach (Renderer r in GetComponentsInChildren<Renderer>(true)) r.enabled = visible;
    }

    void Wait()
    {
        Vehicle.Force = SteeringBehaviors.Stop(Vehicle);
        if (Time.time < modeUntil) return;
        Vehicle.Teleport(FarthestEntrance(), startRotation);
        ShowBody(true);
        Replan();
    }

    public void ResetToStart()
    {
        state = new WorldState(Fact.None);
        plan = null;
        step = 0;
        workTimer = 0f;
        blockedTime = 0f;
        mode = Mode.Waiting;
        modeUntil = Time.time + firstDelay;
        vision.ResetSight();
        path.Clear();
        Vehicle.Teleport(startPosition, startRotation);
        ShowBody(false);
        UpdateProps();
    }

    public string DebugText
    {
        get
        {
            switch (mode)
            {
                case Mode.Waiting: return "Hırsız: dışarıda, fırsat kolluyor";
                case Mode.Hiding: return "Hırsız: oyuncuyu gördü, saklanıyor";
            }
            if (plan == null) return "Hırsız: planlıyor";
            string text = "Hırsızın planı:";
            for (int i = 0; i < plan.Count; i++)
                text += $"\n{(i < step ? "✓" : i == step ? "►" : "  ")} {plan[i].name}";
            return text;
        }
    }
    public Vector3[] DebugPath => path.Corners;
    public Transform DebugTransform => transform;
}
