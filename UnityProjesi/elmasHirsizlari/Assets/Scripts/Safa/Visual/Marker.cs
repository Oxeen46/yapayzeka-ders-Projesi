using UnityEngine;

public class Marker : MonoBehaviour
{
    public Transform arrow;
    public float height = 2.6f;

    public string Label { get; private set; }
    public bool Visible => arrow.gameObject.activeSelf;

    void Awake() => Hide();

    public void Show(Vector3 position, string label)
    {
        transform.position = new Vector3(position.x, 0f, position.z);
        Label = label;
        arrow.gameObject.SetActive(true);
    }

    public void Hide() => arrow.gameObject.SetActive(false);

    void Update()
    {
        arrow.localPosition = Vector3.up * (height + Mathf.Abs(Mathf.Sin(Time.time * 4f)) * 0.4f);
        arrow.Rotate(0f, 120f * Time.deltaTime, 0f, Space.World);
    }
}
