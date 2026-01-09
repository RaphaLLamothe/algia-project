
using Photon.Pun;
using UnityEngine.SceneManagement;
using UnityEngine;
using System.Security.Cryptography;

public class ConnectToServer : MonoBehaviourPunCallbacks
{

    private bool oke;
    void Start()
    {
        oke = GameObject.Find("SoloOrMulti").GetComponent<Menu>().ok;
        PhotonNetwork.ConnectUsingSettings();
    }
    public override void OnConnectedToMaster()
    {
        PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        if (oke)
        {
            PhotonNetwork.CreateRoom(GenerateAPIKey());
        }
        else
        {
            SceneManager.LoadScene("Lobby_multiplayer");
        }
        Destroy(GameObject.Find("SoloOrMulti"));
        
    }

    
    public static string GenerateAPIKey()
    {
        RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();
        byte[] apiKey = new byte[32];
        rng.GetBytes(apiKey);
        string s = System.Convert.ToBase64String(apiKey);
        return s;
    }

    public override void OnJoinedRoom()
    {
        PhotonNetwork.LoadLevel("FirstSceneToLoadBeforeStartingTheGame");
    }
}
