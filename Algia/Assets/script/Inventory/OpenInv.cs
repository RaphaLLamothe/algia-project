using UnityEngine;
using UnityEngine.EventSystems;

public class OpenInv : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        if (opened == false)
        {
            opened = true;
            inv.SetActive(true);
        }
    }

    public GameObject inv;
    private bool opened;


    void Start()
    {
        opened = false;
        inv.SetActive(false);
    }

    public bool isopen()
    {
        return opened;
    }

    public void close(bool parametre)
    {
        opened = parametre;
        inv.SetActive(false);   
    }
}

