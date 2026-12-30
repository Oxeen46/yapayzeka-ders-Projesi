using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class AIDebugView : MonoBehaviour
{
    [Header("Sahne")]
    public UIDocument document;
    public InputActionAsset controls;
    [Tooltip("Maliyeti yüksek zeminlerin üstündeki renkli örtüler")]
    public GameObject[] costOverlays;

    [Header("Çizim")]
    public Material lineMaterial;
    public Material coneMaterial;
    public float lineWidth = 0.09f;
    public int coneRays = 28;
    public Color pathColor = new Color(0.3f, 1f, 0.9f);
    public Color coneColor = new Color(1f, 0.85f, 0.2f, 0.28f);
    public Color coneAlertColor = new Color(1f, 0.15f, 0.1f, 0.4f);
    public Color hearingColor = new Color(0.4f, 0.65f, 1f);

    class Entry
    {
        public IDebugInfo info;
        public MonoBehaviour owner;
        public Label label;
        public LineRenderer path;
        public Vision vision;
        public Hearing hearing;
        public MeshFilter cone;
        public LineRenderer circle;
    }

    readonly List<Entry> entries = new();
    InputAction toggle;
    public bool Visible { get; private set; }

    void Start()
    {
        toggle = controls.FindAction("Player/DebugView", true);
        foreach (MonoBehaviour b in FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (b is IDebugInfo info) entries.Add(CreateEntry(b, info));
        SetVisible(false);
    }

    void LateUpdate()
    {
        if (toggle.WasPressedThisFrame()) SetVisible(!Visible);
        if (!Visible) return;
        foreach (Entry e in entries) Draw(e);
    }

    public void SetVisible(bool visible)
    {
        Visible = visible;
        foreach (GameObject overlay in costOverlays) overlay.SetActive(visible);
        document.rootVisualElement.Q("debug-badge").style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        if (visible) return;
        foreach (Entry e in entries) SetActive(e, false);
    }

    Entry CreateEntry(MonoBehaviour owner, IDebugInfo info)
    {
        var entry = new Entry { owner = owner, info = info, label = new Label() };
        entry.label.AddToClassList("debug-label");
        document.rootVisualElement.Q("world").Add(entry.label);

        entry.path = CreateLine("Yol", pathColor);
        entry.vision = owner.GetComponent<Vision>();
        entry.hearing = owner.GetComponent<Hearing>();
        if (entry.vision != null) entry.cone = CreateCone();
        if (entry.hearing != null) entry.circle = CreateLine("İşitme", hearingColor);
        return entry;
    }

    void Draw(Entry e)
    {
        bool active = e.owner.isActiveAndEnabled;
        SetActive(e, active);
        if (!active) return;

        Vector3 head = e.info.DebugTransform.position + Vector3.up * 2.6f;
        Vector2 p = RuntimePanelUtils.CameraTransformWorldToPanel(e.label.panel, head, Camera.main);
        e.label.style.left = p.x;
        e.label.style.top = p.y;
        e.label.text = e.info.DebugText;

        Vector3[] corners = e.info.DebugPath;
        e.path.positionCount = corners.Length;
        for (int i = 0; i < corners.Length; i++) e.path.SetPosition(i, corners[i] + Vector3.up * 0.15f);

        if (e.vision != null) DrawCone(e);
        if (e.hearing != null) DrawCircle(e.circle, e.owner.transform.position, e.hearing.hearingRadius);
    }

    void DrawCone(Entry e)
    {
        Vision v = e.vision;
        Vector3 origin = v.transform.position;
        var vertices = new Vector3[coneRays + 2];
        var triangles = new int[coneRays * 3];
        vertices[0] = origin + Vector3.up * 0.12f;
        for (int i = 0; i <= coneRays; i++)
        {
            float angle = Mathf.Lerp(-v.viewAngle / 2f, v.viewAngle / 2f, i / (float)coneRays);
            Vector3 direction = Quaternion.Euler(0f, angle, 0f) * v.transform.forward;
            bool blocked = Physics.Raycast(origin + Vector3.up * v.eyeHeight, direction, out RaycastHit hit, v.viewDistance, v.obstacles);
            vertices[i + 1] = vertices[0] + direction * (blocked ? hit.distance : v.viewDistance);
            if (i == coneRays) break;
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2;
        }
        Mesh mesh = e.cone.mesh;
        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();
        e.cone.GetComponent<MeshRenderer>().material.color = v.SeesTarget ? coneAlertColor : coneColor;
    }

    static void DrawCircle(LineRenderer line, Vector3 center, float radius)
    {
        const int points = 48;
        line.loop = true;
        line.positionCount = points;
        for (int i = 0; i < points; i++)
        {
            float a = i * Mathf.PI * 2f / points;
            line.SetPosition(i, center + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * radius + Vector3.up * 0.1f);
        }
    }

    LineRenderer CreateLine(string lineName, Color color)
    {
        var line = new GameObject(lineName).AddComponent<LineRenderer>();
        line.transform.SetParent(transform);
        line.material = lineMaterial;
        line.startColor = line.endColor = color;
        line.widthMultiplier = lineWidth;
        line.positionCount = 0;
        return line;
    }

    MeshFilter CreateCone()
    {
        var cone = new GameObject("Görüş konisi", typeof(MeshFilter), typeof(MeshRenderer));
        cone.transform.SetParent(transform);
        cone.GetComponent<MeshRenderer>().material = coneMaterial;
        return cone.GetComponent<MeshFilter>();
    }

    static void SetActive(Entry e, bool active)
    {
        e.label.style.display = active ? DisplayStyle.Flex : DisplayStyle.None;
        e.path.enabled = active;
        if (e.cone != null) e.cone.gameObject.SetActive(active);
        if (e.circle != null) e.circle.enabled = active;
    }
}
