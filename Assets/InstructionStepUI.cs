// InstructionStepUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InstructionStepUI : MonoBehaviour
{
    [SerializeField] public Image statusBox;
    [SerializeField] public Image highlightBox;
    [SerializeField] private TextMeshProUGUI instructionText;

    public void SetData(string text, bool isCompleted)
    {
        instructionText.text = text;
        UpdateStatus(isCompleted);
    }

    public void UpdateStatus(bool isCompleted)
    {
        // Jika selesai, warna hijau. Jika belum, warna merah.
        statusBox.color = isCompleted ? Color.green : Color.red;
    }
}