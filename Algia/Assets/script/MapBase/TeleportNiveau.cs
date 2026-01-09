using System.Collections;
using UnityEngine;
using Photon.Pun;

public class TeleportNiveau : MonoBehaviour
{
    public bool IsIn = false;
    public string Scene;
    private MovePlayer_multiplayer mp;
    private Animator fade;
    private GameObject inv;
    private GameObject bag;
    private OpenInv bagOPEN;
    private GameObject healt;

    private void Start()
    {
        fade = GameObject.Find("FadeSystem").GetComponent<Animator>();
        bag = GameObject.Find("Bag");
        bagOPEN = GameObject.Find("Bag").GetComponent<OpenInv>(); 
        inv = GameObject.Find("Inventory");
        healt = GameObject.Find("healthbar");
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) && IsIn)
        {
            StartCoroutine(Fade());
        }
    }

    private IEnumerator Fade()
    {
        if (bagOPEN.isopen())
        {
            bagOPEN.close(false);
        }
        bag.SetActive(false); 
        healt.SetActive(false);
        mp.Speed = 0;
        mp.jumpForce = 500;
        fade.SetTrigger("FadeIn");
        yield return new WaitForSeconds(1.5f);
        PhotonNetwork.LoadLevel(Scene);
        mp.rd.flipX = false;
        mp.Speed = 400;
        mp.rb.gravityScale = 2;
        bag.SetActive(true);
        healt.SetActive(true);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            mp = collision.GetComponent<MovePlayer_multiplayer>();
            IsIn = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            mp = collision.GetComponent<MovePlayer_multiplayer>();
            IsIn = false;
        }
    }

}
