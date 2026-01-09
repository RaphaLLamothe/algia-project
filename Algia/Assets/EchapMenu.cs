using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;

public class EchapMenu : MonoBehaviour
{

    public GameObject menu;
    public GameObject Validation;
    private bool ok_menu;
    public bool reset;

    private void Start()
    {
        string scene = SceneManager.GetActiveScene().name;
        if (scene != "Menu" && scene != "Loading_multiplayer" && scene != "Lobby_multiplayer")
        {
            menu.SetActive(false);
            Validation.SetActive(false);
        }

    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            string scene = SceneManager.GetActiveScene().name;
            if (scene == "Loading_multiplayer" || scene == "Lobby_multiplayer")
            {
                if(scene == "Lobby_multiplayer")
                {
                    PhotonNetwork.Disconnect();
                }
                SceneManager.LoadScene("Menu");
            }
            else if (scene != "Loading_multiplayer" && scene != "Lobby_multiplayer" && scene != "Menu")
            {
                if (menu.activeSelf)
                {
                    menu.SetActive(false);
                    Validation.SetActive(false);
                }
                else
                {
                    menu.SetActive(true);
                    Validation.SetActive(false);
                }
            }
        }
    }

    public void Quit()
    {
        ok_menu = false;
        Validation.SetActive(true);
    }

    public void Menu()
    {
        ok_menu = true;
        Validation.SetActive(true);
    }

    public void MenuQuitOK()
    {
        reset = true;
        if (ok_menu)
        {
            SceneManager.LoadScene("Menu");
            PhotonNetwork.Disconnect();
        }
        else
        {
            Application.Quit();
        }
    }

    public void MenuQuitNo()
    {
        menu.SetActive(false);
        Validation.SetActive(false);
    }

}
