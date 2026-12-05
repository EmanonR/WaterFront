using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopSellSlot : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] TMP_Text valueText;

    InventoryItem myItem;

    public void SetUpSlot(InventoryItem item)
    {
        myItem = item;
        icon.sprite = item.item.sprite;
        valueText.text = item.GetValue().ToString();
    }

    public void Sell()
    {
        ShopRunner.Instance.Sell(myItem);
    }
}