using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetectZone_Squelette : MonoBehaviour
{

    public ShootArrow SA;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.transform.tag == "Player")
        {
            SA.player = collision.GetComponent<Transform>();
            SA.combat = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.transform.tag == "Player")
        {
            SA.player = collision.GetComponent<Transform>();
            SA.combat = false;
        }
    }
}
