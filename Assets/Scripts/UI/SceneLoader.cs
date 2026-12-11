using UnityEngine;

public class SceneLoader : MonoBehaviour
{
    public void LoadScene(int i)
    {
        LoadingScreen.Instance.LoadScene(i);

        if (GameManager.Instance != null)
            GameManager.Instance.DestroyMe();
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
