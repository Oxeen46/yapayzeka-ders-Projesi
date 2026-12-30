using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class ModelLibrary
{
    public static readonly string[] Characters = { "Oyuncu", "Ortak", "Bekci", "Rakip" };
    const string ModelFolder = "Assets/Models";
    const string PrefabFolder = "Assets/Prefabs/Modeller";

    [MenuItem("Elmas Hırsızları/Modelleri Hazırla")]
    public static void BuildAll()
    {
        EnsureFolder(PrefabFolder);
        foreach (string folder in AssetDatabase.GetSubFolders(ModelFolder))
        {
            string name = Path.GetFileName(folder);
            Material material = BuildMaterial(folder, name);
            BuildPrefab(folder, name, material);
        }
        AssetDatabase.SaveAssets();
    }

    static Material BuildMaterial(string folder, string name)
    {
        string path = $"{folder}/{name}.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>($"{folder}/{name}_Renk.jpg"));
        material.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>($"{folder}/{name}_Normal.jpg"));
        material.SetTexture("_MetallicGlossMap", AssetDatabase.LoadAssetAtPath<Texture2D>($"{folder}/{name}_Metal.png"));
        material.EnableKeyword("_NORMALMAP");
        material.EnableKeyword("_METALLICSPECGLOSSMAP");
        material.SetFloat("_Smoothness", 0.75f);
        EditorUtility.SetDirty(material);
        return material;
    }

    static void BuildPrefab(string folder, string name, Material material)
    {
        var instance = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"{folder}/{name}.fbx"));
        foreach (Renderer r in instance.GetComponentsInChildren<Renderer>()) r.sharedMaterial = material;
        if (System.Array.IndexOf(Characters, name) >= 0)
        {
            var animator = instance.GetComponent<Animator>();
            animator.runtimeAnimatorController = BuildController(folder, name);
            animator.applyRootMotion = false;
        }
        PrefabUtility.SaveAsPrefabAsset(instance, $"{PrefabFolder}/{name}.prefab");
        Object.DestroyImmediate(instance);
    }

    static AnimatorController BuildController(string folder, string name)
    {
        string path = $"{folder}/{name}.controller";
        AssetDatabase.DeleteAsset(path);
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(path);
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter(new AnimatorControllerParameter { name = "Rate", type = AnimatorControllerParameterType.Float, defaultFloat = 1f });

        AnimatorState state = controller.CreateBlendTreeInController("Hareket", out BlendTree tree);
        state.speedParameter = "Rate";
        state.speedParameterActive = true;
        tree.blendParameter = "Speed";
        tree.useAutomaticThresholds = false;
        tree.AddChild(Clip(folder, name, "Bekle"), 0f);
        tree.AddChild(Clip(folder, name, "Yuru"), 1f);
        tree.AddChild(Clip(folder, name, "Kos"), 2f);
        return controller;
    }

    static AnimationClip Clip(string folder, string name, string clip)
    {
        foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath($"{folder}/{name}@{clip}.fbx"))
            if (asset is AnimationClip c && !c.name.StartsWith("__preview")) return c;
        Debug.LogError($"{name}@{clip} animasyonu bulunamadı.");
        return null;
    }

    static readonly Dictionary<string, GameObject> cache = new();

    public static GameObject Prefab(string name)
    {
        if (!cache.TryGetValue(name, out GameObject prefab) || prefab == null)
            cache[name] = prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabFolder}/{name}.prefab");
        if (prefab == null) Debug.LogError($"{name} modeli yok. Önce 'Modelleri Hazırla' menüsünü çalıştır.");
        return prefab;
    }

    public static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }
}
