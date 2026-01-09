using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombiePatrol : MonoBehaviour
{
    public bool combat1;
    public bool combat2;
    public Transform A;
    public Transform B;
    private Transform target;
    public Transform player;
    public float Speed;
    public SpriteRenderer rd;

    void Start()
    {
        target = A;
        combat1 = true;
    }
    void Update()
    {
        if (combat1)
        { 
            

            if (target == A)
            {
                rd.flipX = true;
            }
            else
            {
                rd.flipX = false;
            }

            Vector3 dir = target.position - transform.position ;
            transform.Translate(Speed * dir.normalized * Time.deltaTime, Space.World);

            if (Vector3.Distance(target.position, transform.position) < 0.3f)
            {
                if (target == A)
                {
                    target = B;
                }
                else
                {
                    target = A;
                }
            }

        }
        else
        {
            Vector3 dir = player.position - transform.position  ;
            if (Vector3.Distance(transform.position, A.position) > 0.3f && Vector3.Distance(transform.position, B.position) > 0.3f)
            {
                if (dir.x < 0.3f)
                {
                    transform.Translate(Speed * new Vector3(-1, 0, 0) * Time.deltaTime, Space.World);
                }
                else if (dir.x > 0.3f)
                {
                    transform.Translate(Speed * new Vector3(1, 0, 0) * Time.deltaTime, Space.World);
                }
                if (player.position.x < transform.position.x)
                {
                    rd.flipX = true;
                }
                else
                {
                    rd.flipX = false;
                }
            } 
        }
    }
}
