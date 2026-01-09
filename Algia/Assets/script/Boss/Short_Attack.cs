using UnityEngine;
using System.Collections;

public class Short_Attack : MonoBehaviour
{
    private float TimeBTAttack;
    public float StartTimeBTAttack;

    public Transform AttackPos;
    public float AttackRange;

    public int Damage;

    private bool Isin = false;

    private void Start()
    {
        Manadge_Short_Attack.CanAttack += IsIN;
    }

    void Update()
    {
        if (TimeBTAttack <= 0)
        {
            if (Isin)
            {
                StartCoroutine(wait(3));
                Collider2D[] EnemiesToDammadge = Physics2D.OverlapCircleAll(AttackPos.position, AttackRange);
                for (int i = 0; i < EnemiesToDammadge.Length; i++)
                {
                    if (EnemiesToDammadge[i].transform.tag == "Player")
                    {
                        EnemiesToDammadge[i].GetComponent<PlayerHealth_multiplayer>().takeDamage(50);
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

    void IsIN()
    {
        if (Isin == false)
        {
            Isin = true;
        }
        if (Isin == true)
        {
            Isin = false;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(AttackPos.position, AttackRange);
    }

    private IEnumerator wait(float time)
    {
        yield return new WaitForSeconds(time);
    }
}
