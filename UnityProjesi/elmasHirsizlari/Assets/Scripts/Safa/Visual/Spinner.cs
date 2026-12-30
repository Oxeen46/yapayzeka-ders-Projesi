using UnityEngine;

public class Spinner : MonoBehaviour
{
    public float degreesPerSecond = 70f;
    public float bobHeight = 0.08f;
    public float bobSpeed = 2f;

    Vector3 start;

    void Awake() => start = transform.localPosition;

    void Update()
    {
        transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.World);
        transform.localPosition = new Vector3(transform.localPosition.x, start.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight, transform.localPosition.z);
    }
}
