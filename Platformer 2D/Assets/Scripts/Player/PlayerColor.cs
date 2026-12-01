using UnityEngine;

public class PlayerColorScript : MonoBehaviour
{

    SpriteRenderer colorRend;

    void Start()
    {
        colorRend = GetComponent<SpriteRenderer>();
    }

    // Colors for player damaged
    public void PlayerHurtColor()
    {
        colorRend.material.color = Color.red;
    }

    public void PlayerRegularColor()
    {
        colorRend.material.color = Color.white;
    }
}
