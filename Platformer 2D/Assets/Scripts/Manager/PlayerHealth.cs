using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] int playerHealth = 5;
    [SerializeField] float invulnerableTime = 0.5f;
    bool isVulnerable;
    int startingHealth;

    void Start()
    {
        startingHealth = playerHealth;
    }

    public void ResetHealth()
    {
        playerHealth = startingHealth;
    }

    public void ChangePlayerHealth()
    {
        if (playerHealth <= 0)
        {
            FindAnyObjectByType<LevelManager>().RestartScene();
        }
        else if (!isVulnerable)
        {
            playerHealth--;
            isVulnerable = true;
            FindAnyObjectByType<PlayerColorScript>().PlayerHurtColor();
            Invoke("CancelInvulnerability", invulnerableTime);
            Debug.Log(playerHealth);
        }
    }

    // Instant kill, restarts the scene on collision
    public void InstaKill()
    {
        FindAnyObjectByType<LevelManager>().RestartScene();
    }



    void CancelInvulnerability()
    {
        isVulnerable = false;
        FindAnyObjectByType<PlayerColorScript>().PlayerRegularColor();
    }
}
