using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class laodHub : MonoBehaviour
{
    private Animator fade;
    void Start()
    {
        SceneManager.LoadScene("Map base");

    }
}
