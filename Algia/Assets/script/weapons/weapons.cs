using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class weapons : MonoBehaviourPun
{
    public bool bow;
    public bool sword;
    public bool spear;

    public GameObject Boww;
    public GameObject Swordd;
    public GameObject Spearr;

    public Transform Right;
    public Transform Left;

    public Transform Spear_AttackPos;
    public int Spear_AttackRange;

    public Transform Sword_AttackPos;
    public int Sword_AttackRange;

    private void Start()
    {
        bow = false;
        sword = true; 
        spear = false;

        Boww.SetActive(bow);
        Swordd.SetActive(sword);
        Spearr.SetActive(spear);


    }

    public void Bow(bool ok)
    {
        bow = ok;
        
        if (ok)
        {
            photonView.RPC("display_bow", RpcTarget.All, ok);
            photonView.RPC("display_spear", RpcTarget.All, !ok);
            photonView.RPC("display_sword", RpcTarget.All, !ok);
        }
        
    }

    public void Sword(bool ok)
    {
        sword = ok;
        if (ok)
        {
            photonView.RPC("display_bow", RpcTarget.All, !ok);
            photonView.RPC("display_spear", RpcTarget.All, !ok);
            photonView.RPC("display_sword", RpcTarget.All, ok);
        }
    }

    public void Spear(bool ok)
    {
        spear = ok;
        if(ok)
        {
            photonView.RPC("display_bow", RpcTarget.All, !ok);
            photonView.RPC("display_sword", RpcTarget.All, !ok);
            photonView.RPC("display_spear", RpcTarget.All, ok);
        }
        
    }

    [PunRPC]
    void display_bow(bool ok)
    {
        Boww.SetActive(ok);
        Boww.GetComponent<SpriteRenderer>().flipX = GetComponent<SpriteRenderer>().flipX;
        if (ok)
        {
            if (GetComponent<SpriteRenderer>().flipX == false)
            {
                Boww.transform.position = new Vector3(Right.position.x + 0.3f, Right.position.y + 0.2f, Right.position.z);
            }
            else
            {
                Boww.transform.position = new Vector3(Left.position.x - 0.4f, Left.position.y + 0.2f, Left.position.z);
            }
        }
    }

    [PunRPC]
    void display_spear(bool ok)
    {
        Spearr.SetActive(ok);
        if (ok)
        {
            if (GetComponent<SpriteRenderer>().flipX == false)
            {
                Spearr.transform.position = new Vector3(Right.position.x + 0.3f, Right.position.y - 0.2f, Right.position.z);
                Spearr.transform.rotation = Quaternion.Euler(0, 0, -40);
                Spear_AttackPos.position = new Vector3(Right.position.x + Spear_AttackRange, Right.position.y, Right.position.z);
            }
            else
            {
                Spearr.transform.position = new Vector3(Left.position.x - 0.4f, Left.position.y - 0.2f, Left.position.z);
                Spearr.transform.rotation = Quaternion.Euler(0, 0, 40);
                Spear_AttackPos.position = new Vector3(Left.position.x - Spear_AttackRange - 0.4f, Left.position.y + 0.2f, Left.position.z);
            }
        }
    }

    [PunRPC]
    void display_sword(bool ok)
    {
        Swordd.SetActive(ok);
        Swordd.GetComponent<SpriteRenderer>().flipX = GetComponent<SpriteRenderer>().flipX;
        if (ok)
        {
            if (GetComponent<SpriteRenderer>().flipX == false)
            {
                Swordd.transform.position = new Vector3(Right.position.x + 0.3f, Right.position.y + 0.2f, Right.position.z);
                Sword_AttackPos.position = new Vector3(Right.position.x + Sword_AttackRange, Right.position.y, Right.position.z);
            }
            else
            {
                Swordd.transform.position = new Vector3(Left.position.x - 0.4f, Left.position.y + 0.2f, Left.position.z);
                Sword_AttackPos.position = new Vector3(Left.position.x - Sword_AttackRange - 0.4f, Left.position.y + 0.2f, Left.position.z);
            }
        } 
    }
}
