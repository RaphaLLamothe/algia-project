using System.Collections;
using UnityEngine;

public class Hades_Stab : MonoBehaviour
{
    public int _time;
    public bool ok;
    private bossHealth_multiplayer bh;
    private SpriteRenderer rd;

    public Transform AttackPos;
    public float AttackRange;

    private void Start()
    {
        bh = GameObject.Find("Boss").GetComponent<bossHealth_multiplayer>();
        rd = GetComponent<SpriteRenderer>();
        ok = true;
    }

    public void Stab()
    {
        bh.SetInvincible(true);
        rd.color = new Color(1f, 1f, 1f, 0f);
        //PhotonNetwork.PlayerList
        rd.color = new Color(1f, 1f, 1f, 1f);
        StartCoroutine(waitforaattack(3));
        Collider2D[] EnemiesToDammadge = Physics2D.OverlapCircleAll(AttackPos.position, AttackRange);
        for (int i = 0; i < EnemiesToDammadge.Length; i++)
        {
            if (EnemiesToDammadge[i].transform.tag == "Player")
            {
                EnemiesToDammadge[i].GetComponent<PlayerHealth_multiplayer>().takeDamage(50);
            }
        }
        ok = false;
        bh.SetInvincible(false);
        StartCoroutine(wait(_time));
        
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(AttackPos.position, AttackRange);
    }

    private IEnumerator wait(float time)
    {
        yield return new WaitForSeconds(time);
        ok = true;
    }

    private IEnumerator waitforaattack(float time)
    {
        yield return new WaitForSeconds(time);
    }
}
