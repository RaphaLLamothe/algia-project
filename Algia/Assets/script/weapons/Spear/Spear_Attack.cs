using UnityEngine;
using Photon.Pun;

public class Spear_Attack : MonoBehaviour
{
    public Rigidbody2D rb;

    private float TimeBTAttack;
    public float StartTimeBTAttack;
    public Transform AttackPos;
    public float AttackRange;
    public int dash_force;
    public SpriteRenderer rd;
    public SpriteRenderer player;
    public int Damage;
    public weapons wp;
    public Transform Right;
    public Transform Left;
    public bool invent;


    private void Start()
    { 
        invent = true;
    }
    void Update()
    {   
        GetComponent<SpriteRenderer>().flipX = player.flipX;
        if (wp.spear)
        {
            if (TimeBTAttack <= 0)
            {
                if (Input.GetKeyDown(KeyCode.Mouse0) && invent)
                {
                    Collider2D[] EnemiesToDammadge = Physics2D.OverlapCircleAll(AttackPos.position, AttackRange);
                    for (int i = 0; i < EnemiesToDammadge.Length; i++)
                    {
                        if (EnemiesToDammadge[i].transform.tag == "Boss")
                        {
                            GameObject.Find("Boss").GetComponent<bossHealth_multiplayer>().takeDamage(20);
                        }
                        else if (EnemiesToDammadge[i].transform.tag == "Enemy")
                        {
                            Destroy(EnemiesToDammadge[i].gameObject);
                            player.GetComponent<CoinsPlayer>().AddCoins(5);
                        }
                    }
                    TimeBTAttack = StartTimeBTAttack;
                    if (player.flipX == true)
                    {
                        rb.AddForce(new Vector2(-dash_force, 0));
                    }
                    else
                    {
                        rb.AddForce(new Vector2(dash_force, 0));
                    }

                }
            }
            else
            {
                TimeBTAttack -= Time.deltaTime;
            }
        }
    }
}
