using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public GameObject Shop;
    public bool isIn;
    public MovePlayer_multiplayer mp;
    private bool IsOpen;
    public OpenInv inv;
    public GameObject health;
    public GameObject bag;

    private void Start()
    {
        Shop.SetActive(false);
        IsOpen = false;
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (isIn && (IsOpen == false))
            {
                mp.CanMove = false;
                Shop.SetActive(true);
                IsOpen = true;
                health.SetActive(false);
                inv.close(false);
                bag.SetActive(false);

            }
            else if (isIn && (IsOpen == true))
            {
                mp.CanMove = true;
                Shop.SetActive(false);
                IsOpen = false;
                health.SetActive(true);
                bag.SetActive(true);
            }
        }
        
    }
}
