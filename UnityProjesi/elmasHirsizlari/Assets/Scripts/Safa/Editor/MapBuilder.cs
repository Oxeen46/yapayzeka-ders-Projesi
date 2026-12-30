using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using static MapParts;

public static class MapBuilder
{
    const float DoorWidth = 3f, Thick = 0.5f;

    public static Door K1, K2, K3, K4;
    public static SlidingDoor WarehouseDoor;
    public static GameObject PedestalDiamond, WetOverlay;
    public static readonly List<Collider> Statues = new(), Boards = new(), RampObstacles = new();
    public static readonly List<Renderer> Lasers = new();
    public static Transform Lights;

    static readonly Face Depo = new("Tugla", "BetonDuvar", "Demir");
    static readonly Face Sergi = new("KagitBordo", "Lambri", "Altin");
    static readonly Face AnaHol = new("KagitYesil", "LambriBeyaz", "Altin");
    static readonly Face Kelebek = new("KagitTurkuaz", "LambriBeyaz", "Mermer");
    static readonly Face Rampa = new("BetonDuvar", "Tugla", "Demir");
    static readonly Face Dis = new("DuvarTepe", "DuvarTepe", "DuvarTepe");

    static readonly Color Warm = new(1f, 0.80f, 0.55f), White = new(1f, 0.95f, 0.86f), Cold = new(0.62f, 0.80f, 1f);

    public static Transform Build()
    {
        GameObject old = GameObject.Find("Harita");
        if (old != null) Object.DestroyImmediate(old);
        Statues.Clear();
        Boards.Clear();
        RampObstacles.Clear();
        Lasers.Clear();
        BeginMeshes();

        Transform root = new GameObject("Harita").transform;
        Lights = Group("Isiklar", root);
        BuildWalls(Group("Duvarlar", root));
        BuildDoors(Group("Kapilar", root));
        BuildWarehouse(Group("1 Depo", root));
        BuildGalleries(Group("2 Sergi Salonlari", root));
        BuildMainHall(Group("3 Ana Hol", root));
        BuildButterflyHall(Group("4 Kelebek Salonu", root));
        BuildLoadingRamp(Group("5 Yukleme Rampasi", root));
        return root;
    }

    static void BuildWalls(Transform p)
    {
        const float half = DoorWidth / 2f;
        Wall("Guney Depo", 0f, 0f, 24f, 0f, Thick, Dis, Depo, p);
        Wall("Guney Sergi", 24f, 0f, 48f, 0f, Thick, Dis, Sergi, p);
        Wall("Guney Ana Hol", 48f, 0f, 72f, 0f, Thick, Dis, AnaHol, p);
        Wall("Kuzey Depo", 0f, 60f, 24f, 60f, Thick, Depo, Dis, p);
        Wall("Kuzey Rampa", 24f, 60f, 48f, 60f, Thick, Rampa, Dis, p);
        Wall("Kuzey Kelebek", 48f, 60f, 72f, 60f, Thick, Kelebek, Dis, p);
        Wall("Bati", 0f, 0f, 0f, 60f, Thick, Dis, Depo, p);
        Wall("Dogu Ana Hol", 72f, 0f, 72f, 30f, Thick, AnaHol, Dis, p);
        Wall("Dogu Kelebek", 72f, 30f, 72f, 60f, Thick, Kelebek, Dis, p);

        Wall("Depo Dogu 1", 24f, 0f, 24f, 6f - half, Thick, Depo, Sergi, p);
        Wall("Depo Dogu 2", 24f, 6f + half, 24f, 30f, Thick, Depo, Sergi, p);
        Wall("Depo Dogu 3", 24f, 30f, 24f, 60f, Thick, Depo, Rampa, p);

        Wall("Orta 1", 48f, 0f, 48f, 15f - half, Thick, Sergi, AnaHol, p);
        Wall("Orta 2", 48f, 15f + half, 48f, 30f, Thick, Sergi, AnaHol, p);
        Wall("Orta 3", 48f, 30f, 48f, 45f - half, Thick, Rampa, Kelebek, p);
        Wall("Orta 4", 48f, 45f + half, 48f, 60f, Thick, Rampa, Kelebek, p);

        Wall("Yatay 1", 24f, 30f, 48f, 30f, Thick, Sergi, Rampa, p);
        Wall("Yatay 2", 48f, 30f, 60f - half, 30f, Thick, AnaHol, Kelebek, p);
        Wall("Yatay 3", 60f + half, 30f, 72f, 30f, Thick, AnaHol, Kelebek, p);
    }

    static void BuildDoors(Transform p)
    {
        K1 = MakeDoor<Door>("K1 Depo - Sergi", 24f, 6f, false, DoorWidth, "Kapi", p);
        K2 = MakeDoor<Door>("K2 Sergi - Ana Hol", 48f, 15f, false, DoorWidth, "Kapi", p);
        K3 = MakeDoor<Door>("K3 Ana Hol - Kelebek", 60f, 30f, true, DoorWidth, "Kapi", p);
        K4 = MakeDoor<Door>("K4 Kelebek - Rampa", 48f, 45f, false, DoorWidth, "Kapi", p);
    }

    static T MakeDoor<T>(string name, float x, float z, bool alongX, float width, string material, Transform parent) where T : Door
    {
        Transform door = Group(name, parent);
        door.localPosition = new Vector3(x, 0f, z);
        door.localRotation = Quaternion.Euler(0f, alongX ? 0f : 90f, 0f);

        Transform panel = Box("Panel", new Vector3(0f, 1.4f, 0f), new Vector3(width, 2.8f, 0.3f), material, door, true);
        for (int i = -1; i <= 1; i += 2)
        {
            Box("Bolum", new Vector3(i * width / 4f, 0f, 0f), new Vector3(width / 2f - 0.3f, 2.2f, 0.36f), "Demir", panel);
            Box("Panel Cizgi", new Vector3(i * width / 4f, 0f, 0f), new Vector3(width / 2f - 0.6f, 0.12f, 0.4f), "Altin", panel);
            Box("Pervaz", new Vector3(i * (width / 2f + 0.12f), 1.55f, 0f), new Vector3(0.24f, 3.1f, 0.75f), "Altin", door, true);
        }
        foreach (Transform t in panel.GetComponentsInChildren<Transform>()) GameObjectUtility.SetStaticEditorFlags(t.gameObject, 0);
        Decal("Esik", -width / 2f, width / 2f, -0.35f, 0.35f, "Altin", door, 0.03f);

        var obstacle = door.gameObject.AddComponent<NavMeshObstacle>();
        obstacle.shape = NavMeshObstacleShape.Box;
        obstacle.center = Vector3.up;
        obstacle.size = new Vector3(width + 0.6f, 2f, 0.5f);
        obstacle.carving = true;
        obstacle.carveOnlyStationary = false;

        panel.gameObject.AddComponent<NavMeshModifier>().ignoreFromBuild = true;
        var component = door.gameObject.AddComponent<T>();
        component.panel = panel;
        return component;
    }

    static void BuildWarehouse(Transform p)
    {
        Floor("Zemin", 0f, 24f, 0f, 60f, "ZeminDepo", p);

        ShelfRow("Raflar A-B", 7f, 8f, 52f, p);
        ShelfRow("Raflar B-C", 16f, 8f, 52f, p);

        Transform wet = Decal("A Islak Zemin", 0.4f, 5.7f, 16f, 44f, "Demir", p, 0.02f);
        wet.GetComponent<Renderer>().sharedMaterial = MapMaterials.Puddle();
        GameObjectUtility.SetStaticEditorFlags(wet.gameObject, 0);
        var volume = Group("Islak Alan", p).gameObject.AddComponent<NavMeshModifierVolume>();
        volume.center = new Vector3(3f, 0.5f, 30f);
        volume.size = new Vector3(6.2f, 2f, 28f);
        volume.gameObject.layer = GroundLayer;
        volume.area = NavMesh.GetAreaFromName("Islak");
        WetOverlay = Box("Maliyet Ortusu", new Vector3(3f, 0.06f, 30f), new Vector3(5.3f, 0.02f, 28f), "Demir", p).gameObject;
        WetOverlay.GetComponent<Renderer>().sharedMaterial = MapMaterials.Overlay("MaliyetOrtusu", new Color(0.2f, 0.45f, 1f, 0.35f));
        foreach (float z in new[] { 15.2f, 44.8f }) Decal("Uyari Seridi", 0.3f, 5.8f, z - 0.25f, z + 0.25f, "Serit", p);
        Model("Varil", 1.3f, 47f, 20f, p, new Vector3(1.7f, 1.1f, 1.5f));

        Model("Kasalar", 9.6f, 42.5f, 90f, p, new Vector3(1.8f, 2.2f, 1.1f));
        Model("Kasalar", 11.9f, 43f, 10f, p, new Vector3(1.8f, 2.2f, 1.1f));
        Model("Palet", 14.1f, 14.5f, 0f, p, new Vector3(1.25f, 1.3f, 1.05f));
        Model("Kasalar", 12.1f, 14.2f, 180f, p, new Vector3(1.8f, 2.2f, 1.1f));
        Wall("B Duvari 1", 8f, 31.5f, 10f, 31.5f, 0.4f, Depo, Depo, p);
        Wall("B Duvari 2", 13f, 31.5f, 15f, 31.5f, 0.4f, Depo, Depo, p);
        WarehouseDoor = MakeDoor<SlidingDoor>("B Kapisi", 11.5f, 31.5f, true, DoorWidth, "Serit", p);
        WarehouseDoor.startOpen = true;

        ShelfAcross("C Raf 1", 17f, 21.2f, 39.5f, p);
        ShelfAcross("C Raf 2", 19.8f, 23.75f, 33.5f, p);
        ShelfAcross("C Raf 3", 17f, 21.2f, 27.5f, p);
        ShelfAcross("C Raf 4", 19.8f, 23.75f, 21.5f, p);
        ShelfAcross("C Raf 5", 17f, 21.2f, 15.5f, p);

        Model("Forklift", 15f, 56.6f, 200f, p, new Vector3(3.2f, 2.3f, 1.45f));
        Model("Palet", 20.5f, 57.5f, 15f, p, new Vector3(1.25f, 1.3f, 1.05f));
        Model("Kasalar", 22.6f, 57.8f, 0f, p, new Vector3(1.8f, 2.2f, 1.1f));
        Model("Varil", 22.5f, 54.6f, 70f, p, new Vector3(1.7f, 1.1f, 1.5f));
        Model("Kasalar", 1.6f, 1.6f, 0f, p, new Vector3(1.8f, 2.2f, 1.1f));
        Model("Palet", 4f, 1.5f, 0f, p, new Vector3(1.25f, 1.3f, 1.05f));
        Model("Varil", 10f, 1.6f, 30f, p, new Vector3(1.7f, 1.1f, 1.5f));
        Model("AletKutusu", 14.5f, 1.1f, 0f, p, new Vector3(1.1f, 1.25f, 0.66f));
        Decal("Yol Cizgisi 1", 1f, 22.6f, 53.6f, 53.75f, "Isaret", p);
        Decal("Yol Cizgisi 2", 1f, 22.6f, 7.2f, 7.35f, "Isaret", p);
        Decal("Giris Seridi", 2.5f, 5.5f, 58.9f, 59.6f, "Serit", p);
        Box("Giris Kapisi", new Vector3(4f, 1.3f, 59.68f), new Vector3(2.4f, 2.6f, 0.1f), "Demir", p);

        foreach (float z in new[] { 50f, 38f, 24f, 11f })
        {
            CeilingLamp(3f, z, Cold, 13f);
            CeilingLamp(20.5f, z, Cold, 13f);
            CeilingLamp(11.5f, z - 2f, Warm, 15f);
        }
        CeilingLamp(4f, 56f, Warm, 18f);
        CeilingLamp(20.5f, 5f, Warm, 20f);
        CeilingLamp(11.5f, 4f, Cold, 13f);
    }

    static void ShelfRow(string name, float x, float z0, float z1, Transform parent)
    {
        const float scale = 0.85f;
        Transform row = Group(name, parent);
        int count = Mathf.RoundToInt((z1 - z0) / 2.2f);
        for (int i = 0; i < count; i++)
        {
            Transform part = Group("Bolum " + (i + 1), row);
            part.localPosition = new Vector3(x, 0f, z0 + (i + 0.5f) * 2.2f);
            AddCollider(part, new Vector3(2f, 2.5f, 2.2f));
            if (i % 5 == 3)
            {
                Model("Kasalar", 0f, -0.05f, i % 2 * 180f + 90f, part, null, 1.15f);
                continue;
            }
            Model("Raf", -0.5f, 0f, 90f, part, null, scale);
            Model("Raf", 0.5f, 0f, -90f, part, null, scale);
        }
    }

    static void ShelfAcross(string name, float x0, float x1, float z, Transform parent)
    {
        Transform part = Group(name, parent);
        part.localPosition = new Vector3((x0 + x1) / 2f, 0f, z);
        AddCollider(part, new Vector3(x1 - x0, 2.6f, 1.2f));
        float scale = (x1 - x0) / 2f / 2.6f;
        Model("Raf", -(x1 - x0) / 4f, 0f, 0f, part, null, scale * 1.15f);
        Model("Raf", (x1 - x0) / 4f, 0f, 0f, part, null, scale * 1.15f);
    }

    static Collider AddCollider(Transform t, Vector3 size)
    {
        var box = t.gameObject.AddComponent<BoxCollider>();
        box.size = size;
        box.center = Vector3.up * size.y / 2f;
        t.gameObject.layer = ObstacleLayer;
        return box;
    }

    static void CeilingLamp(float x, float z, Color color, float intensity)
    {
        SpotLight("Lamba Isigi", new Vector3(x, 4.6f, z), new Vector3(x, 0f, z), color, intensity * 4f, 118f, false, Lights);
    }

    static void BuildGalleries(Transform p)
    {
        Floor("Zemin", 24f, 48f, 0f, 30f, "ZeminSergi", p);
        Wall("Bolme 1 Ust", 32.75f, 17.5f, 32.75f, 29.75f, 0.9f, Sergi, Sergi, p);
        Wall("Bolme 1 Alt", 32.75f, 0.25f, 32.75f, 11.3f, 0.9f, Sergi, Sergi, p);
        Wall("Bolme 2 Ust", 40.75f, 13.8f, 40.75f, 29.75f, 0.9f, Sergi, Sergi, p);
        Wall("Bolme 2 Alt", 40.75f, 0.25f, 40.75f, 7.5f, 0.9f, Sergi, Sergi, p);

        Statue("HeykelFiravun", 28f, 21.3f, 0f, p);
        Statue("HeykelRoma", 28f, 8.8f, 0f, p);
        Statue("HeykelSovalye", 36.5f, 21.3f, 0f, p);
        Statue("HeykelAt", 44f, 17.5f, 0f, p);
        Statue("HeykelAslan", 44f, 5f, 0f, p);

        Decal("Elmas Halisi", 43.6f, 47.4f, 25f, 28.8f, "Hali", p);
        Model("ElmasKaidesi", 45.5f, 26.9f, 0f, p, new Vector3(0.8f, 1.6f, 0.8f), 1.25f);
        PedestalDiamond = Diamond("Elmas", new Vector3(45.5f, 1.95f, 26.9f), 0.32f, p);
        foreach (float x in new[] { 44f, 47f }) Model("Bariyer", x, 28.3f, 0f, p);
        SpotLight("Elmas Isigi", new Vector3(45.5f, 6f, 25.5f), new Vector3(45.5f, 1.4f, 26.9f), new Color(0.7f, 0.95f, 1f), 160f, 40f, true, Lights);

        Decal("Hali 1", 25f, 27f, 2.8f, 27.4f, "Hali", p);
        Decal("Hali 2", 34.5f, 36.5f, 1.5f, 11.6f, "Hali", p);

        const float north = 29.62f;
        Painting("Tablo1", 28f, north, 0f, 2.2f, p);
        Painting("Tablo2", 30.7f, north, 0f, 1.5f, p);
        Painting("Tablo3", 35.2f, north, 0f, 1.7f, p);
        Painting("Tablo4", 38f, north, 0f, 2.1f, p);
        Painting("Tablo5", 43f, north, 0f, 1.6f, p);
        Painting("Tablo4", 24.36f, 14f, -90f, 2f, p);
        Painting("Tablo5", 24.36f, 24f, -90f, 2f, p);
        Painting("Tablo2", 33.32f, 23.5f, -90f, 2f, p);
        Painting("Tablo1", 41.32f, 21.5f, -90f, 2f, p);
        Painting("Tablo3", 47.62f, 9f, 90f, 2f, p);
        Painting("Tablo5", 40.18f, 22f, 90f, 2f, p);
        Painting("Tablo3", 32.18f, 24f, 90f, 2f, p);

        Model("Vazo", 31.4f, 1.3f, 0f, p, new Vector3(0.9f, 1.7f, 0.9f));
        Model("Kure", 34.2f, 28.6f, 0f, p, new Vector3(0.9f, 1.5f, 0.9f));
        Model("Lahit", 38.6f, 2.6f, 0f, p, new Vector3(1.1f, 1.3f, 2.8f));
        Model("Fosil", 39.2f, 27.8f, 0f, p, new Vector3(1.24f, 1.6f, 0.72f));
        Model("Vazo", 47f, 1.1f, 0f, p, new Vector3(0.9f, 1.7f, 0.9f));
        Model("Bitki", 25.2f, 28.8f, 0f, p, new Vector3(0.9f, 1.6f, 0.8f));
        Model("Bitki", 42.2f, 0.95f, 0f, p, new Vector3(0.9f, 1.6f, 0.8f));
        Model("Bank", 28.8f, 28.4f, 0f, p, new Vector3(2.2f, 1f, 0.8f));
        Model("Bank", 44f, 11.3f, 0f, p);

        foreach (float x in new[] { 26.5f, 36.8f }) Sconce(x, 0.4f, Vector3.forward, p, Lights);
        Sconce(24.4f, 19f, Vector3.right, p, Lights);
        Sconce(32.15f, 5f, Vector3.left, p, Lights);
        Sconce(33.35f, 7f, Vector3.right, p, Lights);
        Sconce(40.15f, 17f, Vector3.left, p, Lights);
        Sconce(41.35f, 4f, Vector3.right, p, Lights);
        Sconce(47.6f, 20f, Vector3.left, p, Lights);
        Sconce(32.15f, 20f, Vector3.left, p, Lights);
    }

    static void Statue(string model, float x, float z, float yaw, Transform parent)
    {
        Transform statue = Group("Heykel " + model, parent);
        statue.localPosition = new Vector3(x, 0f, z);
        Statues.Add(AddCollider(statue, new Vector3(1.9f, 2.9f, 1.9f)));
        Box("Kaide", new Vector3(0f, 0.2f, 0f), new Vector3(1.9f, 0.4f, 1.9f), "Mermer", statue);
        Box("Kaide Cita", new Vector3(0f, 0.43f, 0f), new Vector3(1.7f, 0.07f, 1.7f), "Altin", statue);
        Model(model, 0f, 0f, yaw, statue).localPosition = Vector3.up * 0.45f;
        SpotLight("Heykel Isigi", new Vector3(x - 1f, 6.5f, z - 2.5f), new Vector3(x, 1.2f, z), White, 75f, 52f, true, Lights);
    }

    public static GameObject Diamond(string name, Vector3 position, float radius, Transform parent)
    {
        var gem = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer), typeof(Spinner));
        gem.transform.SetParent(parent, false);
        gem.transform.localPosition = position;
        gem.transform.localScale = Vector3.one * radius;
        gem.GetComponent<MeshFilter>().sharedMesh = GemMesh();
        gem.GetComponent<MeshRenderer>().sharedMaterial = MapMaterials.Get("Elmas");
        PointLight("Parilti", Vector3.zero, new Color(0.45f, 0.95f, 1f), 3f, 3.5f, gem.transform);
        return gem;
    }

    static void BuildMainHall(Transform p)
    {
        Floor("Zemin", 48f, 72f, 0f, 30f, "ZeminAnaHol", p);
        Decal("Yolluk", 58.8f, 61.2f, 21f, 29.4f, "Hali", p);

        Board("Pano 1", 53.5f, 24.55f, "Tablo1", "Tablo3", p);
        Board("Pano 2", 66.5f, 24.55f, "Tablo4", "Tablo5", p);
        Board("Pano 3", 53.5f, 5.75f, "Tablo2", "Afis", p);
        Board("Pano 4", 66.5f, 5.75f, "Afis", "Tablo1", p);

        Transform dinosaur = Group("Dinozor Alani", p);
        dinosaur.localPosition = new Vector3(60f, 0f, 16.25f);
        AddCollider(dinosaur, new Vector3(10f, 1.3f, 6.4f));
        Model("Dinozor", 0f, 0f, 90f, dinosaur, new Vector3(3f, 4.6f, 7.4f), 1.08f);
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = -2; i <= 2; i++) Model("Bariyer", i * 1.95f, side * 3.1f, 0f, dinosaur);
            for (int i = -1; i <= 1; i++) Model("Bariyer", side * 4.9f, i * 1.95f, 90f, dinosaur);
        }
        SpotLight("Dinozor Isigi 1", new Vector3(55f, 9f, 9f), new Vector3(59f, 2f, 16.25f), White, 230f, 60f, true, Lights);
        SpotLight("Dinozor Isigi 2", new Vector3(66f, 9f, 11f), new Vector3(61f, 2f, 16.25f), Warm, 170f, 60f, false, Lights);

        foreach (Vector2 c in new[] { new Vector2(49.4f, 2f), new(49.4f, 28f), new(70.6f, 2f), new(70.6f, 28f), new(57f, 28.8f), new(63f, 28.8f), new(49.4f, 11.5f), new(49.4f, 18.5f) })
            Column(c.x, c.y, p);

        Model("Bank", 60f, 2f, 0f, p, new Vector3(2.2f, 1f, 0.8f));
        Model("Bank", 70.6f, 15f, 90f, p, new Vector3(2.2f, 1f, 0.8f));
        Model("Lahit", 70.4f, 20.5f, 0f, p, new Vector3(1.1f, 1.3f, 2.8f));
        Model("Vazo", 70.8f, 10f, 0f, p, new Vector3(0.9f, 1.7f, 0.9f));
        Model("Kure", 56.5f, 1.4f, 0f, p, new Vector3(0.9f, 1.5f, 0.9f));
        Model("Fosil", 63.5f, 1.2f, 0f, p, new Vector3(1.24f, 1.6f, 0.72f));
        Model("Bitki", 55f, 28.9f, 0f, p, new Vector3(0.9f, 1.6f, 0.8f));
        Model("Bitki", 65f, 28.9f, 0f, p, new Vector3(0.9f, 1.6f, 0.8f));
        Painting("Afis", 52.2f, 29.62f, 0f, 2.2f, p);
        Painting("Tablo2", 67.8f, 29.62f, 0f, 2.2f, p);

        foreach (float x in new[] { 52f, 60f, 68f }) Sconce(x, 0.4f, Vector3.forward, p, Lights);
        foreach (float z in new[] { 7f, 23f })
        {
            Sconce(48.4f, z, Vector3.right, p, Lights);
            Sconce(71.6f, z, Vector3.left, p, Lights);
        }
        foreach (float x in new[] { 50.5f, 69.5f }) Sconce(x, 29.6f, Vector3.back, p, Lights);
    }

    static void Board(string name, float x, float z, string front, string back, Transform parent)
    {
        Transform board = Group(name, parent);
        board.localPosition = new Vector3(x, 0f, z);
        Boards.Add(AddCollider(board, new Vector3(5f, 2.6f, 1.5f)));
        Box("Taban", new Vector3(0f, 0.12f, 0f), new Vector3(5f, 0.24f, 1.5f), "Mermer", board);
        Box("Govde", new Vector3(0f, 1.4f, 0f), new Vector3(4.8f, 2.4f, 0.9f), "KagitBordo", board);
        Box("Ust Cita", new Vector3(0f, 2.62f, 0f), new Vector3(5f, 0.14f, 1.1f), "Altin", board);
        foreach (float side in new[] { -2.42f, 2.42f }) Box("Yan Cita", new Vector3(side, 1.4f, 0f), new Vector3(0.12f, 2.4f, 1f), "Altin", board);
        BoardPicture(front, -1.15f, -0.5f, 0f, board);
        BoardPicture(back, 1.15f, -0.5f, 0f, board);
        BoardPicture(back, 0f, 0.5f, 180f, board);
        SpotLight("Pano Isigi", new Vector3(x, 5.5f, z - 3.5f), new Vector3(x, 1.4f, z), Warm, 110f, 75f, false, Lights);
    }

    static void BoardPicture(string picture, float x, float z, float yaw, Transform board)
    {
        Painting(picture, x, z, yaw, 1.9f, board);
        Transform frame = board.GetChild(board.childCount - 1);
        frame.localPosition = new Vector3(x, 1.45f, z);
    }

    static void BuildButterflyHall(Transform p)
    {
        Floor("Zemin", 48f, 72f, 30f, 60f, "ZeminKelebek", p);

        Transform cage = Group("Kafes", p);
        cage.localPosition = new Vector3(60f, 0f, 45f);
        Decal("Kafes Zemini", -3f, 3f, -3.75f, 3.75f, "Hali", cage, 0.04f);
        foreach (float x in new[] { -3f, 3f })
        {
            Box("Ust Kiris", new Vector3(x, 2.9f, 0f), new Vector3(0.14f, 0.14f, 7.5f), "Altin", cage);
            Box("Alt Kiris", new Vector3(x, 0.05f, 0f), new Vector3(0.2f, 0.1f, 7.5f), "Altin", cage);
            foreach (float z in new[] { -3.75f, 3.75f })
            {
                Cylinder("Direk", new Vector3(x, 1.5f, z), 0.13f, 3f, "Altin", cage, true);
                Box("Topuz", new Vector3(x, 3.08f, z), Vector3.one * 0.32f, "Altin", cage);
            }
        }
        foreach (float z in new[] { -3.75f, 3.75f })
        {
            Box("Ust Kiris", new Vector3(0f, 2.9f, z), new Vector3(6f, 0.14f, 0.14f), "Altin", cage);
            Box("Alt Kiris", new Vector3(0f, 0.05f, z), new Vector3(6f, 0.1f, 0.2f), "Altin", cage);
        }
        SpotLight("Kafes Isigi", new Vector3(60f, 9f, 41f), new Vector3(60f, 0f, 45f), Warm, 380f, 58f, true, Lights);

        LaserX(49f, 58f, 31f, p);
        LaserX(62f, 71f, 31f, p);
        LaserX(49f, 71f, 59f, p);
        LaserZ(49f, 31f, 43f, p);
        LaserZ(49f, 47f, 59f, p);
        LaserZ(71f, 31f, 59f, p);

        foreach (Vector2 t in new[] { new Vector2(52.5f, 35f), new(67.5f, 35f), new(52.5f, 55.5f), new(67.5f, 55.5f) })
        {
            Model("Agac", t.x, t.y, t.x * 7f, p, new Vector3(1.1f, 3f, 1.1f), 1.1f);
        }
        foreach (Vector2 t in new[] { new Vector2(68f, 45f), new(60f, 55.8f) })
            Model("Cicek", t.x, t.y, 0f, p, new Vector3(1.9f, 1.4f, 1.9f), 0.85f);

        Color leaf = new(0.62f, 1f, 0.78f);
        foreach (Vector2 l in new[] { new Vector2(53f, 38f), new(67f, 38f), new(53f, 52f), new(67f, 52f) })
            SpotLight("Bahce Isigi", new Vector3(l.x, 6.5f, l.y), new Vector3(l.x, 0f, l.y), leaf, 75f, 100f, false, Lights);
    }

    static void LaserX(float x0, float x1, float z, Transform p) => Laser(new Vector3((x0 + x1) / 2f, 0f, z), new Vector3(x1 - x0, 0.04f, 0.04f), p);
    static void LaserZ(float x, float z0, float z1, Transform p) => Laser(new Vector3(x, 0f, (z0 + z1) / 2f), new Vector3(0.04f, 0.04f, z1 - z0), p);

    static void Laser(Vector3 center, Vector3 size, Transform p)
    {
        foreach (float height in new[] { 0.5f, 1f, 1.5f })
        {
            Transform beam = Box("Lazer", center + Vector3.up * height, size, "Lazer", p);
            GameObjectUtility.SetStaticEditorFlags(beam.gameObject, 0);
            Lasers.Add(beam.GetComponent<Renderer>());
        }
        Vector3 half = new(size.x > 1f ? size.x / 2f : 0f, 0f, size.z > 1f ? size.z / 2f : 0f);
        Box("Lazer Diregi", center - half + Vector3.up * 0.85f, new Vector3(0.18f, 1.7f, 0.18f), "Demir", p);
        Box("Lazer Diregi", center + half + Vector3.up * 0.85f, new Vector3(0.18f, 1.7f, 0.18f), "Demir", p);
    }

    static void BuildLoadingRamp(Transform p)
    {
        Floor("Zemin", 24f, 48f, 30f, 60f, "ZeminRampa", p);
        RampObstacles.Add(Model("Minibus", 36f, 44.4f, 180f, p, new Vector3(6.4f, 3.2f, 3.3f), 0.85f).GetComponent<Collider>());
        foreach (float z in new[] { 42.2f, 46.6f }) Decal("Park Cizgisi", 31.5f, 41f, z - 0.08f, z + 0.08f, "Isaret", p);

        Model("Kulube", 28f, 50f, 0f, p, new Vector3(2.8f, 3.2f, 3.2f), 1.12f);
        Model("AletKutusu", 45.5f, 52.5f, 0f, p, new Vector3(1.7f, 1.5f, 1.05f), 1.4f);

        RampObstacle("Kasalar", 28f, 37f, 20f, new Vector3(1.9f, 2.3f, 1.2f), 1.1f, p);
        RampObstacle("Kasalar", 40.5f, 54f, 0f, new Vector3(1.9f, 2.3f, 1.2f), 1.1f, p);
        RampObstacle("Palet", 33.5f, 52.5f, 0f, new Vector3(1.9f, 1.95f, 1.6f), 1.5f, p);
        RampObstacle("Forklift", 43f, 37.5f, 150f, new Vector3(3.2f, 2.3f, 1.5f), 1f, p);
        Model("Varil", 26f, 42.5f, 0f, p, new Vector3(1.7f, 1.1f, 1.5f));
        Model("Varil", 46.3f, 33f, 45f, p, new Vector3(1.7f, 1.1f, 1.5f));
        Model("Palet", 34f, 32.4f, 0f, p, new Vector3(1.25f, 1.3f, 1.05f));
        Model("Kasalar", 36.2f, 32.2f, 0f, p, new Vector3(1.8f, 2.2f, 1.1f));

        Box("Rampa Cikisi", new Vector3(30f, 1.4f, 59.66f), new Vector3(6f, 2.8f, 0.14f), "Cikis", p);
        for (int i = 0; i < 4; i++) Box("Kepenk", new Vector3(30f, 2.75f - i * 0.16f, 59.56f), new Vector3(6f, 0.12f, 0.1f), "Demir", p);
        foreach (float x in new[] { 26.85f, 33.15f }) Box("Rampa Dikmesi", new Vector3(x, 1.45f, 59.5f), new Vector3(0.3f, 2.9f, 0.4f), "Serit", p);
        Decal("Rampa Seridi", 27f, 33f, 57.6f, 58.2f, "Serit", p);
        Box("Havalandirma 1", new Vector3(24.34f, 0.8f, 32f), new Vector3(0.1f, 1.4f, 1.4f), "Demir", p);
        Box("Havalandirma 2", new Vector3(40.5f, 0.8f, 30.34f), new Vector3(1.4f, 1.4f, 0.1f), "Demir", p);
        Box("Rakip Kapisi", new Vector3(36f, 1.2f, 59.66f), new Vector3(1.5f, 2.4f, 0.14f), "Cikis", p);
        Box("Rakip Kapisi Lamba", new Vector3(36f, 2.6f, 59.55f), new Vector3(0.8f, 0.14f, 0.2f), "Lazer", p);

        SpotLight("Minibus Isigi", new Vector3(37f, 8.5f, 38.5f), new Vector3(36.5f, 1f, 44.4f), White, 420f, 62f, true, Lights);
        SpotLight("Cikis Isigi", new Vector3(30f, 6.5f, 54.5f), new Vector3(30f, 0.5f, 59f), new Color(1f, 0.45f, 0.3f), 150f, 80f, false, Lights);
        SpotLight("Kulube Isigi", new Vector3(28f, 6.5f, 46f), new Vector3(28f, 1f, 49f), Warm, 150f, 75f, false, Lights);
        SpotLight("Alet Isigi", new Vector3(45f, 6.5f, 49f), new Vector3(45.5f, 0.5f, 52.5f), Warm, 130f, 70f, false, Lights);
        foreach (Vector2 l in new[] { new Vector2(28f, 34.5f), new(43f, 35f), new(45f, 44.5f), new(38f, 55.5f), new(28f, 42f) })
            SpotLight("Rampa Lambasi", new Vector3(l.x, 5.5f, l.y), new Vector3(l.x, 0f, l.y), Cold, 60f, 115f, false, Lights);
    }

    static void RampObstacle(string model, float x, float z, float yaw, Vector3 size, float scale, Transform p)
    {
        Collider collider = Model(model, x, z, yaw, p, size, scale).GetComponent<Collider>();
        RampObstacles.Add(collider);
    }
}
