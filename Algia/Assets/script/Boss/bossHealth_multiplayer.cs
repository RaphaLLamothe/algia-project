using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;

public class bossHealth_multiplayer : MonoBehaviour
{
    public int Health { get; set; }
    private SpriteRenderer rd;
    private bool Invincible;

    private void Start()
    {
        Health = 1000;
        rd = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (Health <= 0)
        {
            Destroy(gameObject);
            PhotonNetwork.LoadLevel("Map base");
        }
    }

    public void takeDamage(int dmg)
    {
        Health -= dmg;
        rd.color = new Color(1f, 1f, 1f, 0f);
        StartCoroutine(wait());
    }

    private IEnumerator wait()
    {
        Vector3 act = transform.position;
        Vector3 dir = new Vector3(transform.position.x - 0.2f, transform.position.y, transform.position.z);
        transform.position = dir;
        yield return new WaitForSeconds(0.2f);
        rd.color = new Color(1f, 1f, 1f, 1f);
        transform.position = act;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "Player")
        {
            collision.GetComponent<PlayerHealth_multiplayer>().takeDamage(1000);
        }
    }

    public void SetInvincible(bool invincible)
    {
        Invincible = invincible;
    }
}