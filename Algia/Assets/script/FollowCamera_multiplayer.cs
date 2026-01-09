using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowCamera_multiplayer : MonoBehaviour
{
    public float FollowSpeed;
    public Transform player;
    private Vector3 velocity = Vector3.zero;
    public Vector3 posOffset;


    private void Start()
    {
        transform.position = player.position;
    }
    void Update()
    {
        Vector3 dir = new Vector3(player.position.x, player.position.y, -10f );
        transform.position = Vector3.SmoothDamp(transform.position, dir + posOffset, ref velocity, FollowSpeed);
    }
}
