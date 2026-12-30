// Kaynak: Buckland araç modeli, ders 9. hafta
using UnityEngine;

[DefaultExecutionOrder(100)]
public class Vehicle : MonoBehaviour
{
    [Header("Araç özellikleri")]
    public float mass = 0.25f;
    public float maxSpeed = 4f;
    public float maxForce = 10f;

    [Header("Dönüş")]
    [Tooltip("Gövdenin hız yönüne dönme çabukluğu (derece/sn)")]
    public float turnSpeed = 540f;
    [Tooltip("Bu hızın altında gövde dönmez, son baktığı yönde kalır (m/sn)")]
    public float minTurnSpeed = 0.15f;

    public Vector3 Velocity { get; private set; }

    public Vector3 Force { get; set; }

    CharacterController controller;
    float groundY;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        groundY = transform.position.y;
    }

    void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;

        Vector3 force = new Vector3(Force.x, 0f, Force.z);
        // ÇALIŞ: kuvvet, ivme, hız
        force = Vector3.ClampMagnitude(force, maxForce);
        Vector3 acceleration = force / mass;
        Velocity = Vector3.ClampMagnitude(Velocity + acceleration * dt, maxSpeed);

        Vector3 step = Velocity * dt;
        if (controller != null && controller.enabled)
        {
            step.y = groundY - transform.position.y;
            controller.Move(step);
        }
        else
        {
            transform.position += step;
        }

        if (Velocity.magnitude > minTurnSpeed) FaceTowards(Velocity);
    }

    public void FaceTowards(Vector3 direction)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f) return;
        Quaternion look = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, look, turnSpeed * Time.fixedDeltaTime);
    }

    public void Teleport(Vector3 position, Quaternion rotation)
    {
        bool wasEnabled = controller != null && controller.enabled;
        if (wasEnabled) controller.enabled = false;
        transform.SetPositionAndRotation(new Vector3(position.x, groundY, position.z), rotation);
        if (wasEnabled) controller.enabled = true;
        Velocity = Vector3.zero;
        Force = Vector3.zero;
    }
}
