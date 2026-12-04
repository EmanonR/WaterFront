using TMPro;
using UnityEngine;

public class ShopUI : MonoBehaviour
{
    [SerializeField] GameObject ShopUIPanel;
    [SerializeField] GameObject productsParent;
    [SerializeField] GameObject productsPrefab;
    [SerializeField] TMP_Text shopName;
    [SerializeField] TMP_Text moneyText;

    private void Awake()
    {
        ShopUIPanel.SetActive(false);
    }
}
