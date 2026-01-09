using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Respawn_multiplayer : MonoBehaviour
{

    public Transform SpawnPoint;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            var healthPlayer = collision.GetComponent<PlayerHealth_multiplayer>();
            healthPlayer.takeDamage(healthPlayer.maxHealth * 0.25f);
            collision.transform.position = new Vector2(SpawnPoint.position.x, SpawnPoint.position.y);
        }
    }
}
