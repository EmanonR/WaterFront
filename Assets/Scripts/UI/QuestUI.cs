using TMPro;
using UnityEngine;

public class QuestUI : MonoBehaviour
{
    public TMP_Text questText;
    public TMP_Text questSubtext;

    private void Awake()
    {
        //Subscribe to questmanager
        QuestManager.OnQuestTracked += UpdateText;
    }

    private void OnDestroy()
    {
        //Unsubscribe to questmanager
        QuestManager.OnQuestTracked -= UpdateText;
    }

    //Function should feed in a quest object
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
            questText.text = "";
            questSubtext.text = "";
        }
    }
}
