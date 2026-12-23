using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Öneri belgesindeki çizimlere göre (Docs/harita_genel.png, Docs/bolumler.png) 5 bölgenin
/// küplerle kaba halini kurar. Harita 72 x 60 birimdir: x sağa, z yukarı (kuzey).
/// Menü: Elmas Hırsızları > Haritayı Kur. Yalnızca "Harita" nesnesini silip yeniden kurar.
/// </summary>
public static class MapBuilder
{
    // --- Ayarlar ---
    const string ScenePath = "Assets/Scenes/Main.unity";
    const string MaterialFolder = "Assets/Materials";
    const string RootName = "Harita";
    const float WallHeight = 3f;
    const float WallThickness = 0.5f;
    const float DoorWidth = 3f;

    // --- Menü ---
    [MenuItem("Elmas Hırsızları/Haritayı Kur")]
    static void BuildFromMenu()
    {
        if (GameObject.Find(RootName) != null && !EditorUtility.DisplayDialog("Haritayı Kur",
                "Sahnedeki \"Harita\" nesnesi silinip yeniden kurulacak. İçinde elle yaptığın değişiklikler gider.",
                "Yeniden kur", "Vazgeç"))
            return;
        Build();
    }

    /// <summary>Açık sahnedeki haritayı baştan kurar. Sahneyi kaydetmez.</summary>
    public static void Build()
    {
        var old = GameObject.Find(RootName);
        if (old != null) Object.DestroyImmediate(old);

        var root = new GameObject(RootName).transform;
        BuildOuterWalls(Group("Dis Duvarlar", root));
        BuildInnerWalls(Group("Ic Duvarlar", root));
        BuildDoors(Group("Kapilar", root));
        BuildWarehouse(Group("1 Depo", root));
        BuildGalleries(Group("2 Sergi Salonlari", root));
        BuildMainHall(Group("3 Ana Hol", root));
        BuildButterflyHall(Group("4 Kelebek Salonu", root));
        BuildLoadingRamp(Group("5 Yukleme Rampasi", root));

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    /// <summary>Main sahnesini ilk kez oluşturur: harita, ışık ve bütün haritayı gören kamera.</summary>
    public static void CreateMainScene()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
        {
            Debug.LogError(ScenePath + " zaten var, üzerine yazılmadı.");
            return;
        }

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        Build();

        var camera = Camera.main;
        camera.transform.SetPositionAndRotation(new Vector3(36f, 62f, -16f), Quaternion.Euler(55f, 0f, 0f));
        camera.farClipPlane = 200f;

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
    }

    // --- Duvarlar ve kapılar ---
    static void BuildOuterWalls(Transform parent)
    {
        WallX("Guney", 0f, 72f, 0f, parent);
        WallX("Kuzey", 0f, 72f, 60f, parent);
        WallZ("Bati", 0f, 0f, 60f, parent);
        WallZ("Dogu", 72f, 0f, 60f, parent);
    }

    static void BuildInnerWalls(Transform parent)
    {
        const float half = DoorWidth / 2f;

        // Depo ile sergi salonları ve rampa arası (x = 24), K1 boşluğu z = 6
        WallZ("Depo Dogu 1", 24f, 0f, 6f - half, parent);
        WallZ("Depo Dogu 2", 24f, 6f + half, 60f, parent);

        // Orta ile sağ taraf arası (x = 48), K2 boşluğu z = 15, K4 boşluğu z = 45
        WallZ("Orta Dogu 1", 48f, 0f, 15f - half, parent);
        WallZ("Orta Dogu 2", 48f, 15f + half, 45f - half, parent);
        WallZ("Orta Dogu 3", 48f, 45f + half, 60f, parent);

        // Alt ile üst taraf arası (z = 30), K3 boşluğu x = 60
        WallX("Yatay 1", 24f, 60f - half, 30f, parent);
        WallX("Yatay 2", 60f + half, 72f, 30f, parent);
    }

    static void BuildDoors(Transform parent)
    {
        // Görev bitince açılacak kırmızı kapılar
        Box("K1 Depo - Sergi", 24f, 6f, WallThickness, DoorWidth, WallHeight, "Kapi", parent);
        Box("K2 Sergi - Ana Hol", 48f, 15f, WallThickness, DoorWidth, WallHeight, "Kapi", parent);
        Box("K3 Ana Hol - Kelebek", 60f, 30f, DoorWidth, WallThickness, WallHeight, "Kapi", parent);
        Box("K4 Kelebek - Rampa", 48f, 45f, WallThickness, DoorWidth, WallHeight, "Kapi", parent);
    }

    // --- Bölgeler (ölçüler çizimlerden) ---
    static void BuildWarehouse(Transform parent)
    {
        Floor("Zemin", 0f, 24f, 0f, 60f, "ZeminDepo", parent);
        Marker("Giris", 4f, 56f, 1.5f, 1.5f, "Giris", parent);

        // 3 yolu ayıran iki uzun duvar: A solda, B ortada, C sağda
        BoxRange("Ayirici A-B", 6f, 8f, 8f, 52f, WallHeight, "Bolme", parent);
        BoxRange("Ayirici B-C", 15f, 17f, 8f, 52f, WallHeight, "Bolme", parent);

        Marker("A Islak Zemin", 3f, 30f, 5f, 28f, "Islak", parent);
        BoxRange("B Kasalar", 8.5f, 13f, 40f, 45f, 1.5f, "Kasa", parent);
        BoxRange("B Kapisi", 8f, 15f, 31f, 32f, WallHeight, "SariKapi", parent);
        BoxRange("B Kasalar Alt", 10.5f, 15f, 12f, 17f, 1.5f, "Kasa", parent);
        BoxRange("C Raflar", 17f, 21f, 26f, 30f, 2.5f, "Kasa", parent);
    }

    static void BuildGalleries(Transform parent)
    {
        Floor("Zemin", 24f, 48f, 0f, 30f, "ZeminSergi", parent);

        BoxRange("Bolme 1 Ust", 32f, 33.5f, 17.5f, 30f, WallHeight, "Bolme", parent);
        BoxRange("Bolme 1 Alt", 32f, 33.5f, 0f, 11.3f, WallHeight, "Bolme", parent);
        BoxRange("Bolme 2 Ust", 40f, 41.5f, 13.8f, 30f, WallHeight, "Bolme", parent);
        BoxRange("Bolme 2 Alt", 40f, 41.5f, 0f, 7.5f, WallHeight, "Bolme", parent);

        Box("Heykel 1", 28f, 21.3f, 2f, 2f, 2f, "Heykel", parent);
        Box("Heykel 2", 28f, 8.8f, 2f, 2f, 2f, "Heykel", parent);
        Box("Heykel 3", 36.5f, 21.3f, 2f, 2f, 2f, "Heykel", parent);
        Box("Heykel 4", 44f, 17.5f, 2f, 2f, 2f, "Heykel", parent);
        Box("Heykel 5", 44f, 5f, 2f, 2f, 2f, "Heykel", parent);

        Box("Elmas Kaidesi", 45.5f, 26.9f, 1f, 1f, 1f, "Heykel", parent);
        var diamond = Box("Elmas", 45.5f, 26.9f, 0.6f, 0.6f, 0.6f, "Elmas", parent);
        diamond.localPosition += Vector3.up * 1.2f;
        diamond.localRotation = Quaternion.Euler(45f, 45f, 0f);
    }

    static void BuildMainHall(Transform parent)
    {
        Floor("Zemin", 48f, 72f, 0f, 30f, "ZeminAnaHol", parent);

        // Rakip hırsızın arkasına saklanacağı 4 pano
        BoxRange("Pano 1", 51f, 56f, 23.8f, 25.3f, 2.5f, "Pano", parent);
        BoxRange("Pano 2", 64f, 69f, 23.8f, 25.3f, 2.5f, "Pano", parent);
        BoxRange("Pano 3", 51f, 56f, 5f, 6.5f, 2.5f, "Pano", parent);
        BoxRange("Pano 4", 64f, 69f, 5f, 6.5f, 2.5f, "Pano", parent);

        BoxRange("Dinozor", 55f, 65f, 12.5f, 20f, 1.5f, "Dinozor", parent);
    }

    static void BuildButterflyHall(Transform parent)
    {
        Floor("Zemin", 48f, 72f, 30f, 60f, "ZeminKelebek", parent);

        // Kafes: zemindeki alan ve 4 köşe direği
        Marker("Kafes Alani", 60f, 45f, 6f, 7.5f, "Kafes", parent);
        Box("Kafes Direk 1", 57f, 41.25f, 0.3f, 0.3f, 2.5f, "KafesDirek", parent);
        Box("Kafes Direk 2", 63f, 41.25f, 0.3f, 0.3f, 2.5f, "KafesDirek", parent);
        Box("Kafes Direk 3", 57f, 48.75f, 0.3f, 0.3f, 2.5f, "KafesDirek", parent);
        Box("Kafes Direk 4", 63f, 48.75f, 0.3f, 0.3f, 2.5f, "KafesDirek", parent);

        // Duvar diplerindeki lazer alanları
        Marker("Lazer Guney", 60f, 30.7f, 23f, 0.8f, "Lazer", parent);
        Marker("Lazer Kuzey", 60f, 59.3f, 23f, 0.8f, "Lazer", parent);
        Marker("Lazer Bati", 48.7f, 45f, 0.8f, 27.8f, "Lazer", parent);
        Marker("Lazer Dogu", 71.3f, 45f, 0.8f, 27.8f, "Lazer", parent);
    }

    static void BuildLoadingRamp(Transform parent)
    {
        Floor("Zemin", 24f, 48f, 30f, 60f, "ZeminRampa", parent);

        BoxRange("Minibus", 32f, 40f, 41.3f, 47.5f, 2.2f, "Minibus", parent);
        BoxRange("Minibus Arka Kapi", 40f, 40.3f, 42.5f, 46.2f, 2f, "SariKapi", parent);
        BoxRange("Bekci Kulubesi", 26f, 30f, 47.5f, 52.4f, 2.5f, "Heykel", parent);
        BoxRange("Alet Kutusu", 44f, 47f, 51.2f, 53.8f, 1f, "Kasa", parent);

        // Çıkış genel haritadaki yerinde (kuzey duvarı); ayrıntı çizimindeki güney duvarı sergiye bitişik.
        BoxRange("Rampa Cikisi", 27f, 33f, 59.4f, 59.75f, 2.8f, "Cikis", parent);
        Marker("Rakip Girisi", 36f, 58.5f, 1.5f, 1.5f, "Cikis", parent);
    }

    // --- Yardımcılar ---
    static Transform Group(string name, Transform parent)
    {
        var group = new GameObject(name).transform;
        group.SetParent(parent, false);
        return group;
    }

    static void WallX(string name, float x0, float x1, float z, Transform parent) =>
        BoxRange("Duvar " + name, x0 - WallThickness / 2f, x1 + (x1 >= 72f ? WallThickness / 2f : 0f),
            z - WallThickness / 2f, z + WallThickness / 2f, WallHeight, "Duvar", parent);

    static void WallZ(string name, float x, float z0, float z1, Transform parent) =>
        Box("Duvar " + name, x, (z0 + z1) / 2f, WallThickness, z1 - z0, WallHeight, "Duvar", parent);

    static void Floor(string name, float x0, float x1, float z0, float z1, string material, Transform parent)
    {
        var floor = Box(name, (x0 + x1) / 2f, (z0 + z1) / 2f, x1 - x0, z1 - z0, 0.2f, material, parent);
        floor.localPosition += Vector3.down * 0.2f; // üst yüzey y = 0
    }

    /// <summary>Üstünde yürünebilen, çarpışması olmayan ince zemin işareti.</summary>
    static void Marker(string name, float x, float z, float sizeX, float sizeZ, string material, Transform parent)
    {
        var marker = Box(name, x, z, sizeX, sizeZ, 0.02f, material, parent);
        Object.DestroyImmediate(marker.GetComponent<Collider>());
    }

    static Transform BoxRange(string name, float x0, float x1, float z0, float z1, float height, string material, Transform parent) =>
        Box(name, (x0 + x1) / 2f, (z0 + z1) / 2f, x1 - x0, z1 - z0, height, material, parent);

    static Transform Box(string name, float x, float z, float sizeX, float sizeZ, float height, string material, Transform parent)
    {
        var box = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
        box.name = name;
        box.SetParent(parent, false);
        box.localPosition = new Vector3(x, height / 2f, z);
        box.localScale = new Vector3(sizeX, height, sizeZ);
        box.GetComponent<Renderer>().sharedMaterial = GetMaterial(material);
        return box;
    }

    // --- Renkler (çizimlerdeki renklere yakın) ---
    static readonly Dictionary<string, string> Colors = new Dictionary<string, string>
    {
        { "ZeminDepo", "#A9C8E6" }, { "ZeminSergi", "#F2BE9C" }, { "ZeminAnaHol", "#B5D6A2" },
        { "ZeminKelebek", "#CDB4E3" }, { "ZeminRampa", "#F2DC7A" },
        { "Duvar", "#3C3F46" }, { "Bolme", "#85888F" }, { "Kapi", "#E01B1B" }, { "SariKapi", "#FFA500" },
        { "Kasa", "#A0522D" }, { "Islak", "#4FA3FF" }, { "Giris", "#1E8E2E" }, { "Heykel", "#A5A5A5" },
        { "Elmas", "#28E6F0" }, { "Pano", "#55585E" }, { "Dinozor", "#D9C49A" }, { "Kafes", "#FFFFFF" },
        { "KafesDirek", "#7A1C8A" }, { "Lazer", "#F0455A" }, { "Minibus", "#3F66A8" }, { "Cikis", "#141414" },
    };

    static Material GetMaterial(string name)
    {
        var path = MaterialFolder + "/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null) return material;

        if (!AssetDatabase.IsValidFolder(MaterialFolder)) AssetDatabase.CreateFolder("Assets", "Materials");
        ColorUtility.TryParseHtmlString(Colors[name], out var color);
        material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = color };
        material.SetFloat("_Smoothness", 0.1f);
        AssetDatabase.CreateAsset(material, path);
        return material;
    }
}
