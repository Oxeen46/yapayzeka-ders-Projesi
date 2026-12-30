using UnityEngine;

public interface IDebugInfo
{
    string DebugText { get; }
    Vector3[] DebugPath { get; }
    Transform DebugTransform { get; }
}
