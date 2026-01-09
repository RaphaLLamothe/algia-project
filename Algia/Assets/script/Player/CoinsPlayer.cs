using TMPro;
using UnityEngine;

public class CoinsPlayer : MonoBehaviour
{
    public int number_coins;
    public TMP_Text Inventory;
    public TMP_Text Shop;

    private void Start()
    {
        number_coins = 100;
    }

    public void AddCoins(int coins)
    {
        number_coins += coins;
    }

    public void RemoveCoins(int coins)
    {
        number_coins -= coins;    
    }

    private void Update()
    {
        Inventory.text = number_coins.ToString();
        Shop.text = number_coins.ToString();
    }
}
