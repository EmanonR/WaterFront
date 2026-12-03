using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameState gameState { get; private set; }

    public static event Action<GameState> OnStateChanged;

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
        OnStateChanged?.Invoke(gameState);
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
