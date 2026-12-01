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

    public bool CanTurnIn(Quest aQuest)
    {
        if (!activeQuests.Contains(aQuest)) 
            return false;

        foreach (var item in aQuest.requireItems)
        {
            int counter = 0;
            foreach (var item2 in aQuest.requireItems)
            {
                if (item2 == item)
                    counter++;
            }

            int inBag = Inventory.Instance.GetAmount(item).Count;

            if (inBag < counter)
                return false;
        }

        return true;
    }

    public bool TryTurnIn(Quest aQuest)
    {
        bool can = CanTurnIn(aQuest);

        if (can)
        {
            foreach (var item in aQuest.requireItems)
            {
                Inventory.Instance.TryRemoveItem(item);
            }
            CompleteQuest(aQuest);
        }

        return can;
    }

    public void CompleteQuest(Quest aQuest)
    {
        activeQuests.Remove(aQuest);
        finishedQuests.Add(aQuest);
        OnQuestCompleted?.Invoke(aQuest);
    }
}
