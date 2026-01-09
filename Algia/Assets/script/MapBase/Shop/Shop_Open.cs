using UnityEngine;

public class Shop_Open : MonoBehaviour
{
    private bool opened;
    public GameObject healt;
    public GameObject inve;
    public GameObject bag;
    public OpenInv bagOPEN;

    void Start()
    {
        opened = true;
    }

    public void Opened()
    {
        if (opened == false)
        {
            opened = true;
            gameObject.SetActive(true);
            if (bagOPEN.isopen())
            {
                bagOPEN.close(false);
            }
            bag.SetActive(false);
            healt.SetActive(false); 

        }
        else
        {
            opened = false;
            gameObject.SetActive(false);
            bag.SetActive(true);
            healt.SetActive(true);  
        }
    }

    public bool IsOpen()
    {
        return opened;
    }

    public void SetOpen(bool parameter)
    {
        opened = parameter;
    }
}