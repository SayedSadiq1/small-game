using UnityEngine;

public class BlockSpawner : MonoBehaviour
{
    public GameObject blockPrefab;
    public float spawnRate = 1f;
    public float minX = -7f;
    public float maxX = 7f;
    public float spawnY = 6f;

    private float timer;

    void Update()
    {
        if (GameManager.instance != null && GameManager.instance.gameOver)
            return;

        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            SpawnBlock();
            timer = 0f;
        }
    }

    void SpawnBlock()
    {
        float randomX = Random.Range(minX, maxX);
        Vector3 spawnPos = new Vector3(randomX, spawnY, 0f);
        Instantiate(blockPrefab, spawnPos, Quaternion.identity);
    }
}