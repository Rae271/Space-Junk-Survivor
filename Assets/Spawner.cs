using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject asteroidPrefab;
    public GameObject scrapPrefab;

    public GameObject shieldPowerupPrefab;
    public GameObject slowPowerupPrefab;

    public float asteroidSpawnRate = 2f;
    public float scrapSpawnRate = 0.8f;
    public float powerupSpawnRate = 8f;

    public float asteroidSpeed = 3f;

    private int asteroidAmount = 1;
    private float difficultyTimer = 0f;
    private int difficultyStage = 0;

    void Start()
    {
        InvokeRepeating(nameof(SpawnAsteroids), 1f, asteroidSpawnRate);
        InvokeRepeating(nameof(SpawnScrap), 1.5f, scrapSpawnRate);
        InvokeRepeating(nameof(SpawnPowerup), 8f, powerupSpawnRate);
    }

    void Update()
    {
        difficultyTimer += Time.deltaTime;

        if (difficultyTimer >= 12f)
        {
            difficultyTimer = 0f;
            difficultyStage++;

            if (difficultyStage % 2 == 1)
            {
                asteroidSpawnRate -= 0.25f;

                if (asteroidSpawnRate < 0.6f)
                {
                    asteroidSpawnRate = 0.6f;
                }

                CancelInvoke(nameof(SpawnAsteroids));
                InvokeRepeating(nameof(SpawnAsteroids), 0f, asteroidSpawnRate);
            }
            else
            {
                asteroidSpeed += 0.75f;
                asteroidAmount += 2;
            }

            Debug.Log("Difficulty increased! Stage: " + difficultyStage);
        }
    }

    void SpawnAsteroids()
    {
        for (int i = 0; i < asteroidAmount; i++)
        {
            float y = Random.Range(-3.8f, 3.8f);
            Vector2 spawnPos = new Vector2(8f + (i * 1.2f), y);

            GameObject asteroid = Instantiate(asteroidPrefab, spawnPos, Quaternion.identity);

            Asteroid asteroidScript = asteroid.GetComponent<Asteroid>();

            if (asteroidScript != null)
            {
                asteroidScript.speed = asteroidSpeed;
            }
        }
    }

    void SpawnScrap()
    {
        float y = Random.Range(-3.8f, 3.8f);
        Vector2 spawnPos = new Vector2(8f, y);

        Instantiate(scrapPrefab, spawnPos, Quaternion.identity);
    }

    void SpawnPowerup()
    {
        int chance = Random.Range(1, 101);

        if (chance <= 35)
        {
            float y = Random.Range(-3.8f, 3.8f);
            Vector2 spawnPos = new Vector2(8f, y);

            if (Random.value < 0.5f)
            {
                Instantiate(shieldPowerupPrefab, spawnPos, Quaternion.identity);
            }
            else
            {
                Instantiate(slowPowerupPrefab, spawnPos, Quaternion.identity);
            }
        }
    }
}