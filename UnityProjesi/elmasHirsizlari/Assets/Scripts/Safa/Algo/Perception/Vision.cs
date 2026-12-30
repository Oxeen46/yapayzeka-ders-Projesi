// Kaynak: ders, 3. hafta
using UnityEngine;

public class Vision : MonoBehaviour
{
    [Header("Görüş konisi")]
    public float viewDistance = 8f;
    [Range(0f, 360f)] public float viewAngle = 90f;
    [Tooltip("Çok yakındaki hedef koninin dışında da fark edilir")]
    public float closeDistance = 1.3f;
    public float eyeHeight = 1.1f;
    public LayerMask obstacles;

    [Header("Performans")]
    public float checkInterval = 0.1f;

    [Header("Hedef")]
    public Transform target;

    public bool SeesTarget { get; private set; }

    public float SeenDuration { get; private set; }

    float nextCheck;

    void FixedUpdate()
    {
        if (Time.time >= nextCheck)
        {
            nextCheck = Time.time + checkInterval;
            SeesTarget = target != null && CanSee(target.position);
        }
        SeenDuration = SeesTarget ? SeenDuration + Time.fixedDeltaTime : 0f;
    }

    public bool CanSee(Vector3 point)
    {
        Vector3 toPoint = SteeringBehaviors.Flat(point - transform.position);
        float distance = toPoint.magnitude;
        // ÇALIŞ: görüş mesafesi
        if (distance > viewDistance) return false;
        // ÇALIŞ: görüş konisi açısı
        bool insideCone = Vector3.Angle(transform.forward, toPoint) <= viewAngle / 2f;
        if (!insideCone && distance > closeDistance) return false;

        Vector3 eye = transform.position + Vector3.up * eyeHeight;
        // ÇALIŞ: görüş hattı (raycast)
        return !Physics.Raycast(eye, toPoint.normalized, distance, obstacles);
    }

    public void ResetSight()
    {
        SeesTarget = false;
        SeenDuration = 0f;
    }
}
