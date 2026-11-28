
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class EnemyRandomVisual : MonoBehaviour
{
    [SerializeField] private Sprite[] enemySprites;

    private void Awake()
    {
        if (enemySprites == null || enemySprites.Length == 0)
            return;

        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();

        int randomIndex = Random.Range(0, enemySprites.Length);

        spriteRenderer.sprite = enemySprites[randomIndex];
    }
}
