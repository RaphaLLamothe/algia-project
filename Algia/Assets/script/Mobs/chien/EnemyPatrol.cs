using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{

    public Transform[] tab;
    private int dest = 0;
    public int Speed;
    private Transform target;
    public SpriteRenderer rd;
    public PlayerHealth_multiplayer ph;
    public int damage;
    public bool Combat1 = true;
    public bool Combat2;
    public Rigidbody2D rb;
    public bool ok_saut;
    private Vector3 velocity = Vector3.zero;
    private void Start()
    {
        rd.flipX = !rd.flipX;
        target = tab[0];
        ok_saut = true;
    }
    void Update()
    {
        if (Combat1)
        {
            if (dest == 0)
            {
                rd.flipX = false;
            }
            else
            {
                rd.flipX = true;
            }

            Vector3 dir = target.position - transform.position;
            rb.velocity = Vector3.SmoothDamp(rb.velocity, Speed * dir.normalized, ref velocity, .05f);
            transform.Translate(Speed * dir.normalized * Time.deltaTime, Space.World);

            if (Vector3.Distance(target.position, transform.position) < 0.3f)
            {
                dest = (dest + 1) % tab.Length;
                target = tab[dest];
                rd.flipX = !rd.flipX;
            }
        }

        if (Combat2)
        {
            Vector3 dir = ph.transform.position - transform.position;
            if (Vector3.Distance(transform.position, tab[0].position) > 0.3f && Vector3.Distance(transform.position, tab[1].position) > 0.3f)
            {     
                if (ok_saut)
                {
                    rb.AddForce(new Vector2(0,200));
                    ok_saut = false;
                    StartCoroutine(wait());
                }

                if(dir.x < 0.3f)
                {
                    transform.Translate(Speed*1.5f * new Vector3(-1, 0, 0) * Time.deltaTime, Space.World);
                }
                else if (dir.x > 0.3f)
                {
                    transform.Translate(Speed*1.5f * new Vector3(1, 0, 0) * Time.deltaTime, Space.World);
                }
                if (ph.transform.position.x < transform.position.x)
                {
                    rd.flipX = false;
                }
                else
                {
                    rd.flipX = true;
                }
            }
            
        }
    }

    private IEnumerator wait()
    {
        yield return new WaitForSeconds(3);
        ok_saut = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            ph.takeDamage(damage);
        }
    }
}
