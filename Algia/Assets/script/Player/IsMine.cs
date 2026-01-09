using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class IsMine : MonoBehaviour
{

    public PhotonView pv;
    private void Update()
    {
        if (!pv.IsMine)
        {
            gameObject.SetActive(false);
        }
    }
    

}
