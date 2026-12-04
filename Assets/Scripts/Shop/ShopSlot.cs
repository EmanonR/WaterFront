using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopSlot : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] TMP_Text costText;
    [SerializeField] TMP_Text amountText;

    public void SetUpSlot(ShopItem item)
    {
        icon.sprite = item.item.sprite;
        costText.text = item.price.ToString();

        if (item.unlimited)
            amountText.text = "∞";
        else
            amountText.text = item.count.ToString();
    }
}
