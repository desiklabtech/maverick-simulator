using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System;
using System.Linq;

[System.Serializable]
public class DropdownItemData
{
    public string Code;
    public DiagnosticProcedure procedureAsset;
    public Color BoxColor;
    public string Description;

    //tambahan untuk munculin code barengan
    [HideInInspector] public string OriginalCode;
    [HideInInspector] public List<string> SymptomSources;
    //sampai sini
}

public class CustomDropdown : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button headerButton;
    [SerializeField] private TextMeshProUGUI selectedText;
    [SerializeField] private Image arrowIcon;
    [SerializeField] private GameObject itemsPanel;
    [SerializeField] private GameObject itemPrefab;

    [Header("Header Color Display")]
    [SerializeField] private Image selectedColorBox;
    [SerializeField] public List<Image> dropdownImageColor;
    [SerializeField] private string defaultHeaderText = "Choose the OBD2 code";

    [Header("Description Panel References")]
    [SerializeField] public GameObject descriptionPanelObject;
    [SerializeField] private TextMeshProUGUI descriptionTitleText;
    [SerializeField] private TextMeshProUGUI descriptionContentText;

    public event Action<DropdownItemData> OnItemSelectedAction; //
    private bool isOpen = false;
    private Dictionary<string, GameObject> spawnedItems = new Dictionary<string, GameObject>();

    public SaveData sc_save;

    void Start()
    {
        itemsPanel.SetActive(false);
        headerButton.onClick.AddListener(ToggleDropdown);

        // Panggil fungsi ResetHeader saat mulai
        ResetHeader();

        if (descriptionPanelObject != null)
        {
            descriptionPanelObject.SetActive(false);
        }
    }
    private void Update()//
    {
        //UpdateItemColor();
    }
    // --- BARU: Fungsi untuk mereset tampilan header ---
    private void ResetHeader()
    {
        selectedText.text = defaultHeaderText;
        if (selectedColorBox != null)
        {
            selectedColorBox.enabled = false;
        }
    }

    private void ToggleDropdown()
    {
        isOpen = !isOpen;
        itemsPanel.SetActive(isOpen);
        arrowIcon.rectTransform.localRotation = Quaternion.Euler(0, 0, isOpen ? 180f : 0f);
    }

    public void PopulateDropdown(List<DropdownItemData> items)
    {
        int index = 0;
        foreach (Transform child in itemsPanel.transform)
        {
            Destroy(child.gameObject);
        }
        dropdownImageColor.Clear();//beda
        spawnedItems.Clear();

        // Reset header setiap kali dropdown diisi ulang ---
        ResetHeader();

        //Matikan panel description
        if (descriptionPanelObject != null)
        {
            descriptionPanelObject.SetActive(false);
        }

        foreach (var itemData in items)
        {
            GameObject newItem = Instantiate(itemPrefab, itemsPanel.transform);
            //spawnedItems.Add(itemData.Code, newItem);
            //tambahan untuk munculin code barengan
            spawnedItems.Add(itemData.OriginalCode, newItem);
            //sampai sini
            Image colorBox = newItem.transform.Find("ColorBox").GetComponent<Image>();
            //tambahan untuk munculin code barengan
            //colorBox.gameObject.name = itemData.Code;
            colorBox.gameObject.name = itemData.OriginalCode;
            //sampai sini
            dropdownImageColor.Add(colorBox);
            TextMeshProUGUI itemText = newItem.transform.Find("ItemText").GetComponent<TextMeshProUGUI>();
            Button itemButton = newItem.GetComponent<Button>();

            //colorBox.color = itemData.BoxColor;
            //tambahan
            if (itemData.procedureAsset != null)
            {
                if (itemData.procedureAsset.DiagnosticCompleted)
                {
                    colorBox.color = Color.green;
                    Debug.Log("INI HIJAU BENAR " + itemData.procedureAsset.DiagnosticCompleted);
                }
                else
                {
                    colorBox.color = Color.red;
                    Debug.Log("INI MERAH SALAH " + itemData.procedureAsset.DiagnosticCompleted);
                }
            }
            itemText.text = itemData.Code;
            Transform labelTransform = newItem.transform.Find("SymptomLabelText");
            if (labelTransform != null)
            {
                TextMeshProUGUI labelText = labelTransform.GetComponent<TextMeshProUGUI>();
                if (labelText != null && itemData.SymptomSources != null)
                {
                    // Gabungkan list (S1, S2) menjadi string "S1, S2"
                    string symptomLabelString = string.Join(", ", itemData.SymptomSources);
                    labelText.text = symptomLabelString;
                }
            }
            // Mengirim seluruh 'itemData' bukan hanya 'Code' ---
            itemButton.onClick.AddListener(() => OnItemSelected(itemData));

            newItem.SetActive(true);

            index++;
        }
    }

    // --- DIUBAH: Method ini sekarang menerima 'DropdownItemData' ---
    private void OnItemSelected(DropdownItemData selectedData)
    {
        // Update teks header
        selectedText.text = selectedData.Code;

        if (selectedColorBox != null)
        {
            // Update warna di header

            //tambahan
            if (selectedData.procedureAsset.DiagnosticCompleted)
            {
                selectedColorBox.color = Color.green;
            }
            else
            {
                selectedColorBox.color = Color.red;
            }
            //tambahan

            //selectedColorBox.color = selectedData.BoxColor;//mark
            // Tampilkan kotak warna di header
            selectedColorBox.enabled = true;
        }

        if (descriptionPanelObject != null)
        {
            // 1. Tampilkan panel jika sebelumnya tersembunyi
            if (!descriptionPanelObject.activeSelf)
            {
                descriptionPanelObject.SetActive(true);
            }
        }
        ShowDescriptionForCode(selectedData);
        // Tutup dropdown setelah memilih
        ToggleDropdown();
        OnItemSelectedAction?.Invoke(selectedData); //
    }
    public void UpdateItemColor(List<SymptomToCodes> symptomMappings)
    {
        foreach (var currentSymptom in symptomMappings)
        {
            bool foundMatch = false;

            // Cari image di dropdown yang cocok dengan symptomName

            // Loop semua associated code di symptom ini
            foreach (var code in currentSymptom.associatedCodes)
            {
                var targetImage = dropdownImageColor
     .Where(img => img != null) // ⬅️ hindari referensi null
     .FirstOrDefault(img => img.gameObject.name.Equals(code.Code, StringComparison.OrdinalIgnoreCase));

                // Kalau gak ketemu, lanjut ke symptom berikut
                if (targetImage == null)
                {
                    continue;
                }
                foreach (var status in sc_save.diagnostic_status)
                {
                    if (code.Code.Trim().Equals(status.error_code.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        targetImage.color = status.isComplete
                            ? Color.green
                            : Color.red;

                        foundMatch = true;
                    }
                }
                if (!foundMatch)
                {
                    targetImage.color = Color.red; // atau abu-abu kalau mau
                }
            }

            // Jika tidak ada yang cocok, kasih warna default

        }

        // Warna untuk item yang sedang dipilih
        if (SymptomController.currentProcedure != null)
        {
            selectedColorBox.color = SymptomController.currentProcedure.DiagnosticCompleted
                ? Color.green
                : Color.red;
        }
    }

    public void ShowDescriptionForCode(DropdownItemData dataToShow)
    {
        selectedText.text = dataToShow.Code;

        if (selectedColorBox != null)
        {
            if (dataToShow.procedureAsset != null)
            {
                if (dataToShow.procedureAsset.DiagnosticCompleted)
                {
                    selectedColorBox.color = Color.green;//dataToShow.procedureAsset;//buat kotak atas dropdow

                }
                else
                {
                    selectedColorBox.color = Color.red;//dataToShow.procedureAsset;//buat kotak atas dropdow
                }
                selectedColorBox.enabled = true;
            }

        }

        if (descriptionPanelObject != null)
        {
            descriptionPanelObject.SetActive(true);
        }
    }
    public void ResetDropdownState()
    {
        // 1. Sembunyikan panel item dan panel deskripsi
        itemsPanel.SetActive(false);
        if (descriptionPanelObject != null)
        {
            descriptionPanelObject.SetActive(false);
        }

        // 2. Reset tampilan header ke teks default
        ResetHeader();

        // 3. Pastikan panah menghadap ke bawah
        isOpen = false;
        arrowIcon.rectTransform.localRotation = Quaternion.Euler(0, 0, 0f);

        // 4. Hapus semua item yang mungkin masih ada di dalam daftar
        foreach (Transform child in itemsPanel.transform)
        {
            Destroy(child.gameObject);
        }
        spawnedItems.Clear();
    }
}