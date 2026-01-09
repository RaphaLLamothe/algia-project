using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class arrowshooting : MonoBehaviourPun
{
    public GameObject arrow;
    private GameObject arrow2;
    public GameObject player;
    private bool shot = false;
    public weapons wp;
    public CoinsPlayer coinsPlayer;

    public bool invent;
    private PhotonView pv;

    private void Start()
    {
        pv = GetComponent<PhotonView>();
        invent = true;
    }
    void Update()
    {
        if (!pv.IsMine) return;
        else if (Input.GetKeyDown(KeyCode.Mouse0) && shot == false && invent)   
        {
            if (wp.bow)
            {
                pv.RPC("shoot", RpcTarget.All);
                StartCoroutine(waitBeforeShooting(0.5f));
            }       
        }
    }

    private IEnumerator waitBeforeShooting(float time)
    {
        yield return new WaitForSeconds(time);
        shot = false;

    }
    private IEnumerator waitThenDestroy(int time, GameObject obj)
    {
        yield return new WaitForSeconds(time);
        Destroy(obj);
    }

    [PunRPC]
    private void shoot()
    {
        Vector3 dir = new Vector3(player.transform.position.x, player.transform.position.y - 0.1f, player.transform.position.z);
        arrow2 = Instantiate(arrow, dir, Quaternion.identity);
        arrow2.GetComponent<arrow>().Player = coinsPlayer;
        if (player.GetComponent<SpriteRenderer>().flipX)
        {
            arrow2.GetComponent<Rigidbody2D>().velocity = transform.right * -30;
            arrow2.GetComponent<SpriteRenderer>().flipX = true;
        }
        else
        {
            arrow2.GetComponent<Rigidbody2D>().velocity = transform.right * 30;
            arrow2.GetComponent<SpriteRenderer>().flipX = false;
        }
        shot = true;
        StartCoroutine(waitThenDestroy(10, arrow2));
    }
}
