using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestEntry : MonoBehaviour
{
    Quest myQuest;

    [SerializeField] TMP_Text questText;
    [SerializeField] Image questIcon;
    [SerializeField] GameObject trackedGraphic;

    public void UpdateUI(bool tracked)
    {
        if (myQuest == null)
            return;

        questText.text = myQuest.displayName;
        questIcon.sprite = myQuest.icon;
        trackedGraphic.SetActive(tracked);
    }

    public void UpdateQuest(Quest aQuest)
    {
        myQuest = aQuest;
    }
}
