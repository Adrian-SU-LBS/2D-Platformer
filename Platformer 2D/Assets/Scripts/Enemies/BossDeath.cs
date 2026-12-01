using UnityEngine;

public class BossDeath : MonoBehaviour
{
    public GameObject potion;

    // Boss death script
    public void BossKilled()
    {
        Destroy(gameObject);
        Instantiate(potion, transform.position, transform.rotation);
    }
}
