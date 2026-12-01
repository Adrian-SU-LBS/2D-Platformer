using UnityEngine;

public class BossHealth : MonoBehaviour
{

    [SerializeField] float deathDelay = 0.5f;


    public void ChangeBossHealth()
    {
        FindAnyObjectByType<BossColor>().BossHurtColor();
        Invoke("KillBoss", deathDelay); // Delay to make it hurt before disappearing
    }

    void KillBoss()
    {
        FindAnyObjectByType<BossDeath>().BossKilled();
    }
}
