using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class arrow : MonoBehaviour
{

    public CoinsPlayer Player;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "Boss")
        {
            GameObject.Find("Boss").GetComponent<bossHealth_multiplayer>().takeDamage(20);
            Destroy(gameObject);
        }
        if (collision.transform.tag != "Enemy" && collision.transform.tag != "Player" && collision.transform.tag != "EnemyDecoration")
        { 
            GetComponent<Rigidbody2D>().velocity = Vector2.zero;
            GetComponent<Rigidbody2D>().isKinematic = true;
        }
        if (collision.transform.tag == "Enemy")
        {
            Destroy(collision.gameObject);
            Destroy(gameObject);
            Player.GetComponent<CoinsPlayer>().AddCoins(5);
        }
    }
}
