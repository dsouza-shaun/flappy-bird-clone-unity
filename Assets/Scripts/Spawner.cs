using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Tooltip("The Pipes prefab to instantiate")]
    public Pipes prefab;

    [Tooltip("How many seconds between each pipe spawn")]
    public float spawnRate = 1f;

    [Tooltip("Minimum vertical offset applied to spawned pipes")]
    public float minHeight = -1f;

    [Tooltip("Maximum vertical offset applied to spawned pipes")]
    public float maxHeight = 2f;

    [Tooltip("Vertical gap between the top and bottom pipes")]
    public float verticalGap = 3f;

    private void OnEnable()
    {
        InvokeRepeating(nameof(Spawn), spawnRate, spawnRate);
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(Spawn));
    }

    private void Spawn()
    {
        Pipes pipes = Instantiate(prefab, transform.position, Quaternion.identity);
        pipes.transform.position += Vector3.up * Random.Range(minHeight, maxHeight);
        pipes.gap = verticalGap;
    }
}