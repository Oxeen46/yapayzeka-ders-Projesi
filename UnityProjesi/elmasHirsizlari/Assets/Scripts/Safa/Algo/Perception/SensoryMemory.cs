using UnityEngine;

public class SensoryMemory : MonoBehaviour
{
    public float memoryDuration = 9f;

    public Vector3 LastPosition { get; private set; }
    public float LastTime { get; private set; } = float.NegativeInfinity;

    public float Age => Time.time - LastTime;
    // ÇALIŞ: bellek süresi
    public bool Remembers => Age <= memoryDuration;

    public void Remember(Vector3 position)
    {
        LastPosition = position;
        LastTime = Time.time;
    }

    public void Forget()
    {
        LastTime = float.NegativeInfinity;
    }
}
