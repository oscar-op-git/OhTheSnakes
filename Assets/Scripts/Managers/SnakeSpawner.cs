using UnityEngine;

public class SnakeSpawner : MonoBehaviour
{
    public GameObject snakePrefab;
    public Vector2 spawnPosition = Vector2.zero;

    void Start()
    {
        Instantiate(snakePrefab, spawnPosition, Quaternion.identity);
    }
}
