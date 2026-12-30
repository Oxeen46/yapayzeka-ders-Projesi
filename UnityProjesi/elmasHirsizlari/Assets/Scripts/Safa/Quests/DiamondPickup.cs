using UnityEngine;

public class DiamondPickup : MonoBehaviour, IInteractable
{
    public bool Taken { get; private set; }

    void OnEnable() => Interactables.All.Add(this);
    void OnDisable() => Interactables.All.Remove(this);

    public Vector3 Position => transform.position;
    public string Prompt => Taken ? "" : "Elması al";

    public void Interact()
    {
        Taken = true;
        SoundManager.Play(Sound.Pickup, transform.position);
    }

    public void Drop(Vector3 position)
    {
        Taken = false;
        transform.position = new Vector3(position.x, transform.position.y, position.z);
        gameObject.SetActive(true);
    }
}
