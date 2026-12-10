using UnityEngine;
using TMPro;
using Ebac.Core.Singleton;

public class ItemManager : Singleton<ItemManager>
{
    public int coins;

    public TMP_Text coinsCount;

    private void Start()
    {
        Reset();
    }

    private void Update()
    {
        coinsCount.text = "X " + coins.ToString();
    }

    private void Reset()
    {
        coins = 0;
    }

    public void AddCoins(int amount = 1)
    {
        coins += amount;
    }
}
