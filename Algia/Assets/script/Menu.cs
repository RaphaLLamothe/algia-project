using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public bool ok;
    public void OnClickSolo()
    {
        ok = true;
        SceneManager.LoadScene("Loading_multiplayer");
    }

    public void OnClickMulti()
    {
        ok = false;
        SceneManager.LoadScene("Loading_multiplayer");
    }

    public void OnQuit()
    {
        Application.Quit();
    }

}
