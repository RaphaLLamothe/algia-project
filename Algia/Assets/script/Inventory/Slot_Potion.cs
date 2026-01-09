using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
public class Slot_Potion : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        if (number > 0)
        {
            Use_Potion();
        }
    }

    public int number;

    public TMP_Text Number;

    public PlayerHealth_multiplayer healthPlayer;


    void Start()
    {
        number = 2;
    }

    private void Use_Potion()
    {
        number -= 1;
        healthPlayer.currentHealth += 25;
    }

    public void Add_Potion()
    {
        number += 1;
    }

    private void Update()
    {
        Number.text = number.ToString();
    }
}
