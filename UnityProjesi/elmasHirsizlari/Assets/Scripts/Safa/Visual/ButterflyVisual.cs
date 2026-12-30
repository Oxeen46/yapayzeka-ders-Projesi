using UnityEngine;

public class ButterflyVisual : MonoBehaviour
{
    public Transform body;
    public Transform leftWing, rightWing;
    public float flapSpeed = 11f;
    public float flapAngle = 62f;
    public float height = 1.5f;
    public float bobHeight = 0.25f;

    Vehicle vehicle;
    float phase;

    void Start()
    {
        vehicle = GetComponent<Vehicle>();
        phase = Random.Range(0f, 10f);
    }

    void Update()
    {
        phase += Time.deltaTime * (0.7f + vehicle.Velocity.magnitude * 0.25f);
        float angle = (Mathf.Sin(phase * flapSpeed) * 0.5f + 0.35f) * flapAngle;
        leftWing.localRotation = Quaternion.Euler(0f, 0f, -angle);
        rightWing.localRotation = Quaternion.Euler(0f, 0f, angle);
        body.localPosition = Vector3.up * (height + Mathf.Sin(phase * 2.3f) * bobHeight);
    }
}
