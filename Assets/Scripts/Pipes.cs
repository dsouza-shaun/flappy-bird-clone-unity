using UnityEngine;

public class Pipes : MonoBehaviour
{
    [Tooltip("Horizontal movement speed of the pipes (units per second)")]
    public float speed = 5f;

    [Tooltip("Vertical gap between the top and bottom pipe")]
    public float gap = 3f;

    private float leftEdge;

    private void Start()
    {
        leftEdge = Camera.main.ScreenToWorldPoint(Vector3.zero).x - 1f;
    }

    private void Update()
    {
        transform.position += speed * Time.deltaTime * Vector3.left;

        if (transform.position.x < leftEdge)
        {
            Destroy(gameObject);
        }
    }
}