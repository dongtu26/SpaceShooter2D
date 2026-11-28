using UnityEngine;

/// <summary>Tạo kẻ địch tại các vị trí ngẫu nhiên ở cạnh trên màn hình.</summary>
public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnInterval = 1.2f;

    private float timer;

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
            return;
        if (enemyPrefab == null || Camera.main == null)
            return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnEnemy();
        }
    }

    private void SpawnEnemy()
    {
        Camera cam = Camera.main;
        float halfWidth = cam.orthographicSize * cam.aspect;
        float x = Random.Range(cam.transform.position.x - halfWidth + 0.5f,
                               cam.transform.position.x + halfWidth - 0.5f);
        float y = cam.transform.position.y + cam.orthographicSize + 0.7f;

        Instantiate(enemyPrefab, new Vector3(x, y, 0f), Quaternion.identity);
    }
}
