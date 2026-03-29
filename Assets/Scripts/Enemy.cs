using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 3f;
    private Rigidbody rb;
    private GameObject player;
    public bool isStun = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        player = GameObject.Find("Player");
    }

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
        
    }

    IEnumerator StunPower()
    {
        Vector3 dir = Vector3.zero;
        yield return new WaitForSeconds(5);
    }

    public void enemyStun()
    {
        if (isStun)
        {
            Vector3 dir = player.transform.position - transform.position;
            dir.Normalize();
            rb.AddForce(dir * speed);
        }

        else
        {
            StartCoroutine(StunPower());
        }
    }
}
