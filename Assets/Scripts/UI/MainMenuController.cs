using UnityEngine;

public class MainMenuController : SceneLoader
{
    [SerializeField] Animator menuAnimator;

    public void SettingsToggle(int i)
    {
        float time = menuAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime;
        time = Mathf.Clamp01(time);
        menuAnimator.Play("MainMenuToggle", 0, time);
        menuAnimator.SetFloat("MainMenuMultiplier", i);
    }
}
