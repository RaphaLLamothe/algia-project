using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeakSpots : MonoBehaviour
{
    public GameObject obj;
    public bool enter = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            Destroy(obj);
        }
    }
}
