using UnityEngine;

public class SwordAttack : MonoBehaviour
{
    // Script that one shots the boss
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            FindAnyObjectByType<BossHealth>().ChangeBossHealth();
            Destroy(gameObject);
        }
    }
}
