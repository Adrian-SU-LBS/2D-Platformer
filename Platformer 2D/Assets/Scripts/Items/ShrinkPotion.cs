using UnityEngine;

public class ShrinkPotion : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            FindAnyObjectByType<PlayerScale>().ShrinkPlayer();
            Destroy(gameObject);
        }
    }
}
