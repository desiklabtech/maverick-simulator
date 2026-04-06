using UnityEngine;
using UnityEngine.UI;

public class InspectProgressUI : MonoBehaviour
{
    public GameObject parent;
    public Image fillImage;
    private void Start()
    {
        parent = this.gameObject;
        parent.SetActive(false);
    }
    public void SetProgress(float value)
    {
        fillImage.fillAmount = value;
    }
}