using UnityEngine;

public partial class Companion
{
    [Header("İzleme (m)")]
    public float followBehind = 1.7f;
    public float followSide = 1f;
    public float slowingRadius = 2f;
    [Tooltip("Oyuncu bundan yakınsa kenara çekilir")]
    public float personalSpace = 1f;
    [Tooltip("Oyuncudan bu kadar uzaklaşırsa beklemeye geçer")]
    public float waitDistance = 15f;
    [Tooltip("Bekledikten sonra oyuncunun yanına dönmesi için geçen süre (sn)")]
    public float waitTime = 3f;

    float farTimer;

    public Status Follow()
    {
        float distance = DistanceTo(player.transform.position);
        farTimer = distance > waitDistance ? farTimer + Time.fixedDeltaTime : 0f;
        if (farTimer > 0f && farTimer < waitTime)
        {
            Stand();
            return Status.Running;
        }

        Transform p = player.transform;
        // ÇALIŞ: takip noktası
        Vector3 behind = p.position - p.forward * followBehind + p.right * followSide;

        if (player.Velocity.magnitude < 0.2f && distance < followBehind + 0.6f)
        {
            Stand();
            return Status.Running;
        }

        if (HasClearLine(behind))
        {
            Path.Clear();
            // ÇALIŞ: takip (Arrive)
            Vehicle.Force = SteeringBehaviors.Arrive(Vehicle, behind, slowingRadius);
        }
        else
        {
            Vehicle.Force = Path.MoveTo(p.position);
        }
        return Status.Running;
    }

    Vector3 KeepPersonalSpace()
    {
        return SteeringBehaviors.Flee(Vehicle, player.transform.position, personalSpace);
    }

    bool HasClearLine(Vector3 point)
    {
        Vector3 to = SteeringBehaviors.Flat(point - transform.position);
        return !Physics.SphereCast(transform.position + Vector3.up * 0.5f, 0.35f, to.normalized, out _, to.magnitude, obstacles);
    }
}
