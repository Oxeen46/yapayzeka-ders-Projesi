using System.Collections.Generic;
using UnityEngine;

public interface IInteractable
{
    Vector3 Position { get; }
    string Prompt { get; }
    void Interact();
}

public static class Interactables
{
    public static readonly List<IInteractable> All = new();
}
