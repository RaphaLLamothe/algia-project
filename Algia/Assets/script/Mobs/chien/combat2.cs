using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class combat2 : MonoBehaviour
{
    public EnemyPatrol enemy;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            enemy.ph = collision.GetComponent<PlayerHealth_multiplayer>();
            enemy.Combat1 = false;
            enemy.Combat2 = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            enemy.ph = collision.GetComponent<PlayerHealth_multiplayer>();
            enemy.Combat1 = true;
            enemy.Combat2 = false;
        }
    }

}
