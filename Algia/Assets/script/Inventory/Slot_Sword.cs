using UnityEngine;
using UnityEngine.EventSystems;
public class Slot_Sword : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        Use_Slot();
    }

    public weapons weap;

    private void Use_Slot()
    {
        weap.Bow(false);
        weap.Spear(false);
        weap.Sword(true);
    }
}
