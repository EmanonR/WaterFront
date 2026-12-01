using TMPro;
using UnityEngine;

public class QuestUI : MonoBehaviour
{
    public TMP_Text questText;
    public TMP_Text questSubtext;

    public GameObject questTrackingMenu;

    bool menuOpen;

    private void Awake()
    {
        QuestManager.OnQuestTracked += UpdateText;
        UpdateText(null);
        questTrackingMenu.SetActive(false);
    }

    private void OnDestroy()
    {
        QuestManager.OnQuestTracked -= UpdateText;
    }

    private void Update()
    {
        if (InputManager.Instance.questMenuKey.WasPressedThisFrame())
            ToggleMenu();
    }

    void ToggleMenu()
    {
        menuOpen = !menuOpen;
        questTrackingMenu.SetActive(menuOpen);
    }

    void UpdateText(Quest aQuest)
    {
        if (aQuest != null)
        {

            if (questText != null)
                questText.text = aQuest.displayName;

            if (questSubtext != null)
                questSubtext.text = aQuest.description;
        }
        else
        {
            if (questText != null)
                questText.text = "";

            if (questSubtext != null)
                questSubtext.text = "";
        }
    }
}
