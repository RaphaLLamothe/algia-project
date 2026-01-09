using UnityEngine;
using UnityEngine.EventSystems;

public class CloseInv : MonoBehaviour, IPointerClickHandler
{
    public arrowshooting arrow;
    public Spear_Attack spear;
    public GameObject inv;
    private OpenInv open;
    public void OnPointerClick(PointerEventData eventData)
    {
        if (open.isopen() == true)
        {
            open.close(false);
        }
        arrow.invent = true;
        spear.invent = true;
    }


    private void Start()
    {
        open = GameObject.Find("Bag").GetComponent<OpenInv>();
    }
}
