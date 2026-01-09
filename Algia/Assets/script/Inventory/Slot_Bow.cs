using UnityEngine;
using UnityEngine.EventSystems;
public class Slot_Bow : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        Use_Slot();
    }

    public weapons weap;
    private void Use_Slot()
    {
        weap.Bow(true);
        weap.Spear(false);
        weap.Sword(false);
    }
}
