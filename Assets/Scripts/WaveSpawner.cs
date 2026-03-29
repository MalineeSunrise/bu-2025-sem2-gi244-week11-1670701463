using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    public Transform[] spawnPoints;
    public Wave[] waves;

    public GameObject enemyPrefabs;
    public GameObject powerUpPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnEnemy());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator SpawnEnemy()
    {
        foreach (Wave currentWave in waves)
        {
            List<Transform> selectedPoints = new List<Transform>(spawnPoints);
            while (selectedPoints.Count > currentWave.numberOfRandomSpawnPoint)
            {
                selectedPoints.RemoveAt(Random.Range(0, selectedPoints.Count));
            }

            for (int i = 0; i < currentWave.numberOfPowerUp; i++)
            {
                Transform sp = selectedPoints[Random.Range(0, selectedPoints.Count)];
                Vector3 raisedPos = new Vector3(sp.position.x, sp.position.y + 0.5f, sp.position.z);
                Instantiate(powerUpPrefab, raisedPos, Quaternion.identity);
            }

            yield return new WaitForSeconds(currentWave.delayStart);

            for (int i = 0; i < currentWave.totalSpawnEnemies; i++)
            {
                Transform sp = selectedPoints[Random.Range(0, selectedPoints.Count)];
                Instantiate(enemyPrefabs, sp.position, Quaternion.identity);

                if (i < currentWave.totalSpawnEnemies - 1)
                {
                    yield return new WaitForSeconds(currentWave.spawnInterval);
                }
            }

            yield return new WaitForSeconds(10);
        }
    }

}
