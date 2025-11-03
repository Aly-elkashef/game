using UnityEngine;
using UnityEngine.UI;

public class CoinManager : MonoBehaviour
{
    public static CoinManager instance;
    public Text coinText;
    int coins;

    void Awake()
    {
        if (instance == null) instance = this;
        else { Destroy(gameObject); return; }
        UpdateUI();
    }

    public void AddCoin(int amount = 1)
    {
        coins += amount;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (coinText) coinText.text = "Coins: " + coins;
    }
}
