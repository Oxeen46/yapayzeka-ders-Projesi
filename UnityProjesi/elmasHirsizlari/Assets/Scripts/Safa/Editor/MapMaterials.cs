using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class MapMaterials
{
    const string Folder = "Assets/Materials";
    const float Matte = 0.15f;

    struct Recipe
    {
        public string color, texture;
        public float tile, smoothness, metallic, glow;
        public Recipe(string color, string texture = null, float tile = 1f, float smoothness = Matte, float metallic = 0f, float glow = 0f)
        {
            this.color = color; this.texture = texture; this.tile = tile;
            this.smoothness = smoothness; this.metallic = metallic; this.glow = glow;
        }
    }

    static readonly Dictionary<string, Recipe> Recipes = new()
    {
        { "ZeminDepo", new("#8E949E", "Beton", 4f, 0.3f) },
        { "ZeminSergi", new("#C98F5E", "Parke", 3f, 0.55f) },
        { "ZeminAnaHol", new("#FFFFFF", "Mermer", 4f, 0.8f) },
        { "ZeminKelebek", new("#C2CDB8", "BahceTasi", 5f, 0.25f) },
        { "ZeminRampa", new("#7C8088", "Beton", 5f, 0.25f) },
        { "DuvarTepe", new("#141926") },
        { "Tugla", new("#B9A79C", "Tugla", 2f) },
        { "BetonDuvar", new("#8A93A3", "Beton", 3f) },
        { "KagitBordo", new("#8C2F39", "DuvarKagidi", 1.5f) },
        { "KagitYesil", new("#2F6B5E", "DuvarKagidi", 1.5f) },
        { "KagitTurkuaz", new("#3D8A93", "DuvarKagidi", 1.5f) },
        { "Lambri", new("#B07A52", "Lambri", 1f, 0.4f) },
        { "LambriBeyaz", new("#D8D2C4", "Lambri", 1f, 0.35f) },
        { "Altin", new("#E0AE52", null, 1f, 0.65f, 0.9f) },
        { "Demir", new("#3A4252", null, 1f, 0.45f, 0.7f) },
        { "Mermer", new("#E6DFD0", null, 1f, 0.6f) },
        { "Hali", new("#FFFFFF", "Hali", 2f, 0.05f) },
        { "Serit", new("#FFFFFF", "Serit", 1.5f, 0.25f) },
        { "Kapi", new("#D42A2A", null, 1f, 0.45f, 0.2f, 0.25f) },
        { "Isik", new("#FFD9A0", null, 1f, 0.2f, 0f, 3.5f) },
        { "IsikSoguk", new("#9CC8FF", null, 1f, 0.6f, 0f, 1.1f) },
        { "Lazer", new("#FF2A3C", null, 1f, 0.2f, 0f, 4f) },
        { "Elmas", new("#7DEBF5", null, 1f, 0.95f, 0.1f, 1.3f) },
        { "Isaret", new("#FFC24A", null, 1f, 0.3f, 0f, 2f) },
        { "Cikis", new("#0B0E16") },
    };

    public static Material Get(string name)
    {
        string path = $"{Folder}/{name}.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            ModelLibrary.EnsureFolder(Folder);
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }
        Apply(material, Recipes[name]);
        return material;
    }

    static void Apply(Material m, Recipe r)
    {
        ColorUtility.TryParseHtmlString(r.color, out Color color);
        m.SetColor("_BaseColor", color);
        m.SetFloat("_Smoothness", r.smoothness);
        m.SetFloat("_Metallic", r.metallic);
        if (r.texture != null)
        {
            m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Textures/{r.texture}_Renk.png"));
            m.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Textures/{r.texture}_Normal.png"));
            m.EnableKeyword("_NORMALMAP");
            m.SetTextureScale("_BaseMap", Vector2.one / r.tile);
        }
        if (r.glow > 0f)
        {
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            m.SetColor("_EmissionColor", color.linear * r.glow);
        }
        EditorUtility.SetDirty(m);
    }

    public static Material Puddle() => Transparent("Islak", new Color(0.16f, 0.36f, 0.52f, 0.62f), 0.96f, "Universal Render Pipeline/Lit");

    public static Material Overlay(string name, Color color) => Transparent(name, color, 0f, "Universal Render Pipeline/Unlit");

    static Material Transparent(string name, Color color, float smoothness, string shader)
    {
        string path = $"{Folder}/{name}.mat";
        AssetDatabase.DeleteAsset(path);
        var m = new Material(Shader.Find(shader)) { renderQueue = 3000 };
        m.SetFloat("_Surface", 1f);
        m.SetFloat("_ZWrite", 0f);
        m.SetFloat("_Cull", 0f);
        m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.SetOverrideTag("RenderType", "Transparent");
        m.SetColor("_BaseColor", color);
        if (smoothness > 0f) m.SetFloat("_Smoothness", smoothness);
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    public static Material Painting(string name)
    {
        string path = $"{Folder}/{name}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(m, path);
        }
        m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Textures/Tablolar/{name}.jpg"));
        m.SetFloat("_Smoothness", 0.3f);
        return m;
    }
}
