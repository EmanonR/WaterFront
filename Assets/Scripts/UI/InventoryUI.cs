using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public GameObject inventoryObject;
    public GameObject inventorySlotPrefab;
    public bool on;
    public Transform gridParent;
    public List<GameObject> inventorySlots;
    public InventorySlot baitSlotUI;

    private void Awake()
    {
        inventoryObject.SetActive(false);

        ClearUI();

        Inventory.OnBaitChanged += BuildUI;
    }

    private void OnDestroy()
    {
        Inventory.OnBaitChanged -= BuildUI;
    }

    private void Update()
    {
        if (InputManager.Instance.inventoryKey.WasPressedThisFrame() && (GameManager.Instance.gameState == GameState.FreeRoam || on))
        {
            on = !on;

            if (on)
                EnableUI();
            else
                DisableUI();
        }
    }

    void EnableUI()
    {
        inventoryObject.SetActive(true);
            GameManager.Instance.SetState(GameState.Menu);

        BuildUI();
    }

    void BuildUI()
    {
        if (!on) return;

        ClearUI();

        for (int i = 0; i < Inventory.Instance.inventoryLimit; i++)
        {
            InventoryItem item = null;
            if (i < Inventory.Instance.items.Count)
                item = Inventory.Instance.items[i];

            GameObject slot = Instantiate(inventorySlotPrefab, gridParent);

            InventorySlot inSlot = slot.GetComponent<InventorySlot>();
            inSlot.SetItem(item);

            if (item != null && item.item is Bait)
                inSlot.spriteImage.GetComponent<Button>().onClick.AddListener(() => Inventory.Instance.EquipBait(item));

            inventorySlots.Add(slot);
        }

        baitSlotUI.SetItem(Inventory.Instance.baitSlot);
    }

    void DisableUI()
    {
        GameManager.Instance.SetState(GameState.FreeRoam);
        inventoryObject.SetActive(false);

        ClearUI();
    }

    void ClearUI()
    {
        foreach (var slot in inventorySlots)
            Destroy(slot);

        inventorySlots.Clear();
    }
}