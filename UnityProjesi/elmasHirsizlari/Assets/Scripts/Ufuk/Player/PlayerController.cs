using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Giriş")]
    public InputActionAsset controls;

    [Header("Hız (m/sn)")]
    public float walkSpeed = 3.2f;
    public float sprintSpeed = 5.6f;
    public float acceleration = 28f;
    public float turnSpeed = 720f;

    [Header("Koşma sesi")]
    [Tooltip("Koşma sesinin duyulduğu en uzak mesafe (m)")]
    public float sprintLoudness = 8f;
    public float noiseInterval = 0.35f;

    [Header("Etkileşim")]
    public float interactDistance = 2.2f;

    public Vector3 Velocity { get; private set; }
    public bool IsSprinting { get; private set; }

    public bool CanMove { get; set; }

    public IInteractable Nearby { get; private set; }

    CharacterController controller;
    InputAction move, sprint, interact;
    Transform cam;
    float groundY, nextNoise;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        move = controls.FindAction("Player/Move", true);
        sprint = controls.FindAction("Player/Sprint", true);
        interact = controls.FindAction("Player/Interact", true);
        cam = Camera.main.transform;
        groundY = transform.position.y;
    }

    void OnEnable() => controls.Enable();
    void OnDisable() => controls.Disable();

    void Update()
    {
        Vector2 input = CanMove ? Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f) : Vector2.zero;
        IsSprinting = sprint.IsPressed() && input.magnitude > 0.1f;

        Move(input);
        if (IsSprinting) MakeNoise();
        UpdateInteraction();
    }

    void Move(Vector2 input)
    {
        Vector3 forward = SteeringBehaviors.Flat(cam.forward).normalized;
        Vector3 right = SteeringBehaviors.Flat(cam.right).normalized;
        Vector3 wanted = (forward * input.y + right * input.x) * (IsSprinting ? sprintSpeed : walkSpeed);

        Velocity = Vector3.MoveTowards(Velocity, wanted, acceleration * Time.deltaTime);
        Vector3 step = Velocity * Time.deltaTime;
        step.y = groundY - transform.position.y;
        controller.Move(step);

        if (wanted.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(wanted), turnSpeed * Time.deltaTime);
    }

    void MakeNoise()
    {
        if (Time.time < nextNoise) return;
        nextNoise = Time.time + noiseInterval;
        Noise.Emit(transform.position, sprintLoudness);
    }

    void UpdateInteraction()
    {
        Nearby = CanMove ? FindNearby() : null;
        if (Nearby != null && interact.WasPressedThisFrame()) Nearby.Interact();
    }

    IInteractable FindNearby()
    {
        IInteractable best = null;
        float bestDistance = interactDistance;
        foreach (IInteractable item in Interactables.All)
        {
            if (string.IsNullOrEmpty(item.Prompt)) continue;
            float distance = SteeringBehaviors.Flat(item.Position - transform.position).magnitude;
            if (distance > bestDistance) continue;
            best = item;
            bestDistance = distance;
        }
        return best;
    }

    public void Teleport(Vector3 position, Quaternion rotation)
    {
        controller.enabled = false;
        transform.SetPositionAndRotation(new Vector3(position.x, groundY, position.z), rotation);
        controller.enabled = true;
        Velocity = Vector3.zero;
    }
}
