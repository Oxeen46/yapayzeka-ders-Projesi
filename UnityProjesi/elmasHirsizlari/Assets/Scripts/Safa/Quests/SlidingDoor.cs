using UnityEngine;

public class SlidingDoor : Door, IInteractable
{
    void OnEnable() => Interactables.All.Add(this);
    void OnDisable() => Interactables.All.Remove(this);

    public Vector3 Position => transform.position;
    public string Prompt => IsOpen ? "Kapıyı kapat" : "Kapıyı aç";
    public void Interact() => SetOpen(!IsOpen);
}
