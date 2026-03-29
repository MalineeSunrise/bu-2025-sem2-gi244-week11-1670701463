using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 3f;
    private Rigidbody rb;
    private GameObject player;
    public static bool isStun = false;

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
        if (isStun)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            return;
        }

        if (player != null)
        {
            Vector3 dir = player.transform.position - transform.position;
            dir.Normalize();
            rb.AddForce(dir * speed);
        }
    }

    IEnumerator StunPower()
    {
        isStun = true;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        

        yield return new WaitForSeconds(5);
        isStun = false;
    }

    public void enemyStun()
    {
        Debug.Log("enemyStun() called!");
        if (!isStun)
        {
            StartCoroutine(StunPower());
        }    
    }
}
