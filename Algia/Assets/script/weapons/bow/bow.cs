using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
public class bow : MonoBehaviourPun
{

    public SpriteRenderer player;
    public SpriteRenderer Bow;
    public Transform Right;
    public Transform Left;
    public weapons wp;
    private PhotonView photonView;

    private void Start()
    {
        photonView = GetComponent<PhotonView>();
    }
    void Update()
    {
        if (!photonView.IsMine) return;
        else
        {
            photonView.RPC("displayy", RpcTarget.All, wp.spear);
        }

        
    }

    [PunRPC]
    public void displayy(bool ok)
    {
        GetComponent<SpriteRenderer>().flipX = player.flipX;
        if (ok)
        {
            Bow.color = new Color(1, 1, 1, 1);
            if (player.flipX == false)
            {
                transform.position = new Vector3(Right.position.x + 0.3f, Right.position.y + 0.2f, Right.position.z);
            }
            else
            {
                transform.position = new Vector3(Left.position.x - 0.4f, Left.position.y + 0.2f, Left.position.z);
            }
        }
        else
        {
            Bow.color = new Color(0, 0, 0, 0);
        }
    }
}

