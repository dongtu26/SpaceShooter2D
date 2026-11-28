using UnityEngine;

/// <summary>Điều khiển phi thuyền và tạo đạn khi người chơi giữ phím Space.</summary>
public class PlayerController : MonoBehaviour
{
    [SerializeField] private AudioSource shootAudioSource;
    [SerializeField] private AudioClip shootSound;
    [Header("Di chuyển")]
    public float moveSpeed = 6f;

    [Header("Bắn đạn")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 0.35f;

    private float nextFireTime;

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
            return;

        MovePlayer();
        Shoot();
    }

    private void MovePlayer()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) horizontal -= 1f;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) horizontal += 1f;
        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) vertical += 1f;
        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) vertical -= 1f;

        Vector3 direction = new Vector3(horizontal, vertical, 0f).normalized;
        transform.position += direction * moveSpeed * Time.deltaTime;

        // Giữ phi thuyền trong vùng nhìn thấy của camera.
        Camera cam = Camera.main;
        if (cam != null && cam.orthographic)
        {
            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;
            Vector3 p = transform.position;
            Vector3 center = cam.transform.position;
            p.x = Mathf.Clamp(p.x, center.x - halfWidth + 0.55f, center.x + halfWidth - 0.55f);
            p.y = Mathf.Clamp(p.y, center.y - halfHeight + 0.55f, center.y + halfHeight - 0.55f);
            transform.position = p;
        }
    }

    private void Shoot()
    {
        if (!Input.GetKey(KeyCode.Space)) return;
        if (bulletPrefab == null || firePoint == null) return;
        if (Time.time < nextFireTime) return;

        Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        if (shootAudioSource != null && shootSound != null)
        {
            shootAudioSource.PlayOneShot(shootSound);
        }
        nextFireTime = Time.time + fireRate;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy")) return;

        if (GameManager.Instance != null)
            GameManager.Instance.TakeDamage(1);

        Destroy(other.gameObject);
    }
}
