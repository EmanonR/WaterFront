using System.Collections.Generic;
using UnityEngine;

public class AreaInfo : MonoBehaviour
{
    public string AreaName { get; private set; }

    public List<Fish> fishInArea = new();
    public static AreaInfo CurrentAreaInfo;

    [SerializeField] GameObject areaCanvas;

    private void Awake()
    {
        CurrentAreaInfo = this;
        FishFight.OnFightStart += HideArea;
        FishFight.OnFightEnd += ShowArea;
    }

    private void OnDestroy()
    {
        FishFight.OnFightStart -= HideArea;
        FishFight.OnFightEnd -= ShowArea;
    }

    void HideArea() => areaCanvas.SetActive(false);
    void ShowArea(FishFightResult result) => areaCanvas.SetActive(true);
}
