using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class WallHider : MonoBehaviour
{
    public Transform player;
    public LayerMask obstacles;
    public float radius = 0.5f;

    readonly HashSet<Renderer> hidden = new();
    readonly HashSet<Renderer> blocking = new();
    readonly RaycastHit[] hits = new RaycastHit[24];
    readonly List<Renderer> found = new();

    void LateUpdate()
    {
        blocking.Clear();
        Vector3 target = player.position + Vector3.up * 1f;
        Vector3 toPlayer = target - transform.position;
        int count = Physics.SphereCastNonAlloc(transform.position, radius, toPlayer.normalized, hits, toPlayer.magnitude - radius - 0.3f, obstacles);
        for (int i = 0; i < count; i++)
        {
            hits[i].collider.GetComponentsInChildren(found);
            foreach (Renderer r in found) blocking.Add(r);
        }

        foreach (Renderer r in hidden)
            if (r != null && !blocking.Contains(r)) r.shadowCastingMode = ShadowCastingMode.On;
        foreach (Renderer r in blocking) r.shadowCastingMode = ShadowCastingMode.ShadowsOnly;

        hidden.Clear();
        hidden.UnionWith(blocking);
    }
}
