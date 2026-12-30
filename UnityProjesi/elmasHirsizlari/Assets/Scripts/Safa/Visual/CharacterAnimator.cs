using UnityEngine;

public class CharacterAnimator : MonoBehaviour
{
    public Animator animator;
    [Tooltip("Bu hızda yürüme animasyonu tam oynar (m/sn)")]
    public float walkSpeed = 1.8f;
    [Tooltip("Bu hızda koşma animasyonu tam oynar (m/sn)")]
    public float runSpeed = 5f;
    [Tooltip("İki ayak sesi arasındaki mesafe (m)")]
    public float stepLength = 1.5f;
    [Range(0f, 1f)] public float stepVolume = 0.35f;

    static readonly int SpeedId = Animator.StringToHash("Speed");
    static readonly int RateId = Animator.StringToHash("Rate");

    Vector3 lastPosition;
    float speed, walked;

    void OnEnable() => lastPosition = transform.position;

    void LateUpdate()
    {
        if (Time.deltaTime <= 0f) return;
        float moved = SteeringBehaviors.Flat(transform.position - lastPosition).magnitude;
        lastPosition = transform.position;
        if (moved > 1f) return;

        speed = Mathf.Lerp(speed, moved / Time.deltaTime, 12f * Time.deltaTime);
        float blend = speed <= walkSpeed ? speed / walkSpeed : 1f + Mathf.InverseLerp(walkSpeed, runSpeed, speed);
        animator.SetFloat(SpeedId, blend);
        animator.SetFloat(RateId, Mathf.Clamp(speed / Mathf.Lerp(walkSpeed, runSpeed, blend - 1f), 0.8f, 1.5f));

        walked += moved;
        if (walked < stepLength) return;
        walked = 0f;
        SoundManager.Play(Sound.Step, transform.position, stepVolume * Mathf.Clamp01(speed / runSpeed));
    }
}
