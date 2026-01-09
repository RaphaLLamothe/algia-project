using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Hades_AOE_Arrow : MonoBehaviour
{
    public float Speed;
    public GameObject destination;

    private void Start()
    {
        Speed = 800;
    }

    private void Update()
    {
        Vector3 dir = destination.transform.position - transform.position;
        transform.Translate(Speed * dir.normalized * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "Player")
        {
            collision.GetComponent<PlayerHealth_multiplayer>().takeDamage(50);
        }
        Destroy(gameObject);
    }
}
