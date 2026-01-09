using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;

public class TeleportNiveau_multiplayer : MonoBehaviour
{
    public bool IsIn = false;
    public string Scene;
    private Animator fade;

    private void Start()
    {
        PhotonNetwork.AutomaticallySyncScene = true;
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) && IsIn && PhotonNetwork.IsMasterClient)
        {
            PhotonNetwork.LoadLevel(Scene);
        }
    }

    private IEnumerator Fade()
    {
        fade.SetTrigger("FadeIn");
        yield return new WaitForSeconds(1.5f);
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "Player")
        {
             IsIn = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.transform.tag == "Player")
        { 
            IsIn = false;
        }
    }

}
