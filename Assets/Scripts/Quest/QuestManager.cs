using System;
using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public List<Quest> activeQuests;
    public List<Quest> finishedQuests;

    public static event Action<Quest> OnQuestCompleted; 
    public static event Action<Quest> OnQuestAdded; 

    public static QuestManager Instance;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void AddQuest(Quest aQuest)
    {
        activeQuests.Add(aQuest);
        OnQuestAdded?.Invoke(aQuest);
    }

    public void RemoveQuest(Quest aQuest)
    {
        activeQuests.Remove(aQuest);
    }

    public bool TryTurnIn(Quest aQuest)
    {
        bool has = true;

        foreach (Item item in aQuest.requireItems)
        {
            if (!Inventory.Instance.HasItem(item))
                has = false;
        }

        if (has)
        {
            CompleteQuest(aQuest);
        }

        return has;
    }

    public void CompleteQuest(Quest aQuest)
    {
        activeQuests.Remove(aQuest);
        finishedQuests.Add(aQuest);
        OnQuestCompleted?.Invoke(aQuest);
    }
}
