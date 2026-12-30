using UnityEditor;
using UnityEngine;

public class ModelImportSettings : AssetPostprocessor
{
    bool IsModel => assetPath.StartsWith("Assets/Models/");

    void OnPreprocessModel()
    {
        if (!IsModel) return;
        var importer = (ModelImporter)assetImporter;
        importer.preserveHierarchy = true;
        importer.materialImportMode = ModelImporterMaterialImportMode.None;
        importer.importCameras = importer.importLights = false;
        importer.animationType = IsCharacter ? ModelImporterAnimationType.Generic : ModelImporterAnimationType.None;
        if (IsCharacter) importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        importer.importAnimation = assetPath.Contains("@");
        importer.isReadable = false;
    }

    bool IsCharacter
    {
        get
        {
            foreach (string name in ModelLibrary.Characters)
                if (assetPath.Contains("/" + name + "/")) return true;
            return false;
        }
    }

    void OnPreprocessAnimation()
    {
        if (!IsModel || !assetPath.Contains("@")) return;
        var importer = (ModelImporter)assetImporter;
        ModelImporterClipAnimation[] clips = importer.defaultClipAnimations;
        foreach (ModelImporterClipAnimation clip in clips)
        {
            clip.name = System.IO.Path.GetFileNameWithoutExtension(assetPath).Split('@')[1];
            clip.loopTime = true;
        }
        importer.clipAnimations = clips;
    }

    void OnPreprocessTexture()
    {
        if (!IsModel && !assetPath.StartsWith("Assets/Textures/")) return;
        var importer = (TextureImporter)assetImporter;
        if (assetPath.Contains("_Normal")) importer.textureType = TextureImporterType.NormalMap;
        if (assetPath.Contains("_Metal")) importer.sRGBTexture = false;
        if (assetPath.EndsWith("/Sis.png")) importer.alphaIsTransparency = true;
        importer.maxTextureSize = 1024;
        importer.anisoLevel = 4;
    }
}
