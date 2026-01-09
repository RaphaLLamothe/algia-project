using UnityEngine;
using UnityEngine.SceneManagement;

public class bossTP : MonoBehaviour
{
    private bool IsIn;
    public string Scene;

    private void Update()
    {
        if (IsIn && Input.GetKeyDown(KeyCode.F))
        {
            SceneManager.LoadScene(Scene);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "Player")
        {
            IsIn = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.transform.tag == "Player")
        {
            IsIn = false;
        }
    }
}
