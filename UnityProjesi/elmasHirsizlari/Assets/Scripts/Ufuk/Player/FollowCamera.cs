using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 13.5f, -9f);
    public float pitch = 56f;
    [Tooltip("Büyüdükçe kamera oyuncuya daha geç yetişir (sn)")]
    public float smoothTime = 0.18f;
    [Tooltip("Oyuncunun gittiği yöne bakma payı (m)")]
    public float lookAhead = 1.2f;

    PlayerController player;
    Vector3 velocity;

    void Start()
    {
        player = target.GetComponent<PlayerController>();
        Snap();
    }

    void LateUpdate()
    {
        Vector3 ahead = player != null ? player.Velocity.normalized * lookAhead : Vector3.zero;
        transform.position = Vector3.SmoothDamp(transform.position, target.position + ahead + offset, ref velocity, smoothTime);
    }

    public void Snap()
    {
        velocity = Vector3.zero;
        transform.SetPositionAndRotation(target.position + offset, Quaternion.Euler(pitch, 0f, 0f));
    }
}
