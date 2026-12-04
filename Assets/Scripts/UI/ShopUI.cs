using System.Collections.Generic;
using TMPro;
using UnityEngine;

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

        ShopRunner.OnShopOpened += ShopShop;
        ShopRunner.OnShopClosed += HideShop;
        PlayerStats.OnMoneyChanged += UpdateMoneyUI;
    }

    private void OnDestroy()
    {
        ShopRunner.OnShopOpened -= ShopShop;
        ShopRunner.OnShopClosed -= HideShop;
        PlayerStats.OnMoneyChanged -= UpdateMoneyUI;
    }


    void UpdateMoneyUI(int amount)
    {
        moneyText.text = "Cash: " + amount.ToString();
    }

    void ShopShop(ShopContainer container, List<ShopItem> items)
    {
        shopName.text = container.shopName;
        UpdateMoneyUI(PlayerStats.money);

        BuildUI(container, items);
    }

    void HideShop() => ClearUI();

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
