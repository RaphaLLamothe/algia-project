using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class cheatcode_multiplayer : MonoBehaviour
{

    private MovePlayer_multiplayer mp;
    private void Start()
    {
        mp = GameObject.Find("Player").GetComponent<MovePlayer_multiplayer>();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.N))
        {
            SceneManager.LoadScene("Cerbere");
        }
    }
}
