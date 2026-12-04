using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static UnityEditor.Progress;

public class ShopUI : MonoBehaviour
{
    [SerializeField] GameObject ShopUIPanel;
    [SerializeField] GameObject productsParent;
    [SerializeField] GameObject productsPrefab;
    [SerializeField] TMP_Text shopName;
    [SerializeField] TMP_Text moneyText;

    public List<GameObject> UIItems = new();

    private void Awake()
    {
        ShopUIPanel.SetActive(false);

        ShopRunner.OnShopOpened += ShowShop;
        ShopRunner.OnShopClosed += HideShop;
        PlayerStats.OnMoneyChanged += UpdateMoneyUI;
    }

    private void OnDestroy()
    {
        ShopRunner.OnShopOpened -= ShowShop;
        ShopRunner.OnShopClosed -= HideShop;
        PlayerStats.OnMoneyChanged -= UpdateMoneyUI;
    }


    void UpdateMoneyUI(int amount)
    {
        moneyText.text = "Cash: " + amount.ToString();
    }

    void ShowShop(ShopContainer container, List<ShopItem> items)
    {
        ShopUIPanel.SetActive(true);
        shopName.text = container.shopName;
        UpdateMoneyUI(PlayerStats.money);

        BuildUI(container, items);
    }

    void HideShop()
    {
        ShopUIPanel.SetActive(false);

        ClearUI();
    }

    void BuildUI(ShopContainer container, List<ShopItem> items)
    {
        ClearUI();
        //Do and create
        //Add at end
    }

    void ClearUI()
    {
        foreach (var item in UIItems)
        {
            Destroy(item);
        }

        UIItems.Clear();
    }
}
