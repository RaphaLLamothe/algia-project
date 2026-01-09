using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.SceneManagement;

public class SpawnPlayers : MonoBehaviour
{
    public GameObject player;
    private GameObject pl;
    public float minX;
    public float minY;
    public float maxX;
    public float maxY;

    private void Start()
    {
        if (pl == null)
        {
            pl = PhotonNetwork.Instantiate(player.name, new Vector2(0, 0), Quaternion.identity);
            PhotonNetwork.LoadLevel("Map base");
        }
        else
        {
            Destroy(pl);
        }
        
    }
}
