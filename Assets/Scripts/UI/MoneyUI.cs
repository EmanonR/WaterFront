using TMPro;
using UnityEngine;

public class MoneyUI : MonoBehaviour
{
    [SerializeField] TMP_Text moneyText; 
    
    private void Awake()
    {
        PlayerStats.OnMoneyChanged += UpdateUI;
    }

    private void OnDestroy()
    {
        PlayerStats.OnMoneyChanged -= UpdateUI;
    }

    void UpdateUI(int count)
    {
        moneyText.text = "Cash: " + count.ToString();
    }
}
