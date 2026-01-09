using System;
using Unity.VisualScripting;
using UnityEngine;

public class NPC : MonoBehaviour
{
    private ShopManager shop;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            shop = collision.GetComponent<ShopManager>();
            shop.isIn = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            shop = collision.GetComponent<ShopManager>();
            shop.isIn = false;
        }
    }
}