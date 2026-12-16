using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float spawnInterval = 1f;
    private float timer;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        // WHem the timer reasches the interval, spawn a bullet
        if (timer >= spawnInterval)
        {
            SpawnBullet();
            timer = 0f;
        }

    }

    void SpawnBullet()
    {
        // Spawns the bullet off the right side of the sacreen at a random height

        // In the function Vectorz(x,y), x controls where the sprite spawns from
        Vector2 spawnPos = new Vector2(-10f, Random.Range(-4.5f, 4.5f)); // spawning from right to left
        // Vector2 spawnPos = new Vector2(Random.Range(-10f, 10f), 10f); // spawning from top to bottom

        Instantiate(bulletPrefab, spawnPos, Quaternion.identity);
    }
}
