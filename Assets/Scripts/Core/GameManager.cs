using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameState gameState;

    public static event Action OnStateChanged;

    public enum GameState
    {
        FreeRoam, 
        Fishing, 
        Dialogue, 
        Menu, 
        Ended
    }

    public static GameManager Instance;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Update()
    {
        if (DialogueManager.inDialogue)
        {
            if (InputManager.Instance.dialogueAdvanceKey.WasPressedThisFrame())
            {
                DialogueManager.AdvanceDialogue();
            }
        }
    }

    public void SetState(GameState newState)
    {
        gameState = newState;
    }

    public void DestroyMe()
    {
        Destroy(gameObject);
    }

    public void ResetStats()
    {
        PlayerStats.Reset();
    }
}
