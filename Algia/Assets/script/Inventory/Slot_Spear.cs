using UnityEngine;
using UnityEngine.EventSystems;
public class Slot_Spear : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        Use_Slot();
    }

    public weapons weap;
    private void Use_Slot()
    {
        weap.Bow(false);
        weap.Spear(true);
        weap.Sword(false);
    }
}
