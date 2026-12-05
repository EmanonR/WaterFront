using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ShopUI : MonoBehaviour
{
    [SerializeField] GameObject ShopUIPanel;
    [SerializeField] GameObject productsParent;
    [SerializeField] GameObject productsPrefab;
    [SerializeField] GameObject sellPrefab;
    [SerializeField] TMP_Text shopName;
    [SerializeField] TMP_Text moneyText;

    public List<GameObject> UIItems = new();

    bool inBuy = true;
    List<ShopItem> currentStock;

    private void Awake()
    {
        ShopUIPanel.SetActive(false);

        ShopRunner.OnShopOpened += ShowShop;
        ShopRunner.OnShopClosed += HideShop;
        ShopRunner.OnShopChanged += Refresh;
        PlayerStats.OnMoneyChanged += UpdateMoneyUI;
    }

    private void OnDestroy()
    {
        ShopRunner.OnShopOpened -= ShowShop;
        ShopRunner.OnShopClosed -= HideShop;
        ShopRunner.OnShopChanged -= Refresh;
        PlayerStats.OnMoneyChanged -= UpdateMoneyUI;
    }


    void UpdateMoneyUI(int amount)
    {
        moneyText.text = "Cash: " + amount.ToString();
    }

    void ShowShop(ShopContainer container, List<ShopItem> items)
    {
        currentStock = items;
        ShopUIPanel.SetActive(true);
        shopName.text = container.shopName;
        UpdateMoneyUI(PlayerStats.money);

        ShowBuy();
    }

    void HideShop()
    {
        ShopUIPanel.SetActive(false);
        ClearUI();
    }

    void Refresh()
    {
        if (inBuy) BuildBuyUI();
        else BuildSellUI();
    }

    void BuildBuyUI()
    {
        ClearUI();

        foreach (ShopItem item in currentStock)
        {
            GameObject obj = Instantiate(productsPrefab, productsParent.transform);
            obj.GetComponent<ShopSlot>().SetUpSlot(item);
            UIItems.Add(obj);
        }
    }

    void BuildSellUI()
    {
        ClearUI();

        foreach (InventoryItem item in Inventory.Instance.items)
        {
            if (item.item is not Fish)
                continue;

            GameObject obj = Instantiate(sellPrefab, productsParent.transform);
            obj.GetComponent<ShopSellSlot>().SetUpSlot(item);
            UIItems.Add(obj);
        }
    }

    void ClearUI()
    {
        foreach (var item in UIItems)
            Destroy(item);

        UIItems.Clear();
    }

    public void ShowBuy()
    {
        inBuy = true;
        BuildBuyUI();
    }

    public void ShowSell()
    {
        inBuy = false;
        BuildSellUI();
    }
}
