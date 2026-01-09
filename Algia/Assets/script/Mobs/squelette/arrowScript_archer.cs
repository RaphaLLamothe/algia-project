using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class arrowScript_archer : MonoBehaviour
{
    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        follow();
    }
    private void follow()
    {
        Vector2 dir = rb.velocity;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.transform.tag == "Player")
        {
            collision.transform.GetComponent<PlayerHealth_multiplayer>().takeDamage(20);
            GetComponent<Rigidbody2D>().velocity = Vector2.zero;
            

        }
        else
        {
            GetComponent<Rigidbody2D>().velocity = Vector2.zero;
            GetComponent<Rigidbody2D>().isKinematic = true;
            GetComponent<BoxCollider2D>().isTrigger = true;
            StartCoroutine(arrow_wait());

        }
    }

    private IEnumerator arrow_wait()
    {
        yield return new WaitForSeconds(5);
        Destroy(gameObject);
    }

}
