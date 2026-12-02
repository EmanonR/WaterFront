using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class AlphaHitScript : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)]
    float threshold = 0.1f;

    private void Awake()
    {
        GetComponent<Image>().alphaHitTestMinimumThreshold = threshold;
    }
}
