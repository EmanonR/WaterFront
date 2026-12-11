using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScreen : MonoBehaviour
{
    public CanvasGroup loadingGroup;
    public Animator animator; 
    bool loading;

    public static LoadingScreen Instance;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void LoadScene(int sceneIndex)
    {
        if (loading) return;
        StartCoroutine(LoadRoutine(sceneIndex));
    }

    IEnumerator LoadRoutine(int sceneIndex)
    {
        PlayToggle(1);

        yield return null; 

        while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
            yield return null;

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneIndex);
        while (!op.isDone)
            yield return null;

        yield return null;

        PlayToggle(-1);
    }

    void PlayToggle(float direction)
    {
        float time = animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
        time = Mathf.Clamp01(time);
        animator.Play("LoadToggle", 0, time);
        animator.SetFloat("LoadMultiplier", direction);
    }
}
