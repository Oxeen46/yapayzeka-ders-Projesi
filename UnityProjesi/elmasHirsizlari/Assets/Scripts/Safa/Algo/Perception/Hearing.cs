using System;
using UnityEngine;

public class Hearing : MonoBehaviour
{
    public float hearingRadius = 9f;

    public event Action<Vector3> Heard;

    void OnEnable() => Noise.Emitted += OnNoise;
    void OnDisable() => Noise.Emitted -= OnNoise;

    void OnNoise(Vector3 position, float loudness)
    {
        float distance = SteeringBehaviors.Flat(position - transform.position).magnitude;
        // ÇALIŞ: işitme yarıçapı
        if (distance <= hearingRadius && distance <= loudness) Heard?.Invoke(position);
    }
}

public static class Noise
{
    public static event Action<Vector3, float> Emitted;

    public static void Emit(Vector3 position, float loudness)
    {
        Emitted?.Invoke(position, loudness);
    }
}
