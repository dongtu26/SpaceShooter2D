
using UnityEngine;

/// <summary>Đạn bay thẳng lên trên và tiêu diệt kẻ địch khi va chạm.</summary>
public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 4f;

    [Header("Sound")]
    [SerializeField] private AudioClip enemyDownSound;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy")) return;

        if (GameManager.Instance != null)
            GameManager.Instance.AddScore(10);

        // Phát âm thanh trước khi tiêu diệt Enemy
        if (enemyDownSound != null)
        {
            AudioSource.PlayClipAtPoint(
                enemyDownSound,
                Camera.main != null ? Camera.main.transform.position : other.transform.position,
                1f
            );
        }

        Destroy(other.gameObject);
        Destroy(gameObject);
    }
}
