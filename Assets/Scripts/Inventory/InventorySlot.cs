using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    public Image spriteImage;
    [SerializeField] Button deleteButton;
    [SerializeField] TMP_Text amountText;

    InventoryItem myItem;

    private void Awake()
    {
        if (deleteButton != null)
            deleteButton.onClick.AddListener(RemoveItem);
    }

    private void OnEnable() => UpdateUI();

    public void RemoveItem()
    {
        Inventory.Instance.RemoveItem(myItem);
        myItem = null;
        UpdateUI();
    }

    public void SetItem(InventoryItem newItem)
    {
        myItem = newItem;
        UpdateUI();
    }

    public void UpdateUI()
    {
        if (myItem == null)
        {
            spriteImage.gameObject.SetActive(false);
            if (deleteButton != null)
                deleteButton.gameObject.SetActive(false);
            amountText.text = "";
            return;
        }

        if (deleteButton != null)
            deleteButton.gameObject.SetActive(true);
        spriteImage.gameObject.SetActive(true);
        spriteImage.sprite = myItem.item.sprite;

        if (myItem.count > 1)
            amountText.text = myItem.count.ToString();
        else
            amountText.text = "";
    }
}
