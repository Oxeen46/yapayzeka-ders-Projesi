using UnityEngine;

public class Effects : MonoBehaviour
{
    public ParticleSystem smoke;

    static Effects instance;

    void Awake() => instance = this;

    public static void Smoke(Vector3 position)
    {
        if (instance == null) return;
        instance.smoke.transform.position = position + Vector3.up * 0.8f;
        instance.smoke.Play();
    }
}
