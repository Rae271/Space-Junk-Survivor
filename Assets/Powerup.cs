using UnityEngine;

public enum PowerupType
{
    Shield,
    SlowMotion
}

public class Powerup : MonoBehaviour
{
    public PowerupType powerupType;
    public float speed = 4f;
    public float slowDuration = 5f;

    void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;

        if (transform.position.x < -10f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (powerupType == PowerupType.Shield)
            {
                GameManager.instance.ActivateShield();
            }
            else if (powerupType == PowerupType.SlowMotion)
            {
                GameManager.instance.ActivateSlowMotion(slowDuration);
            }

            Destroy(gameObject);
        }
    }
}