using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public Transform[] spawnPoints;
    public GameObject enemyPrefab;

    void Start()
    {
        //InvokeRepeating(nameof(RandomSpawn), 0, 5f);
        StartCoroutine(Hello());
        StartCoroutine(Goodbye());
    }

    void RandomSpawn()
    {
        var index = Random.Range(0, spawnPoints.Length);
        var spawnPoint = spawnPoints[index];
        Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
    }

    IEnumerator Hello()
    {
        Debug.Log("Hello" + Time.frameCount);
        yield return null;
        Debug.Log("Hello" + Time.frameCount);
        yield return null;
        Debug.Log("Hello" + Time.frameCount);
        yield return null;

    }

    IEnumerator Goodbye() 
    {
        yield return new WaitForSeconds(1);
        Debug.Log("Bye" + Time.frameCount + "" + Time.time);
    }

}
