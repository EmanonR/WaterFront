using System;
using UnityEngine;
public enum GameState
{
    FreeRoam,
    Fishing,
    Dialogue,
    Menu,
    Ended
}

public class GameManager : MonoBehaviour
{
    public GameState gameState { get; private set; }

    public static event Action<GameState> OnStateChanged;

    public static GameManager Instance;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        TimeManager.OnDayEnd += OnDayEnd;
    }

    private void OnDestroy()
    {
        TimeManager.OnDayEnd -= OnDayEnd;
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

    public void OnDayEnd() => SetState(GameState.Ended);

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
