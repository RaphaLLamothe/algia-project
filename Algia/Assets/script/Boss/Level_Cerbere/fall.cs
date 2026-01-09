using UnityEngine;

public class fall : MonoBehaviour
{
    public float Speed;
    private Rigidbody2D rb;
    private bossHealth_multiplayer bh;
    private int rd; 
    private void Start()
    {
        bh = GameObject.Find("Boss").GetComponent<bossHealth_multiplayer>();
        rb = GetComponent<Rigidbody2D>();
        rd = Random.Range(1, 10);
    }
    void Update()
    {
        if (bh.Health < 100)
        {  
            Speed = 12;
        }
        else if (bh.Health < 500)
        {
            Speed = 6;
        }
        else
        {
            Speed = 1;
        }
        rb.velocity = -transform.up * (Speed + rd);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "Player")
        {
            collision.GetComponent<PlayerHealth_multiplayer>().takeDamage(50);
        }
        else if (collision.transform.tag == "Lava")
        {
            Destroy(gameObject);
        }
    }

}
