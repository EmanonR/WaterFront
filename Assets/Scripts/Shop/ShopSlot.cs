using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.EventSystems.EventTrigger;

public class ShopSlot : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] TMP_Text costText;
    [SerializeField] TMP_Text amountText;

    ShopItem myItem;

    public void SetUpSlot(ShopItem item)
    {
        if (item == null) 
            return;

        myItem = item;

        icon.sprite = item.item.sprite;
        costText.text = item.price.ToString();

        if (item.unlimited)
            amountText.text = "∞";
        else
            amountText.text = item.count.ToString();
    }

    public void BuyItem()
    {
        ShopRunner.Instance.TryBuy(myItem);
    }
}
