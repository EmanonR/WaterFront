using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    [Header("Basics")]
    public InputAction interactKey;
    public InputAction cancelKey;
    public InputAction dialogueAdvanceKey;

    [Header("Fishing")]
    public InputAction castKey;
    public InputAction fishPullKey;
    public InputAction fishResistKey;
    public InputAction fishReleaseKey;

    [Header("Menuing")]
    public InputAction questMenuKey;
    public InputAction inventoryKey;
    public InputAction mapKey;

    public static InputManager Instance;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        castKey.Enable();
        inventoryKey.Enable();
        mapKey.Enable();
        interactKey.Enable();
        cancelKey.Enable();
        fishPullKey.Enable();
        fishResistKey.Enable();
        fishReleaseKey.Enable();
        dialogueAdvanceKey.Enable();
        questMenuKey.Enable();
    }

    private void OnDestroy()
    {
        castKey.Disable();
        inventoryKey.Disable();
        mapKey.Disable();
        interactKey.Disable();
        cancelKey.Disable();
        fishPullKey.Disable();
        fishResistKey.Disable();
        fishReleaseKey.Disable();
        dialogueAdvanceKey.Disable();
        questMenuKey.Disable();
    }
}
