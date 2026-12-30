using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshObstacle))]
public class Door : MonoBehaviour
{
    [Tooltip("Kayan parça (çarpıştırıcısı bunun üzerinde)")]
    public Transform panel;
    [Tooltip("Açılınca panelin kayacağı yön ve mesafe (yerel)")]
    public Vector3 openOffset = new Vector3(0f, -3.2f, 0f);
    public float speed = 4f;
    public bool startOpen;

    public bool IsOpen { get; private set; }

    NavMeshObstacle obstacle;
    Collider panelCollider;
    Vector3 closedPosition;

    protected virtual void Awake()
    {
        obstacle = GetComponent<NavMeshObstacle>();
        panelCollider = panel.GetComponent<Collider>();
        closedPosition = panel.localPosition;
        SetOpen(startOpen, true);
    }

    public void SetOpen(bool open, bool instant = false)
    {
        if (open != IsOpen && !instant) SoundManager.Play(Sound.Door, transform.position);
        IsOpen = open;
        // ÇALIŞ: kapı kapanınca NavMesh oyuğu
        obstacle.enabled = !open;
        panelCollider.enabled = !open;
        if (instant) panel.localPosition = TargetPosition;
    }

    Vector3 TargetPosition => IsOpen ? closedPosition + openOffset : closedPosition;

    void Update()
    {
        panel.localPosition = Vector3.MoveTowards(panel.localPosition, TargetPosition, speed * Time.deltaTime);
    }
}
