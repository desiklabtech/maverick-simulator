using UnityEngine;
using UnityEngine.UI;

public class SymptomButtonState : MonoBehaviour
{
    public string symptomName;
    public bool isActive;        // merah
    public bool isCompleted;     // hijau

    private Image img;

    void Awake()
    {
        img = GetComponent<Image>();
    }

    public void RefreshVisual()
    {
        if (isCompleted)
            img.color = Color.green;
        else if (isActive)
            img.color = Color.red;
        else
            img.color = Color.white;
    }
}
