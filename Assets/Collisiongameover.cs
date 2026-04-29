using UnityEngine;
using System.Collections;

public class CollisionGameOver : MonoBehaviour
{
    public float invincibilityTime = 3f;
    public float flashInterval = 0.15f;

    private bool isInvincible = false;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Asteroid") && !isInvincible)
        {
            GameManager.instance.LoseLife();
            Destroy(collision.gameObject);

            StartCoroutine(InvincibilityFlash());
        }
    }

    IEnumerator InvincibilityFlash()
    {
        isInvincible = true;

        float timer = 0f;

        while (timer < invincibilityTime)
        {
            spriteRenderer.enabled = false;
            yield return new WaitForSeconds(flashInterval);

            spriteRenderer.enabled = true;
            yield return new WaitForSeconds(flashInterval);

            timer += flashInterval * 2f;
        }

        spriteRenderer.enabled = true;
        isInvincible = false;
    }
}