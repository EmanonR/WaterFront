using System;
using System.Collections.Generic;
using UnityEngine;

public class ShopRunner : MonoBehaviour
{
    public static bool inShop;

    public static event Action OnShopOpened;
    public static event Action OnShopClosed;
    public static ShopRunner Instance;


    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void OpenShop(ShopContainer shop)
    {
        inShop = true;
        OnShopOpened?.Invoke();
    }

    public void CloseShop()
    {
        inShop = false;
        OnShopClosed?.Invoke();
    }
}
