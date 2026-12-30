using UnityEngine;

public class RoomLights : MonoBehaviour
{
    public Transform player;
    public float range = 24f;
    public float checkInterval = 0.25f;

    Light[] lights;
    float nextCheck;

    void Start() => lights = GetComponentsInChildren<Light>(true);

    void Update()
    {
        if (Time.time < nextCheck) return;
        nextCheck = Time.time + checkInterval;
        bool all = QuestManager.Instance.State == QuestManager.GameState.Menu;
        foreach (Light l in lights)
            l.enabled = all || SteeringBehaviors.Flat(l.transform.position - player.position).sqrMagnitude < range * range;
    }
}
