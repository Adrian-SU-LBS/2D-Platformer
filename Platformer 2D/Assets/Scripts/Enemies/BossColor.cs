using UnityEngine;

public class BossColor : MonoBehaviour
{
    SpriteRenderer colorRend;

    void Start()
    {
        colorRend = GetComponent<SpriteRenderer>();
    }

    public void BossHurtColor()
    {
        colorRend.material.color = Color.red;
    }

    public void BossRegularColor()
    {
        colorRend.material.color = Color.white;
    }
}
