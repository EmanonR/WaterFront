using System;
using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public List<Quest> activeQuests;
    public List<Quest> finishedQuests;
    public Quest trackedQuest {  get; private set; }

    public static event Action<Quest> OnQuestCompleted; 
    public static event Action<Quest> OnQuestAdded; 
    public static event Action<Quest> OnQuestTracked; 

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

    public void TrackQuest(Quest aQuest)
    {
        if (activeQuests.Contains(aQuest))
        {
            trackedQuest = aQuest;
            OnQuestTracked?.Invoke(trackedQuest);
        }
    }

    public void AddQuest(Quest aQuest)
    {
        activeQuests.Add(aQuest);
        OnQuestAdded?.Invoke(aQuest);

        if (trackedQuest == null)
            TrackQuest(aQuest);
    }

    public void RemoveQuest(Quest aQuest)
    {
        activeQuests.Remove(aQuest);

        if (!activeQuests.Contains(trackedQuest))
        {
            if (activeQuests.Count > 0)
                TrackQuest(activeQuests[0]);
            else
            {
                trackedQuest = null;
                OnQuestTracked?.Invoke(trackedQuest);
            }
        }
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

        if (!activeQuests.Contains(trackedQuest))
        {
            if (activeQuests.Count > 0)
                TrackQuest(activeQuests[0]);
            else
            {
                trackedQuest = null;
                OnQuestTracked?.Invoke(trackedQuest);
            }
        }
    }
}
