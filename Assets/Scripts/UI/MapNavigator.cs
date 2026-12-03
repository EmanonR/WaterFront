using UnityEngine;
using UnityEngine.SceneManagement;

public class MapNavigator : MonoBehaviour
{
    [SerializeField] GameObject mapPanel;

    bool open;

    private void Awake()
    {
        open = false;
        mapPanel.SetActive(false);
    }

    private void Update()
    {
        if (open) return;

        if (InputManager.Instance.mapKey.WasPressedThisFrame() && GameManager.Instance.gameState == GameState.FreeRoam)
            ToggleMap(true);
    }

    public void ToggleMap(bool toggle)
    {
        if (toggle)
            GameManager.Instance.SetState(GameState.Menu);
        else
            GameManager.Instance.SetState(GameState.FreeRoam);

        open = toggle;
        mapPanel.SetActive(toggle);
    }

    public void LoadScene(int i)
    {
        SceneManager.LoadScene(i);
        ToggleMap(false);
    }
}
