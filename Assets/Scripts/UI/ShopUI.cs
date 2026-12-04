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

        ShopRunner.OnShopOpened += BuildUI;
        ShopRunner.OnShopClosed += ClearUI;
    }

    private void OnDestroy()
    {
        ShopRunner.OnShopOpened -= BuildUI;
        ShopRunner.OnShopClosed -= ClearUI;
    }


    void BuildUI(ShopContainer container, List<ShopItem> items)
    {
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
