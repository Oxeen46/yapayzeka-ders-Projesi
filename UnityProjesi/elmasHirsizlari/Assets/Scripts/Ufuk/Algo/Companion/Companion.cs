using UnityEngine;

[RequireComponent(typeof(Vehicle), typeof(PathFollower), typeof(CompanionNeed))]
public partial class Companion : MonoBehaviour, IInteractable, IDebugInfo
{
    [Header("Sahne")]
    public PlayerController player;
    public PlayerHealth playerHealth;
    [Tooltip("Oyuncuya bir yeri gösteren ok")]
    public Marker marker;
    [Tooltip("Aradaki duvarları anlamak için")]
    public LayerMask obstacles;

    [Header("Uyarı")]
    [Tooltip("İki ipucu arasındaki en kısa süre (sn)")]
    public float hintCooldown = 7f;

    [Header("Karar aralığı")]
    public float needInterval = 0.2f;

    public Vehicle Vehicle { get; private set; }
    public PathFollower Path { get; private set; }
    public CompanionNeed Need { get; private set; }

    public CompanionRole Role { get; private set; }

    public bool IsGuardingBooth => Role is LoadingRampRole ramp && ramp.AtPost;

    public string Speech { get; private set; }
    public float SpeechUntil { get; private set; }

    float nextNeed, nextHint;

    void Awake()
    {
        Vehicle = GetComponent<Vehicle>();
        Path = GetComponent<PathFollower>();
        Need = GetComponent<CompanionNeed>();
        BuildTree();
    }

    void FixedUpdate()
    {
        if (Time.time >= nextNeed)
        {
            nextNeed = Time.time + needInterval;
            float threat = Role != null ? Role.ThreatDistance : 30f;
            float struggle = Role != null ? Role.Struggle : 0f;
            // ÇALIŞ: bulanık değerin ağaca girmesi
            Need.Evaluate(playerHealth.Current, threat, struggle);
        }

        marker.Hide();
        tree.Tick();
        Vehicle.Force += KeepPersonalSpace();
    }

    public void WalkTo(Vector3 point) => Vehicle.Force = Path.MoveTo(point);

    public void Stand()
    {
        Path.Clear();
        Vehicle.Force = SteeringBehaviors.Stop(Vehicle);
    }

    public void FacePlayer()
    {
        Vehicle.FaceTowards(player.transform.position - transform.position);
    }

    public float DistanceTo(Vector3 point)
    {
        return SteeringBehaviors.Flat(point - transform.position).magnitude;
    }

    public void Say(string sentence, float seconds = 3.5f)
    {
        if (string.IsNullOrEmpty(sentence)) return;
        Speech = sentence;
        SpeechUntil = Time.time + seconds;
        SoundManager.Play(Sound.Talk, transform.position);
    }

    public void SayOnce(string sentence)
    {
        if (Speech == sentence && Time.time < SpeechUntil + hintCooldown) return;
        Say(sentence);
    }

    public void StartRole(CompanionRole role, Vector3 position, Quaternion rotation)
    {
        Role = role;
        Speech = null;
        nextHint = Time.time + 2f;
        farTimer = 0f;
        Path.Clear();
        marker.Hide();
        Vehicle.Teleport(position, rotation);
        role?.Begin(this);
    }

    public void ContinueWithRole(CompanionRole role)
    {
        Role = role;
        Path.Clear();
        role?.Begin(this);
    }

    void OnEnable() => Interactables.All.Add(this);
    void OnDisable() => Interactables.All.Remove(this);
    public Vector3 Position => transform.position;
    public string Prompt => Role != null ? Role.TalkPrompt : "Konuş";
    public void Interact() => Role?.OnTalk();

    public string DebugText => $"Ortak: {activeNode}\nYardım ihtiyacı: {Need.Value:0}\n{Role?.DebugLine}";
    public Vector3[] DebugPath => Path.Corners;
    public Transform DebugTransform => transform;
}
