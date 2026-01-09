using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;

public class PlayerHealth_multiplayer : MonoBehaviour
{
    public float maxHealth;
    public float currentHealth;
    public SpriteRenderer rd;
    public float wait;
    private bool Invincible = false;
    private TeleportNiveau_multiplayer tp;
    public MovePlayer_multiplayer mp;
    public void Start()
    {
        currentHealth = maxHealth;
    }

    public void Update()
    {
        if (currentHealth <= 0)
        {
            mp.rd.flipX = false;
            mp.scene = true;
            mp.Speed = 10;
            mp.rb.gravityScale = 0;
            currentHealth = maxHealth;
            PhotonNetwork.LoadLevel("Map base");
        }
    }
           
    public void SetMaxHealth(int health)
    {
        currentHealth = health;
        maxHealth = currentHealth;
    }

    public void SetHealth(int health)
    {
        currentHealth = health;
    }

    public void takeDamage(float dmg)
    {
        if (!Invincible)
        {
            currentHealth -= dmg;
            Invincible = true;
            StartCoroutine(animationDegat());
            StartCoroutine(Wait());
        }
    }

    public IEnumerator Wait()
    {
        yield return new WaitForSeconds(wait);
        Invincible = false;
    }
    public IEnumerator animationDegat()
    {
        while (Invincible)
        {
            rd.color = new Color(1f, 1f, 1f, 0f);
            yield return new WaitForSeconds(0.2f);
            rd.color = new Color(1f, 1f, 1f, 1f);
            yield return new WaitForSeconds(0.2f);
        }
              
    }
}
