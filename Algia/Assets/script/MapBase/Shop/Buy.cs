using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.EventSystems;


public class Buy : MonoBehaviour, IPointerClickHandler
{

    public GameObject player;
    public TMP_Text syntaxe;
    private string basique;
    private string nomoney;
    private CoinsPlayer coins;
    public Slot_Potion count;
    public void OnPointerClick(PointerEventData eventData)
    {
        if (coins.number_coins < 50)
        {
            syntaxe.text = nomoney;
            StartCoroutine(WaitForBuy(2));
        }
        else
        {
            coins.RemoveCoins(50);
            count.Add_Potion();
        }
    }
    private void Start()
    {
        basique = "Tu veux acheter une potion ?\r\nCa coute 50 piéces d'or.";
        nomoney = "Tu n'as pas assez d'argent";
        coins = player.GetComponent<CoinsPlayer>();
        syntaxe.text = basique;
    }

    private IEnumerator WaitForBuy(float time)
    {
        yield return new WaitForSeconds(time);
        syntaxe.text = basique;
    }
}
