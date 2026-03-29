using UnityEngine;

public class StunPowerUp : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        if (other.CompareTag("Player"))
        {
            foreach (GameObject go in enemies)
            {
                go.GetComponent<Enemy>().enemyStun();
            }

            Destroy(gameObject);
        }
    }

}
