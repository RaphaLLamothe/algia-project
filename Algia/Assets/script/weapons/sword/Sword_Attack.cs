using UnityEngine;
using Photon.Pun;

public class Sword_Attack : MonoBehaviour
{
    private float TimeBTAttack;
    public float StartTimeBTAttack;

    public Transform AttackPos;
    public float AttackRange;

    public int Damage;

    public weapons wp;
    public SpriteRenderer rd;
    public SpriteRenderer player;
    public Transform Right;
    public Transform Left;


    void Update()
    {

        if (wp.sword)
        {
            if (TimeBTAttack <= 0)
            {
                if (Input.GetKeyDown(KeyCode.Mouse0))
                {
                    Collider2D[] EnemiesToDammadge = Physics2D.OverlapCircleAll(AttackPos.position, AttackRange);
                    for (int i = 0; i < EnemiesToDammadge.Length; i++)
                    {
                        if (EnemiesToDammadge[i].transform.tag == "Boss")
                        {
                            GameObject.Find("Boss").GetComponent<bossHealth_multiplayer>().takeDamage(Damage);
                        }
                        else if (EnemiesToDammadge[i].transform.tag == "Enemy")
                        {
                            Destroy(EnemiesToDammadge[i].gameObject);
                            GameObject.Find("Player").GetComponent<CoinsPlayer>().AddCoins(5);
                        }
                    }
                    TimeBTAttack = StartTimeBTAttack;
                }
            }
            else
            {
                TimeBTAttack -= Time.deltaTime;
            }
        }
        
    }
}
