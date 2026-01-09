using UnityEngine;
using UnityEngine.EventSystems;

public class Hover_Inventory : MonoBehaviour, IPointerEnterHandler , IPointerExitHandler
{
    public arrowshooting arrow;
    public Spear_Attack spear;

    
    public void OnPointerEnter(PointerEventData eventData)
    {
        arrow.invent = false;
        spear.invent = false;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        arrow.invent = true;
        spear.invent = true;
    }
}
