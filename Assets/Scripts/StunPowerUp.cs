using UnityEngine;

public class StunPowerUp : MonoBehaviour
{
    public GameObject indiCator;
    private Enemy enemy;
    public GameObject player;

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
        if (other.CompareTag("Player"))
        {
            indiCator.SetActive(true);
            
        }
    }

    void LateUpdate()
    {
        indiCator.transform.position = player.transform.position + new Vector3(0, -0.5f, 0);
    }
}
