using UnityEditor;
using UnityEngine;

public static class ProjectSetup
{
    public static void Apply()
    {
        var tags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layers = tags.FindProperty("layers");
        layers.GetArrayElementAtIndex(MapParts.ObstacleLayer).stringValue = "Engel";
        layers.GetArrayElementAtIndex(MapParts.GroundLayer).stringValue = "Zemin";
        layers.GetArrayElementAtIndex(MapParts.CharacterLayer).stringValue = "Karakter";
        tags.ApplyModifiedProperties();

        var areas = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/NavMeshAreas.asset")[0]);
        areas.FindProperty("areas").GetArrayElementAtIndex(3).FindPropertyRelative("name").stringValue = "Islak";
        areas.ApplyModifiedProperties();

        Physics.IgnoreLayerCollision(MapParts.CharacterLayer, MapParts.CharacterLayer, true);
    }
}
