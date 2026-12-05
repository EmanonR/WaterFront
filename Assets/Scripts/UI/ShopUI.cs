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

    bool inBuy;

    private void Awake()
    {
        ShopUIPanel.SetActive(false);

        ShopRunner.OnShopOpened += ShowShop;
        ShopRunner.OnShopClosed += HideShop;
        ShopRunner.OnItemBought += BuildUI;
        PlayerStats.OnMoneyChanged += UpdateMoneyUI;
    }

    private void OnDestroy()
    {
        ShopRunner.OnShopOpened -= ShowShop;
        ShopRunner.OnShopClosed -= HideShop;
        ShopRunner.OnItemBought -= BuildUI;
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

        BuildUI(items);
    }

    void HideShop()
    {
        ShopUIPanel.SetActive(false);

        ClearUI();
    }

    void BuildUI(List<ShopItem> items)
    {
        ClearUI();

        foreach (ShopItem item in items)
        {
            //Do and create
            GameObject obj = Instantiate(inBuy ? productsPrefab : sellPrefab, productsParent.transform);

            obj.GetComponent<ShopSlot>().SetUpSlot(item);

            //Add at end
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
        ClearUI();
    }

    public void ShowSell()
    {
        inBuy = false;
        ClearUI();
    }
}
