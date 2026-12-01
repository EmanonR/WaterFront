using UnityEngine;

public class GameManager : MonoBehaviour
{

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

    public void DestroyMe()
    {
        Destroy(gameObject);
    }

    public void ResetStats()
    {
        PlayerStats.Reset();
    }
}
