using System;
using UnityEngine;

public class Manadge_Short_Attack : MonoBehaviour
{
    public static event Action CanAttack;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            CanAttack();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            CanAttack();
        }
    }
}
