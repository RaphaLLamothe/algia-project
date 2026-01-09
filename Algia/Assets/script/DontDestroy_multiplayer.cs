using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class DontDestroy_multiplayer : MonoBehaviour
{
    public bool reset;
    void Start()
    {
        reset = false;
        DontDestroyOnLoad(gameObject);
    }
    private void Update()
    {
        var scene = SceneManager.GetActiveScene().name;
        if (scene == "Menu" && gameObject.name == "EventSystem")
        {
            DestroyImmediate(gameObject);
        }
    }

}
