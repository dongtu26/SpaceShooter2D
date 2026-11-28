using UnityEngine;

/// <summary>Kẻ địch di chuyển từ trên xuống; chạm phi thuyền sẽ làm mất một mạng.</summary>
public class Enemy : MonoBehaviour
{
    public float minSpeed = 2f;
    public float maxSpeed = 4f;

    private float moveSpeed;

    private void Start()
    {
        moveSpeed = Random.Range(minSpeed, maxSpeed);
    }

    private void Update()
    {
        transform.Translate(Vector3.down * moveSpeed * Time.deltaTime, Space.World);

        Camera cam = Camera.main;
        if (cam != null && transform.position.y < cam.transform.position.y - cam.orthographicSize - 1f)
            Destroy(gameObject);
    }
}
