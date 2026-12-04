using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(FishFight))]
public class FishingController : MonoBehaviour
{
    public FishingState fishingState;
    public FishFight fight;

    public enum FishingState
    {
        Idle,
        Waiting,
        StartFight,
        InFight
    }

    float timer;

    private void Awake()
    {
        fight = GetComponent<FishFight>(); 
        FishFight.OnFightEnd += EndFishing;
    }

    private void OnDestroy()
    {
        FishFight.OnFightEnd -= EndFishing;
    }

    private void Update()
    {
        switch (fishingState)
        {
            case FishingState.Idle:
                break;
            case FishingState.Waiting:
                Waiting();
                break;
            case FishingState.StartFight:
                Fish chosen = AreaInfo.CurrentAreaInfo.fishInArea[UnityEngine.Random.Range(0, AreaInfo.CurrentAreaInfo.fishInArea.Count)];
                List<Fish> candidates = new();

                foreach (Fish fish in AreaInfo.CurrentAreaInfo.fishInArea)
                {
                    if (fish.baits.Contains(Inventory.Instance.GetBait()))
                    {
                        candidates.Add(fish);
                    }
                }

                fight.StartFight(chosen);
                fishingState = FishingState.InFight;
                break;
            case FishingState.InFight:
                break;
            default:
                break;
        }
    }

    void Waiting()
    {
        if (InputManager.Instance.cancelKey.WasPressedThisFrame())
        {
            print("Cancel fishing");
            CancelFishing();
            return;
        }

        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            timer = 1f;
            fishingState = FishingState.StartFight;
            print("Fish on hook!");
        }
    }


    public void StartFishing()
    {
        if (fishingState != FishingState.Idle) 
            return;

        if (GameManager.Instance.gameState != GameState.FreeRoam)
            return;

        GameManager.Instance.SetState(GameState.Fishing);

        print("Cast line!");
        timer = UnityEngine.Random.Range(1f, 2f);
        fishingState = FishingState.Waiting;
    }

    public void CancelFishing()
    {
        GameManager.Instance.SetState(GameState.FreeRoam);

        print("Ending fish");
        fishingState = FishingState.Idle;
    }

    public void EndFishing(FishFightResult result) => CancelFishing();

    FishSize RollSize()
    {
        return (FishSize)UnityEngine.Random.Range(0, System.Enum.GetValues(typeof(FishSize)).Length);
    }

    void PickFish()
    {
        Item caughtFish = AreaInfo.CurrentAreaInfo.fishInArea[(int)UnityEngine.Random.Range(0, AreaInfo.CurrentAreaInfo.fishInArea.Count)];
        Inventory.Instance.AddItem(new InventoryItem(caughtFish, RollSize()));
    }
}
