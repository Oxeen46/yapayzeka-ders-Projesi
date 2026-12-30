using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class MapParts
{
    public const int ObstacleLayer = 6, GroundLayer = 7, CharacterLayer = 8;
    public const float WallHeight = 3f;
    const string MeshPath = "Assets/Models/HaritaKutulari.asset";

    public struct Face
    {
        public string upper, lower, trim;
        public Face(string upper, string lower, string trim) { this.upper = upper; this.lower = lower; this.trim = trim; }
    }

    static readonly Dictionary<Vector3, Mesh> boxes = new();
    static Object meshAsset;

    public static void BeginMeshes()
    {
        boxes.Clear();
        gem = null;
        AssetDatabase.DeleteAsset(MeshPath);
        meshAsset = BuildBox(Vector3.one);
        AssetDatabase.CreateAsset(meshAsset, MeshPath);
    }

    public static Transform Group(string name, Transform parent)
    {
        var group = new GameObject(name).transform;
        group.SetParent(parent, false);
        return group;
    }

    public static Transform Box(string name, Vector3 center, Vector3 size, string material, Transform parent, bool solid = false)
    {
        var box = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
        box.transform.SetParent(parent, false);
        box.transform.localPosition = center;
        box.GetComponent<MeshFilter>().sharedMesh = BoxMesh(size);
        box.GetComponent<MeshRenderer>().sharedMaterial = MapMaterials.Get(material);
        if (solid)
        {
            box.AddComponent<BoxCollider>().size = size;
            box.layer = ObstacleLayer;
        }
        GameObjectUtility.SetStaticEditorFlags(box, StaticEditorFlags.BatchingStatic);
        return box.transform;
    }

    public static Transform Floor(string name, float x0, float x1, float z0, float z1, string material, Transform parent)
    {
        Transform floor = Box(name, new Vector3((x0 + x1) / 2f, -0.1f, (z0 + z1) / 2f), new Vector3(x1 - x0, 0.2f, z1 - z0), material, parent, true);
        floor.gameObject.layer = GroundLayer;
        return floor;
    }

    public static Transform Decal(string name, float x0, float x1, float z0, float z1, string material, Transform parent, float height = 0.015f)
    {
        return Box(name, new Vector3((x0 + x1) / 2f, height / 2f, (z0 + z1) / 2f), new Vector3(x1 - x0, height, z1 - z0), material, parent);
    }

    public static void Wall(string name, float x0, float z0, float x1, float z1, float thickness, Face first, Face second, Transform parent)
    {
        bool alongX = Mathf.Abs(x1 - x0) > Mathf.Abs(z1 - z0);
        float length = alongX ? x1 - x0 : z1 - z0;
        int pieces = Mathf.Max(1, Mathf.RoundToInt(length / 4f));
        float piece = length / pieces;
        for (int i = 0; i < pieces; i++)
        {
            float middle = (i + 0.5f) * piece;
            Vector3 center = alongX ? new Vector3(x0 + middle, 0f, z0) : new Vector3(x0, 0f, z0 + middle);
            WallPiece($"{name} {i + 1}", center, piece, thickness, alongX, first, second, parent);
        }
    }

    static void WallPiece(string name, Vector3 center, float length, float thickness, bool alongX, Face first, Face second, Transform parent)
    {
        Vector3 Size(float along, float height, float across) => alongX ? new Vector3(along, height, across) : new Vector3(across, height, along);
        Vector3 Across(float distance) => alongX ? new Vector3(0f, 0f, distance) : new Vector3(distance, 0f, 0f);

        Transform core = Box(name, center + Vector3.up * WallHeight / 2f, Size(length, WallHeight, thickness), "DuvarTepe", parent, true);
        for (int side = -1; side <= 1; side += 2)
        {
            Face face = side < 0 ? first : second;
            Vector3 surface = Across(side * (thickness / 2f + 0.02f)) - Vector3.up * WallHeight / 2f;
            Vector3 raised = Across(side * (thickness / 2f + 0.05f)) - Vector3.up * WallHeight / 2f;
            Box("Alt", surface + Vector3.up * 0.5f, Size(length, 1f, 0.04f), face.lower, core);
            Box("Ust", surface + Vector3.up * 1.98f, Size(length, 1.96f, 0.04f), face.upper, core);
            Box("Supurgelik", raised + Vector3.up * 0.09f, Size(length, 0.18f, 0.1f), face.trim, core);
            Box("Cita", raised + Vector3.up * 1.02f, Size(length, 0.07f, 0.08f), face.trim, core);
            Box("Kornis", raised + Vector3.up * 2.92f, Size(length, 0.14f, 0.12f), face.trim, core);
        }
    }

    public static Transform Model(string model, float x, float z, float yaw, Transform parent, Vector3? footprint = null, float scale = 1f)
    {
        var root = new GameObject(model).transform;
        root.SetParent(parent, false);
        root.localPosition = new Vector3(x, 0f, z);
        root.localRotation = Quaternion.Euler(0f, yaw, 0f);

        var visual = (GameObject)PrefabUtility.InstantiatePrefab(ModelLibrary.Prefab(model), root);
        visual.transform.localScale = Vector3.one * scale;
        foreach (Transform t in visual.GetComponentsInChildren<Transform>())
            GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.BatchingStatic);

        if (footprint is Vector3 size)
        {
            var collider = root.gameObject.AddComponent<BoxCollider>();
            collider.size = size;
            collider.center = Vector3.up * size.y / 2f;
            root.gameObject.layer = ObstacleLayer;
        }
        return root;
    }

    public static void Painting(string picture, float x, float z, float yaw, float width, Transform parent)
    {
        Transform frame = Group("Tablo " + picture, parent);
        frame.localPosition = new Vector3(x, 1.95f, z);
        frame.localRotation = Quaternion.Euler(0f, yaw, 0f);
        float height = width * 0.75f;
        Box("Cerceve", Vector3.zero, new Vector3(width + 0.22f, height + 0.22f, 0.08f), "Altin", frame);

        var canvas = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Object.DestroyImmediate(canvas.GetComponent<Collider>());
        canvas.name = "Resim";
        canvas.transform.SetParent(frame, false);
        canvas.transform.localPosition = new Vector3(0f, 0f, -0.05f);
        canvas.transform.localScale = new Vector3(width, height, 1f);
        canvas.GetComponent<Renderer>().sharedMaterial = MapMaterials.Painting(picture);
    }

    public static Transform Cylinder(string name, Vector3 center, float radius, float height, string material, Transform parent, bool solid = false)
    {
        GameObject c = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Object.DestroyImmediate(c.GetComponent<Collider>());
        c.name = name;
        c.transform.SetParent(parent, false);
        c.transform.localPosition = center;
        c.transform.localScale = new Vector3(radius * 2f, height / 2f, radius * 2f);
        c.GetComponent<Renderer>().sharedMaterial = MapMaterials.Get(material);
        if (solid)
        {
            c.AddComponent<BoxCollider>();
            c.layer = ObstacleLayer;
        }
        GameObjectUtility.SetStaticEditorFlags(c, StaticEditorFlags.BatchingStatic);
        return c.transform;
    }

    public static void Column(float x, float z, Transform parent)
    {
        Transform column = Group("Sutun", parent);
        column.localPosition = new Vector3(x, 0f, z);
        Box("Taban", new Vector3(0f, 0.15f, 0f), new Vector3(1.1f, 0.3f, 1.1f), "Mermer", column, true);
        Cylinder("Govde", new Vector3(0f, 1.6f, 0f), 0.38f, 2.7f, "Mermer", column, true);
        Cylinder("Halka", new Vector3(0f, 0.38f, 0f), 0.46f, 0.12f, "Altin", column);
        Box("Baslik", new Vector3(0f, 3.05f, 0f), new Vector3(1f, 0.25f, 1f), "Mermer", column);
    }

    public static Light PointLight(string name, Vector3 position, Color color, float intensity, float range, Transform parent)
    {
        var light = new GameObject(name).AddComponent<Light>();
        light.transform.SetParent(parent, false);
        light.transform.localPosition = position;
        light.type = LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.range = range;
        return light;
    }

    public static Light SpotLight(string name, Vector3 position, Vector3 target, Color color, float intensity, float angle, bool shadows, Transform parent)
    {
        Light light = PointLight(name, position, color, intensity, Vector3.Distance(position, target) + 5f, parent);
        light.type = LightType.Spot;
        light.spotAngle = angle;
        light.innerSpotAngle = angle * 0.55f;
        light.transform.rotation = Quaternion.LookRotation(target - position, Vector3.forward);
        light.shadows = shadows ? LightShadows.Soft : LightShadows.None;
        return light;
    }

    public static void Sconce(float x, float z, Vector3 direction, Transform parent, Transform lights)
    {
        Transform sconce = Group("Aplik", parent);
        sconce.localPosition = new Vector3(x, 2.1f, z);
        Box("Kol", Vector3.zero, new Vector3(0.16f, 0.3f, 0.16f), "Altin", sconce);
        Cylinder("Cam", new Vector3(0f, 0.28f, 0f) + direction * 0.08f, 0.12f, 0.3f, "Isik", sconce);
        PointLight("Aplik Isigi", new Vector3(x, 2.5f, z) + direction * 0.7f, new Color(1f, 0.76f, 0.48f), 9f, 8f, lights);
    }

    static Mesh BoxMesh(Vector3 size)
    {
        size = new Vector3(Round(size.x), Round(size.y), Round(size.z));
        if (boxes.TryGetValue(size, out Mesh mesh) && mesh != null) return mesh;
        boxes[size] = mesh = BuildBox(size);
        AssetDatabase.AddObjectToAsset(mesh, meshAsset);
        return mesh;
    }

    static float Round(float value) => Mathf.Round(value * 1000f) / 1000f;

    static Mesh BuildBox(Vector3 size)
    {
        var vertices = new List<Vector3>();
        var normals = new List<Vector3>();
        var uvs = new List<Vector2>();
        var triangles = new List<int>();
        Vector3 h = size / 2f;

        void Side(Vector3 normal, Vector3 right, Vector3 up)
        {
            int first = vertices.Count;
            Vector3 n = Vector3.Scale(normal, h), r = Vector3.Scale(right, h), u = Vector3.Scale(up, h);
            float width = r.magnitude * 2f, height = u.magnitude * 2f;
            vertices.AddRange(new[] { n - r - u, n - r + u, n + r + u, n + r - u });
            uvs.AddRange(new[] { Vector2.zero, new Vector2(0f, height), new Vector2(width, height), new Vector2(width, 0f) });
            for (int i = 0; i < 4; i++) normals.Add(normal);
            triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
        }

        Side(Vector3.back, Vector3.right, Vector3.up);
        Side(Vector3.forward, Vector3.left, Vector3.up);
        Side(Vector3.left, Vector3.back, Vector3.up);
        Side(Vector3.right, Vector3.forward, Vector3.up);
        Side(Vector3.up, Vector3.right, Vector3.forward);
        Side(Vector3.down, Vector3.right, Vector3.back);

        var mesh = new Mesh { name = $"Kutu {size.x} x {size.y} x {size.z}" };
        mesh.SetVertices(vertices);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateTangents();
        return mesh;
    }

    static Mesh gem;

    public static Mesh GemMesh()
    {
        if (gem != null) return gem;
        const int sides = 8;
        var vertices = new List<Vector3>();
        Vector3 Ring(int i, float radius, float y, float shift = 0f)
        {
            float a = (i + shift) * Mathf.PI * 2f / sides;
            return new Vector3(Mathf.Cos(a) * radius, y, Mathf.Sin(a) * radius);
        }
        void Triangle(Vector3 a, Vector3 b, Vector3 c) => vertices.AddRange(new[] { a, b, c });

        Vector3 top = new(0f, 0.45f, 0f), tip = new(0f, -1f, 0f);
        for (int i = 0; i < sides; i++)
        {
            Vector3 t0 = Ring(i, 0.6f, 0.45f, 0.5f), t1 = Ring(i + 1, 0.6f, 0.45f, 0.5f);
            Vector3 g0 = Ring(i, 1f, 0f), g1 = Ring(i + 1, 1f, 0f);
            Triangle(top, t1, t0);
            Triangle(t0, t1, g1);
            Triangle(t0, g1, g0);
            Triangle(g0, g1, tip);
        }
        var triangles = new int[vertices.Count];
        for (int i = 0; i < triangles.Length; i++) triangles[i] = i;
        gem = new Mesh { name = "Elmas" };
        gem.SetVertices(vertices);
        gem.SetTriangles(triangles, 0);
        gem.RecalculateNormals();
        gem.RecalculateBounds();
        AssetDatabase.AddObjectToAsset(gem, meshAsset);
        return gem;
    }
}
