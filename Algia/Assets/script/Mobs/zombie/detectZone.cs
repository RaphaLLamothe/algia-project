using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class detectZone : MonoBehaviour
{
    public ZombiePatrol zb;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.transform.tag == "Player")
        {
            zb.player = collision.GetComponent<Transform>();
            zb.combat1 = false;
            zb.combat2 = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.transform.tag == "Player")
        {
            zb.player = collision.GetComponent<Transform>();
            zb.combat1 = true;
            zb.combat2 = false;
        }
    }
}
