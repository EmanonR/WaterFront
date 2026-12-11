using UnityEngine;
using UnityEngine.UI;

public class CGUI : MonoBehaviour
{
    public Image cgImage;

    public static CGUI Instace;

    private void Awake()
    {
        if (Instace != null)
        {
            Destroy(this);
            return;
        }

        Instace = this;
    }

    public void Show(Sprite s)
    {
        cgImage.gameObject.SetActive(true);
        cgImage.sprite = s;
    }

    public void Hide()
    {
        cgImage.gameObject.SetActive(false);
    }
}
