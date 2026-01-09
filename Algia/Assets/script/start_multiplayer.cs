using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class start_multiplayer : MonoBehaviour
{
    public weapons wp;
    private void Start()
    {
        wp.bow = false;
        wp.sword = false;
        wp.spear = false;
    }
}
