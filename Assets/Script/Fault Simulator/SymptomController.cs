using System.Collections;
using System.Collections.Generic; // Dibutuhkan untuk menggunakan List
using System.Linq; // Dibutuhkan untuk pencarian data yang lebih mudah
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using static PrincipleManager;

// Class baru ini akan membantu kita mengelompokkan data di Inspector.
// Pastikan ini juga memiliki atribut [System.Serializable].

//tambahan
[System.Serializable]
public class SymptomToCodes
{
    [Tooltip("Nama gejala, HARUS SAMA PERSIS dengan parameter yang dikirim dari tombol.")]
    public string symptomName;
    public bool isSymptomCompleted;//tambahan
    public string symptomInformation;
    [Tooltip("Daftar kode OBD2 yang berhubungan dengan gejala ini.")]
    public List<DropdownItemData> associatedCodes;
    //tambahan
    [Header("Header Light Settings")]
    public bool[] onSymptomTrue;//true = kalau error nyala, false = mati kalo error masih ada
    public int[] indexWarningLights;
    //tambahan
}
[System.Serializable]
public struct ProcedureStatusPair
{
    public string procedureName;
    public bool isCompleted;
}

public class SymptomController : MonoBehaviour
{
    public bool isFirstLaunch = true;
    public static bool isAppJustStarted = true;
    [Header("Referensi UI")]
    [Tooltip("Drag & drop GameObject CustomDropdown Anda ke sini.")]
    [SerializeField] private CustomDropdown customDropdown;
    [SerializeField] private RectTransform dropdownListContentRect;

    [Header("Pemetaan Gejala ke Kode")]
    [Tooltip("Atur semua kemungkinan gejala dan daftar kode yang sesuai di sini.")]

    //tambahan
    public static DiagnosticProcedure currentProcedure;
    //tambahan

    [SerializeField] private List<SymptomToCodes> symptomMappings;
    [SerializeField] private Dictionary<string, bool> procedure_status;
    [SerializeField] private List<ProcedureStatusPair> procedureList = new List<ProcedureStatusPair>();
    //tambahan untuk munculin code barengan
    //private HashSet<string> selectedSymptoms = new HashSet<string>();
    public static HashSet<string> activeSymptoms = new HashSet<string>();
    private List<string> orderedActiveSymptoms = new List<string>();
    private int currentSymptomDisplayIndex = -1;
    [Header("Symptom Navigation")]
    public GameObject buttonPrevSymptom; // Drag & drop tombol <
    public GameObject buttonNextSymptom; // Drag & drop tombol >
    //sampai sini
    private const string PREF_SELECTED_CODE = "SelectedOBDCode";
    private const string PREF_SELECTED_TTL = "Unk";
    private const string PREF_SELECTED_DESC = "Unk";
    private const string PREF_ACTIVE_SYMPTOM = "ActiveSymptom";

    public string currentActiveSymptom;
    //public static string currentActiveSymptom_;
    public static string savedActiveSymptom;
    private bool isDropdownFirstActivated = false;
    public static string getCode;


    //tambahan
    [Space]
    public bool _debugMode;
    public int idPanel;
    public string instructionInformation;
    public TextMeshProUGUI symptomInformationText;
    public GameObject parentButtonSymptom;
    public PanelController panelSymptom;
    private GameObject objSymptomInformation;
    public TextMeshProUGUI descriptionContentText;
    public TextMeshProUGUI TitleText;
    private ScrollRect descriptionScroll;
    public GameObject buttonBackPanel;
    public GameObject buttonNextPanel;
    public GameObject buttonNextScene;

    [Header("Warning Lights")]
    public GameObject[] warningLights;
    public List<int> currentWarningLights;
    public List<bool> currentWLCondition;

    [Header("OBD2 Sequence Settings")]
    public CameraSwitcher camSwitcher;
    public Image obdIcon;
    public Transform obdObject; // Drag object 3D OBD2 Anda ke sini
    public GameObject buttonBackToCam;

    [Header("OBD Position Settings")]
    public float yStart = 0.5f; // Posisi Y saat melayang
    public float yEnd = 0.2f;   // Posisi Y saat menancap ke port
    public float plugInDuration = 1.0f;

    //public static bool currentActiveSymptomStatus_;
    //tambahan
    SaveData sc_save;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void OnBeforeSceneLoadRuntimeMethod()
    {
        // Ini akan dieksekusi SETIAP KALI tombol Play ditekan
        isAppJustStarted = true;
    }
    //* untuk reset
    private void Awake() //*
    {
        #region Membaca status saat kembali dari diagnostic
        if (isAppJustStarted)
        {
            PlayerPrefs.DeleteKey("SavedCarSpeed");
            PlayerPrefs.DeleteKey("SavedEngineStatus");
            PlayerPrefs.DeleteKey("SavedSplineDistance");
            PlayerPrefs.DeleteKey("RESUME_FROM_DIAGNOSTIC");

            PlayerPrefs.Save();
            isAppJustStarted = false;
        }
        #endregion
        if (!PlayerPrefs.HasKey(PREF_ACTIVE_SYMPTOM))
        {
            activeSymptoms.Clear();
            orderedActiveSymptoms.Clear();
        }

    }
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        sc_save = GetComponent<SaveData>();
        //SetStatusDiagnostic();
        CheckCodesOnSymptom();

        descriptionScroll = descriptionContentText.transform.parent.gameObject.
            transform.parent.gameObject.transform.parent.gameObject.GetComponent<ScrollRect>();
        objSymptomInformation = symptomInformationText.transform.parent.
            transform.parent.transform.parent.transform.parent.gameObject;
        //tambahan

        // Validasi awal
        if (customDropdown == null)
        {
            return;
        }
        customDropdown.OnItemSelectedAction += HandleItemSelected;
        customDropdown.gameObject.SetActive(false);
        objSymptomInformation.SetActive(false);
        if (symptomMappings == null || symptomMappings.Count == 0)
        {
        }
        #region ini tempat awal
       
        #endregion

        if (_debugMode)
        {
            buttonNextPanel.SetActive(false);
            buttonNextScene.SetActive(true);
            buttonNextScene.GetComponent<Image>().color = Color.green;
        }

        //tambahan
        if (currentActiveSymptom != "")
        {

            panelSymptom.displacement_value = panelSymptom.xShow;
            //panelSymptom.objPanel.transform.localPosition = new Vector3(panelSymptom.xShow, 0, 0);

            //panelSymptom.gameObject.transform;
            panelSymptom.isShow = true;
        }
        //editan untuk munculin code barengan
        int buttonCount = parentButtonSymptom.transform.childCount;
        for (int i = 0; i < buttonCount; i++)
        {
            // Safety check: jangan lanjut jika tombol lebih banyak dari mapping
            if (i >= symptomMappings.Count)
            {
                break;
            }
            int index = i; // simpan nilai lokal
            Button btn = parentButtonSymptom.transform.GetChild(i).GetComponent<Button>();
            if (btn != null)
            {
                // Hapus listener lama dulu (jika ada) untuk menghindari duplikat
                btn.onClick.RemoveAllListeners();
                // Tambahkan listener yang baru
                btn.onClick.AddListener(() => OnSymptomSelected(symptomMappings[index].symptomName));
            }
            else
            {
            }
        }
        //sampai sini
        customDropdown.UpdateItemColor(symptomMappings);
        ////tambahan
        CheckIfHaveSameProcedure();
        CheckProcedureStatusInSymptomMappings();

        if (PlayerPrefs.GetInt("RESUME_FROM_DIAGNOSTIC", 0) == 1)
        {
            RestoreActiveSymptomsFromPrefs();
        }
        UpdateSymptomButtonVisuals();

        if (isFirstLaunch)
        {
            isFirstLaunch = false;
        }
        else
        {
            RestoreStateFromPrefs();
        }
    }
    public void StartOBDSequence()
    {
        // Pastikan tombol mati saat proses perpindahan dimulai
        if (buttonBackToCam != null) buttonBackToCam.SetActive(false);

        if (obdIcon != null && obdObject.localPosition.y != yEnd)
        {
            Color c = obdIcon.color;
            c.a = 150f / 255f;
            obdIcon.color = c;
        }

        if (obdObject != null && obdObject.localPosition.y != yEnd)
        {
            Vector3 pos = obdObject.localPosition;
            pos.y = yStart;
            obdObject.localPosition = pos;
        }

        camSwitcher.moveToTarget = true;

        camSwitcher.OnMovementComplete = () => {
            // PERBAIKAN: Hanya aktifkan tombol jika kamera sedang menuju TARGET
            if (camSwitcher.moveToTarget)
            {
                if (obdObject.localPosition.y != yEnd)
                {
                    StartCoroutine(MoveOBDToPort());
                }
                else
                {
                    // Jika sudah terpasang dan sudah sampai di target, munculkan tombol
                    if (buttonBackToCam != null) buttonBackToCam.SetActive(true);
                    if (obdIcon != null) { Color c = obdIcon.color; c.a = 1f; obdIcon.color = c; }
                }
            }
            else
            {
                // Jika sampai di posisi AWAL, pastikan tombol benar-benar mati
                if (buttonBackToCam != null) buttonBackToCam.SetActive(false);
            }
        };
    }
    private IEnumerator MoveOBDToPort()
    {
        float elapsed = 0;
        Vector3 startPos = obdObject.localPosition;
        Vector3 endPos = new Vector3(startPos.x, yEnd, startPos.z);

        while (elapsed < plugInDuration)
        {
            elapsed += Time.deltaTime;
            obdObject.localPosition = Vector3.Lerp(startPos, endPos, elapsed / plugInDuration);
            yield return null;
        }
        obdObject.localPosition = endPos;

        // OBD SUDAH terpasang sempurna, aktifkan tombol Back sekarang
        if (buttonBackToCam != null) buttonBackToCam.SetActive(true);

        if (obdIcon != null)
        {
            Color c = obdIcon.color;
            c.a = 1f;
            obdIcon.color = c;
        }
    }
    public void OnButtonBackToCameraPressed()
    {
        if (camSwitcher != null)
        {
            camSwitcher.moveToTarget = false;

            // Matikan tombol segera setelah diklik
            if (buttonBackToCam != null)
                buttonBackToCam.SetActive(false);
        }
    }
    public void ResetColor()
    {
        for (int i = 0; i < symptomMappings.Count; i++)
        {
            symptomMappings[i].isSymptomCompleted = false;
            parentButtonSymptom.transform.GetChild(i).GetComponent<Image>().color = Color.white;
        }
    }
    public void CheckIfHaveSameProcedure()
    {

        if (procedure_status == null)
            procedure_status = new Dictionary<string, bool>();
        else
            procedure_status.Clear();

        if (symptomMappings == null)
        {
            return;
        }

        for (int i = 0; i < symptomMappings.Count; i++)
        {
            var symptom = symptomMappings[i];
            if (symptom == null || symptom.associatedCodes == null)
            {
                continue;
            }

            for (int j = 0; j < symptom.associatedCodes.Count; j++)
            {
                var code = symptom.associatedCodes[j];
                if (code == null || code.procedureAsset == null)
                {
                    continue;
                }

                var asset = code.procedureAsset;

                // Pastikan arraynya tidak null
                if (asset.QuestCompleted == null || asset.procedureItem == null)
                {
                    continue;
                }

                for (int k = 0; k < asset.QuestCompleted.Length; k++)
                {
                    if (asset.QuestCompleted[k])
                    {
                        string key = asset.procedureItem[k].name_comp;
                        bool value = asset.QuestCompleted[k];

                        if (!procedure_status.ContainsKey(key))
                        {
                            procedure_status.Add(key, value);
                        }
                        else
                        {
                            // Optional: update kalau key sudah ada
                            procedure_status[key] = value;
                        }
                    }
                }
            }
        }

        procedureList.Clear(); // bersihkan dulu biar gak double

        foreach (var kvp in procedure_status)
        {
            ProcedureStatusPair pair = new ProcedureStatusPair
            {
                procedureName = kvp.Key,
                isCompleted = kvp.Value
            };

            procedureList.Add(pair);
        }

    }

    public void ResetAllStep()
    {
        for (int i = 0; i < symptomMappings.Count; i++)
        {
            for (int j = 0; j < symptomMappings[i].associatedCodes.Count; j++)
            {
                if (symptomMappings[i].associatedCodes[j].procedureAsset != null)
                {
                    for (int k = 0; k < symptomMappings[i].associatedCodes[j].procedureAsset.steps.Count; k++)
                    {

                        symptomMappings[i].associatedCodes[j].procedureAsset.steps[k].isCompletedStep = false;

                    }
                }

            }

        }
    }
    public void CheckProcedureStatusInSymptomMappings()
    {
        //Debug.Log("##FIX ANEH");
        foreach (var mapping in symptomMappings)
        {
            foreach (var code in mapping.associatedCodes)
            {
                if (code.procedureAsset == null) continue;

                for (int i = 0; i < code.procedureAsset.procedureItem.Count; i++)
                {
                    //string procName = code.procedureAsset.procedureItem[i].name_comp;

                    //// Pastikan nama ada di dictionary
                    //if (procedure_status.ContainsKey(procName))
                    //{
                    //    bool isDone = procedure_status[procName];

                    // Kalau true → tandai juga di asset-nya
                    if (code.procedureAsset.QuestCompleted.Length == code.procedureAsset.steps.Count)
                    {
                        //Debug.Log("PROCEDURE "+ code.procedureAsset.obdCode);
                        code.procedureAsset.QuestCompleted[i] = code.procedureAsset.steps[i].isCompletedStep;
                        if (code.procedureAsset.steps[i].isCompletedStep)
                        {
                            LibrarySaveData data = new LibrarySaveData
                            {
                                //questName = code.procedureAsset.codeTitle,
                                errorCode = code.procedureAsset.obdCode,
                                isCompleted = code.procedureAsset.QuestCompleted[i],
                                questID = i,
                             
                            };

                            if (!sc_save.loadedData.quests.Any(q =>
        q.errorCode == data.errorCode &&
        q.questID == data.questID))
                            {
                                sc_save.loadedData.quests.Add(data);
                            }
                            string json = JsonUtility.ToJson(sc_save.loadedData);
                            PlayerPrefs.SetString("QuestData", json);
                            PlayerPrefs.Save();
                        }
                    }


                    //}
                    //else
                    //{
                    //}
                }
            }
        }
    }
    public void OnStartCheckSymptomsCondition()
    {//kasar
        if (currentActiveSymptom != null)
        {
            //switch (currentActiveSymptom)
            //{
            //    case "Check Engine Light (CEL)":
            //        symptomMappings[0].ToggleImages[0].objIMG.
            //            gameObject.SetActive(symptomMappings[0].ToggleImages[0]._sementara);
            //        break;
            //}

        }
    }
    public void SetStatusDiagnostic()
    {
        // Loop semua symptom mapping
        for (int i = 0; i < symptomMappings.Count; i++)
        {
            // Loop semua kode yang terkait di mapping ini
            for (int j = 0; j < symptomMappings[i].associatedCodes.Count; j++)
            {
                if (symptomMappings[i].associatedCodes[j].procedureAsset != null)
                {
                    string currentCode = symptomMappings[i].associatedCodes[j].procedureAsset.obdCode;
                    symptomMappings[i].associatedCodes[j].procedureAsset.DiagnosticCompleted = false;

                    // Cek apakah ada di daftar diagnostic_status
                    for (int k = 0; k < sc_save.diagnostic_status.Count; k++)
                    {
                        if (currentCode == sc_save.diagnostic_status[k].error_code)
                        {
                            // Update status DiagnosticCompleted sesuai data di diagnostic_status
                            symptomMappings[i].associatedCodes[j].procedureAsset.DiagnosticCompleted = sc_save.diagnostic_status[k].isComplete;

                            break; // berhenti karena sudah ketemu
                        }
                    }


                    // Cek apakah ada di daftar diagnostic_status

                    for (int l = 0; l < symptomMappings[i].associatedCodes[j].procedureAsset.QuestCompleted.Length; l++)
                    {
                        symptomMappings[i].associatedCodes[j].procedureAsset.QuestCompleted[l] = false;
                        for (int k = 0; k < sc_save.loadedData.quests.Count; k++)
                        {
                            if (currentCode == sc_save.loadedData.quests[k].errorCode)
                            {
                                // Update status DiagnosticCompleted sesuai data di diagnostic_status
                                symptomMappings[i].associatedCodes[j].procedureAsset.QuestCompleted[l] = sc_save.loadedData.quests[k].isCompleted;
                                break; // berhenti karena sudah ketemu

                            }
                        }
                    }
                }

            }
        }
    }
    public void ShowPanelFromDiagnostic()
    {
        customDropdown.gameObject.SetActive(true);
        objSymptomInformation.SetActive(true);
        customDropdown.descriptionPanelObject.SetActive(true);
    }
    private void HandleItemSelected(DropdownItemData selectedData)
    {
        //tambahan untuk munculin code barengan
        //getCode = selectedData.Code;
        getCode = selectedData.OriginalCode;
        //sampai sini
        currentProcedure = selectedData.procedureAsset;
        //tambahan setting ulang panel kiri
        idPanel = 0;
        descriptionContentText.text = currentProcedure._panelContents[idPanel].contentDescription;//mark
        TitleText.text = currentProcedure._panelContents[idPanel].panelName;//mark
        buttonBackPanel.SetActive(idPanel != 0);//mark
        buttonNextPanel.SetActive(idPanel != currentProcedure._panelContents.Length - 1);
        buttonNextScene.SetActive(idPanel == currentProcedure._panelContents.Length - 1);

        PlayerPrefs.SetString(PREF_SELECTED_CODE, selectedData.Code);
        PlayerPrefs.SetString(PREF_SELECTED_DESC, currentProcedure._panelContents[idPanel].contentDescription);
        PlayerPrefs.SetString(PREF_SELECTED_TTL, currentProcedure._panelContents[idPanel].panelName);
    }
    public void OnSymptomSelected(string symptomName)
    {
        // 1. Tentukan Aksi (Toggle Selection)
        bool wasActive = activeSymptoms.Contains(symptomName);

        if (wasActive)
        {
            activeSymptoms.Remove(symptomName); // Aksi UNSELECT
        }
        else
        {
            activeSymptoms.Add(symptomName); // Aksi SELECT
        }

        UpdateDropdownFromSelections();
        UpdateSymptomButtonVisuals();
        SaveActiveSymptoms();
        if (!wasActive) StartOBDSequence();
        else
        {
            if (activeSymptoms.Count == 0 && camSwitcher.moveToTarget) OnButtonBackToCameraPressed();
        }
        // 2. Perbarui orderedActiveSymptoms (Daftar Gejala Aktif yang Berurutan S1, S2, ...)
        orderedActiveSymptoms.Clear();
        int lastSelectedMappingIndex = -1; // Untuk melacak index gejala yang BARU di-klik

        for (int i = 0; i < symptomMappings.Count; i++)
        {
            string currentMapName = symptomMappings[i].symptomName;
            if (activeSymptoms.Contains(currentMapName))
            {
                orderedActiveSymptoms.Add(currentMapName);
            }
            if (currentMapName == symptomName)
            {
                lastSelectedMappingIndex = orderedActiveSymptoms.Count - 1;
                // Catatan: Ini adalah index dari symptomName di orderedActiveSymptoms JIKA symptomName sekarang aktif
            }
        }

        // 3. Tentukan Gejala Mana yang Akan Ditampilkan

        if (activeSymptoms.Count == 0)
        {
            // KASUS 1: Tidak ada yang aktif
            customDropdown.gameObject.SetActive(false);
            objSymptomInformation.SetActive(false);
            isDropdownFirstActivated = false;

            symptomInformationText.text = "";
            currentActiveSymptom = null;
            currentSymptomDisplayIndex = -1; // Reset index

            // Reset state lain
            currentProcedure = null;
            PlayerPrefs.DeleteKey(PREF_SELECTED_CODE);
            PlayerPrefs.DeleteKey(PREF_SELECTED_TTL);
            PlayerPrefs.DeleteKey(PREF_SELECTED_DESC);
            PlayerPrefs.DeleteKey(PREF_ACTIVE_SYMPTOM);

            UpdateWarningLightsFromActiveSymptoms();
            UpdateSymptomNavigationButtons(); // Sembunyikan tombol
            return;
        }

        if (!isDropdownFirstActivated)
        {
            customDropdown.gameObject.SetActive(true);
            objSymptomInformation.SetActive(true);
            isDropdownFirstActivated = true;
        }

        // KASUS 2: Gejala aktif > 0

        if (!wasActive)
        {
            // Aksi adalah SELECT: Tampilkan gejala yang baru di-select
            currentSymptomDisplayIndex = lastSelectedMappingIndex;
        }
        else // Aksi adalah UNSELECT
        {
            // Tampilkan gejala terakhir yang tersisa di daftar (index paling tinggi)
            // Ini akan memastikan jika S5 di-unselect, S4 yang tampil.
            currentSymptomDisplayIndex = orderedActiveSymptoms.Count - 1;

            // Jika Anda ingin menampilkan gejala yang paling dekat dengan gejala yang di-unselect, 
            // Anda bisa menggunakan lastSelectedMappingIndex (index S5 sebelum hilang) 
            // dan memastikan index tersebut valid setelah pengurangan.
            // Contoh: if (currentSymptomDisplayIndex > 0) currentSymptomDisplayIndex = Mathf.Min(currentSymptomDisplayIndex, lastSelectedMappingIndex);

            // Namun, menggunakan orderedActiveSymptoms.Count - 1 sudah sesuai dengan logika "tampilkan yang terakhir"
        }

        // 4. Terapkan Gejala yang Ditampilkan
        string symptomToDisplay = orderedActiveSymptoms[currentSymptomDisplayIndex];
        SymptomToCodes mappingToShow = symptomMappings.FirstOrDefault(m => m.symptomName == symptomToDisplay);

        if (mappingToShow != null)
        {
            // Update UI dan state
            currentActiveSymptom = symptomToDisplay;
            PlayerPrefs.SetString(PREF_ACTIVE_SYMPTOM, symptomToDisplay);
            symptomInformationText.text = mappingToShow.symptomInformation + "<br><br>" + instructionInformation;
        }

        UpdateWarningLightsFromActiveSymptoms();
        UpdateSymptomNavigationButtons(); // Tampilkan/sembunyikan tombol navigasi
        
    }
    private void UpdateDropdownFromSelections()
    {
        if (activeSymptoms.Count == 0)
        {
            customDropdown.PopulateDropdown(new List<DropdownItemData>()); // Kosongkan dropdown
            customDropdown.ResetDropdownState();
            customDropdown.gameObject.SetActive(false);
            objSymptomInformation.SetActive(false);
            isDropdownFirstActivated = false;
            return;
        }

        // 1. Buat dictionary untuk menggabungkan kode (Key: "P0300", Value: (Data, List<Label>))
        var combinedCodes = new Dictionary<string, (DropdownItemData MasterData, List<string> SymptomLabels)>();

        // 2. Loop semua mapping gejala untuk mencari yang terpilih
        for (int i = 0; i < symptomMappings.Count; i++)
        {
            var mapping = symptomMappings[i];
            if (activeSymptoms.Contains(mapping.symptomName))
            {
                // Buat label seperti "S1", "S2", dll. (Index + 1)
                string symptomLabel = $"S{i + 1}";

                // 3. Loop semua kode di dalam gejala yang terpilih
                foreach (var codeData in mapping.associatedCodes)
                {
                    string originalCode = codeData.Code;

                    if (!combinedCodes.ContainsKey(originalCode))
                    {
                        // Jika kode ini baru, tambahkan ke dictionary
                        combinedCodes.Add(originalCode, (codeData, new List<string> { symptomLabel }));
                    }
                    else
                    {
                        // Jika kode ini sudah ada, tambahkan label gejalanya saja
                        combinedCodes[originalCode].SymptomLabels.Add(symptomLabel);
                    }
                }
            }
        }

        // 4. Ubah dictionary menjadi List<DropdownItemData> untuk dikirim ke CustomDropdown
        var dropdownList = new List<DropdownItemData>();
        foreach (var item in combinedCodes.Values)
        {
            // Buat instance BARU agar tidak mengubah ScriptableObject/asset
            DropdownItemData newItem = new DropdownItemData
            {
                procedureAsset = item.MasterData.procedureAsset,
                BoxColor = item.MasterData.BoxColor,
                Description = item.MasterData.Description,
                OriginalCode = item.MasterData.Code, // Simpan kode asli
                SymptomSources = item.SymptomLabels // Simpan daftar label (S1, S2)
            };

            // 5. Buat teks tampilan (cth: "P0300 (S1, S2)")
            //string symptomLabelText = $" ({string.Join(", ", item.SymptomLabels)})";
            //newItem.Code = $"{newItem.OriginalCode}{symptomLabelText}";
            newItem.Code = newItem.OriginalCode;

            dropdownList.Add(newItem);
        }

        // 6. Isi dropdown
        customDropdown.PopulateDropdown(dropdownList);

        //Hentikan coroutine yang mungkin masih jalan(jika user klik cepat)
        StopCoroutine("RebuildLayoutAfterFrame");
        // Mulai coroutine baru
        StartCoroutine("RebuildLayoutAfterFrame");
    }
    private void UpdateWarningLightsFromActiveSymptoms()
    {
        // 1. Reset/bersihkan semua warning lights terlebih dahulu
        SetActiveObjects(new List<int>(), new List<bool>(), warningLights, false);

        if (activeSymptoms.Count == 0)
        {
            // Tidak ada gejala aktif, semua lampu tetap mati
            return;
        }

        // List untuk mengumpulkan semua index lampu yang harus aktif
        HashSet<int> lightsToShow = new HashSet<int>();

        // 2. Loop semua gejala yang terdaftar
        for (int i = 0; i < symptomMappings.Count; i++)
        {
            var mapping = symptomMappings[i];

            // Cek apakah gejala ini sedang aktif DAN belum selesai
            // Lampu hanya menyala jika symptom belum selesai (isSymptomCompleted == false)
            if (activeSymptoms.Contains(mapping.symptomName) && !mapping.isSymptomCompleted)
            {
                // Tambahkan index lampu dari gejala ini ke dalam HashSet
                foreach (int index in mapping.indexWarningLights)
                {
                    lightsToShow.Add(index);
                }

                // Catatan: Jika ada lampu yang sama dengan kondisi berbeda (onSymptomTrue), 
                // logika ini akan mengutamakan kondisi 'on' (menyala) jika lampu tersebut 
                // muncul di mapping lain. Untuk skenario simulasi diagnostik, ini biasanya 
                // aman karena lampu harus menyala jika ada satu saja error.
            }
        }

        // 3. Terapkan hasil akhir
        // Karena kita hanya butuh index mana saja yang menyala, kita bisa panggil SetActiveObjects
        // dengan kondisi 'true' untuk semua lampu yang ada di lightsToShow.

        List<int> finalIndexes = lightsToShow.ToList();
        List<bool> finalConditions = new List<bool>();

        // Asumsi: Semua lampu yang ada di lightsToShow harus menyala (true)
        foreach (var index in finalIndexes)
        {
            // Untuk menyederhanakan, kita asumsikan jika index lampu ada di list ini, 
            // maka lampu tersebut harus AKTIF.
            finalConditions.Add(true);
        }

        // Gunakan SetActiveObjects untuk menyalakan lampu yang terkumpul
        // Karena kita sudah memfilter yang sudah 'isSymptomCompleted', kita tidak perlu 
        // menggunakan mode isReversed di sini, asalkan isSymptomCompleted sudah diupdate 
        // dengan benar sebelumnya.
        SetActiveObjects(finalIndexes, finalConditions, warningLights, false);
    }
    private IEnumerator RebuildLayoutAfterFrame()
    {
        // Menunggu hingga akhir frame (setelah semua update UI selesai)
        yield return new WaitForEndOfFrame();

        // Baru paksa rebuild layout sekarang, tepat sebelum render
        if (dropdownListContentRect != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(dropdownListContentRect);
        }
    }
    private void UpdateSymptomButtonVisuals()
    {
        for (int i = 0; i < parentButtonSymptom.transform.childCount; i++)
        {
            if (i >= symptomMappings.Count) break; // Hindari error jika tombol > mapping

            var mapping = symptomMappings[i];
            var buttonImage = parentButtonSymptom.transform.GetChild(i).GetComponent<Image>();

            if (mapping.isSymptomCompleted)
            {
                // PRIORITAS 1: Selesai.
                // Jika symptom sudah selesai (isSymptomCompleted == true),
                // tombol akan SELALU berwarna hijau, tidak peduli sedang dipilih atau tidak.
                buttonImage.color = Color.green;
            }
            else if (activeSymptoms.Contains(mapping.symptomName))
            {
                // PRIORITAS 2: Dipilih TAPI Belum Selesai.
                // Jika belum selesai DAN sedang dipilih,
                // warnanya menjadi merah.
                buttonImage.color = Color.red;
            }
            else
            {
                // PRIORITAS 3: Tidak dipilih DAN Belum Selesai.
                // Ini adalah status default (putih).
                buttonImage.color = Color.white;
            }
        }
    }
    public void CheckCodesOnSymptom()
    {
        for (int i = 0; i < symptomMappings.Count; i++)
        {
            bool allCompleted = true; // anggap semua sudah selesai dulu

            for (int j = 0; j < symptomMappings[i].associatedCodes.Count; j++)
            {
                var codeData = symptomMappings[i].associatedCodes[j];

                if (codeData == null || codeData.procedureAsset == null)
                {
                    allCompleted = false;
                    break;
                }


                if (!codeData.procedureAsset.DiagnosticCompleted)
                {
                    allCompleted = false;
                    break;
                }
            }

            // setelah dicek semua
            symptomMappings[i].isSymptomCompleted = allCompleted;
            if (symptomMappings[i].isSymptomCompleted)
            {
                parentButtonSymptom.transform.GetChild(i).GetComponent<Image>().color = Color.green;
            }
            else
            {
                //parentButtonSymptom.transform.GetChild(i).GetComponent<Image>().color = Color.white;
            }
        }
    }

    
    int GetSymptomIndex(string symptomName)
    {
        int index = symptomMappings.FindIndex(s => s.symptomName == symptomName);
        if (index >= 0)
        {
            return index;
        }
        else
        {
            return -1;
        }
    }
    void SetActiveObjects(List<int> activeIndexes, List<bool> activeStates, GameObject[] objects, bool isReversed = false)
    {
        //Debug.Log("12. fuiyohh");

        // 1️⃣ Matikan semua dulu
        foreach (var obj in objects)
        {
            if (obj != null)
            {
                obj.SetActive(false);

                var script = obj.GetComponent<fade_>();
                if (script != null)
                    script.waktu = 0;
            }
        }

        // 2️⃣ Aktifkan yang sesuai (atau kebalik kalau isReversed == true)
        int count = Mathf.Min(activeIndexes.Count, activeStates.Count);
        for (int i = 0; i < count; i++)
        {
            int targetIndex = activeIndexes[i];
            bool shouldBeActive = activeStates[i];

            if (targetIndex < 0 || targetIndex >= objects.Length)
                continue;

            // 🔁 Jika mode kebalikan aktif → ubah logika aktifnya
            if (isReversed)
            {
                //Debug.Log("12. kebalik");
                shouldBeActive = !shouldBeActive;
            }
            else
            {
                //Debug.Log("12. ora kebalik");
            }

            objects[targetIndex].SetActive(shouldBeActive);

            var script = objects[targetIndex].GetComponent<fade_>();
            if (script != null)
                script.waktu = 0;
        }
    }

    public void RestoreStateFromPrefs()
    {
        if (PlayerPrefs.HasKey(PREF_ACTIVE_SYMPTOM) && PlayerPrefs.HasKey(PREF_SELECTED_CODE))
        {
            string savedSymptom = PlayerPrefs.GetString(PREF_ACTIVE_SYMPTOM);
            string savedCode = PlayerPrefs.GetString(PREF_SELECTED_CODE);
            string savedTTL = PlayerPrefs.GetString(PREF_SELECTED_TTL);
            string savedDESC = PlayerPrefs.GetString(PREF_SELECTED_DESC);
            descriptionContentText.text = currentProcedure._panelContents[idPanel].contentDescription;//mark
            TitleText.text = currentProcedure._panelContents[idPanel].panelName;//mark
            // 1. Isi kembali dropdown dengan memanggil OnSymptomSelected
            OnSymptomSelected(savedSymptom);

            // 2. Cari data lengkap (DropdownItemData) berdasarkan kode yang tersimpan
            SymptomToCodes mapping = symptomMappings.FirstOrDefault(m => m.symptomName == savedSymptom);
            if (mapping != null)
            {
                DropdownItemData itemToShow = mapping.associatedCodes.FirstOrDefault(c => c.Code == savedCode);

                // 3. Jika data ditemukan, panggil fungsi di CustomDropdown untuk menampilkannya
                if (itemToShow != null)
                {
                    customDropdown.ShowDescriptionForCode(itemToShow);
                    getCode = itemToShow.Code; // Update juga variabel getCode
                }
            }
        }
    }

    public void ResetSimulation()
    {
        // 1. Hapus semua data PlayerPrefs yang relevan
        PlayerPrefs.DeleteKey(PREF_SELECTED_CODE);
        PlayerPrefs.DeleteKey(PREF_SELECTED_DESC);
        PlayerPrefs.DeleteKey(PREF_SELECTED_TTL);
        PlayerPrefs.DeleteKey(PREF_ACTIVE_SYMPTOM);
        PlayerPrefs.DeleteKey("AllActiveSymptoms"); //*

        // Simpan perubahan PlayerPrefs
        PlayerPrefs.Save();
        orderedActiveSymptoms.Clear(); //*
        currentSymptomDisplayIndex = -1; //*

        // 2. Panggil fungsi reset pada CustomDropdown untuk membersihkan UI-nya
        if (customDropdown != null)
        {
            customDropdown.ResetDropdownState();
            // Sembunyikan juga GameObject dropdown-nya
            customDropdown.gameObject.SetActive(false);
        }

        // 3. Reset state internal di script ini
        currentActiveSymptom = null;
        isDropdownFirstActivated = false;
        getCode = ""; // Reset variabel kode
        symptomInformationText.text = ""; //*
        //tambahan untuk munculin code barengan 
        activeSymptoms.Clear(); // Kosongkan daftar gejala terpilih
        UpdateSymptomButtonVisuals(); // Update warna tombol kembali ke default
        objSymptomInformation.SetActive(false);
        UpdateSymptomNavigationButtons(); //*
        UpdateWarningLightsFromActiveSymptoms(); //*
        //sampai sini
    }
    private void OnDestroy()
    {
        if (customDropdown != null)
        {
            customDropdown.OnItemSelectedAction -= HandleItemSelected;
        }
    }

    public void PageNavigate(bool isNext)
    {
        descriptionScroll.verticalNormalizedPosition = 1;
        if (isNext)
        {
            if (idPanel < currentProcedure._panelContents.Length - 1)
            {
                idPanel += 1;
            }
        }
        else
        {
            if (idPanel > 0)
            {
                idPanel -= 1;
            }
        }

        //mark
        if (!_debugMode)
        {
            buttonBackPanel.SetActive(idPanel != 0);
            buttonNextPanel.SetActive(idPanel != currentProcedure._panelContents.Length - 1);
            buttonNextScene.SetActive(idPanel == currentProcedure._panelContents.Length - 1);
        }

        descriptionContentText.text = currentProcedure._panelContents[idPanel].contentDescription;//mark        
        TitleText.text = currentProcedure._panelContents[idPanel].panelName;//mark

        //* Membaca status saat kembali dari diagnostic *//

        // sampai sini // 
    }

    public void SaveSymptom()
    {
        savedActiveSymptom = currentActiveSymptom;
    }
    public void NavigateSymptomInformation(bool isNext)
    {
        if (orderedActiveSymptoms.Count <= 1)
        {
            // Tidak perlu navigasi jika hanya 0 atau 1 gejala yang aktif
            UpdateSymptomNavigationButtons();
            return;
        }

        int newIndex = currentSymptomDisplayIndex;

        if (isNext)
        {
            newIndex = (newIndex + 1) % orderedActiveSymptoms.Count; // Circular navigation (opsional)
        }
        else
        {
            // Pastikan index tidak negatif
            newIndex = (newIndex - 1);
            if (newIndex < 0)
            {
                newIndex = orderedActiveSymptoms.Count - 1; // Circular navigation (opsional)
            }
        }

        // Simpan index baru
        currentSymptomDisplayIndex = newIndex;

        // Dapatkan nama gejala yang baru
        string symptomToDisplay = orderedActiveSymptoms[currentSymptomDisplayIndex];

        // Cari mapping gejala yang sesuai
        SymptomToCodes mappingToShow = symptomMappings.FirstOrDefault(m => m.symptomName == symptomToDisplay);

        if (mappingToShow != null)
        {
            // Update UI dan state
            currentActiveSymptom = symptomToDisplay;
            PlayerPrefs.SetString(PREF_ACTIVE_SYMPTOM, symptomToDisplay);
            symptomInformationText.text = mappingToShow.symptomInformation + "<br><br>" + instructionInformation;
        }

        UpdateSymptomNavigationButtons();
    }

    private void UpdateSymptomNavigationButtons()
    {
        // Tampilkan tombol hanya jika ada > 1 gejala aktif
        bool showButtons = orderedActiveSymptoms.Count > 1;

        if (buttonPrevSymptom != null)
        {
            buttonPrevSymptom.SetActive(showButtons);
        }
        if (buttonNextSymptom != null)
        {
            buttonNextSymptom.SetActive(showButtons);
        }

        // Jika Anda TIDAK ingin navigasi melingkar (circular), gunakan logika ini:
        /*
        if (showButtons)
        {
            buttonPrevSymptom.SetActive(currentSymptomDisplayIndex > 0);
            buttonNextSymptom.SetActive(currentSymptomDisplayIndex < orderedActiveSymptoms.Count - 1);
        }
        */
    }
    public void SetSymptomButtonsInteractable(bool state)
    {
        if (parentButtonSymptom == null) return;

        Button[] buttons = parentButtonSymptom.GetComponentsInChildren<Button>();
        foreach (Button btn in buttons)
        {
            btn.interactable = state;
        }
    }
    public void GoToDiagnostic(string Scene_name)
    {
        PageNavigate(true);
        SaveActiveSymptoms();
        PlayerPrefs.SetInt("RESUME_FROM_DIAGNOSTIC", 1);
        PlayerPrefs.Save();
        CarController car = FindObjectOfType<CarController>();
        if (car != null)
            car.SaveCurrentCarState();


        UnityEngine.SceneManagement.SceneManager.LoadScene(Scene_name);
    }
    void SaveActiveSymptoms()
    {
        PlayerPrefs.SetString(
            "ACTIVE_SYMPTOMS",
            string.Join("|", activeSymptoms)
        );
        PlayerPrefs.Save();
    }
    void RestoreActiveSymptomsFromPrefs()
    {
        activeSymptoms.Clear();
        orderedActiveSymptoms.Clear();

        if (!PlayerPrefs.HasKey("ACTIVE_SYMPTOMS"))
            return;

        string data = PlayerPrefs.GetString("ACTIVE_SYMPTOMS");
        if (string.IsNullOrEmpty(data))
            return;

        string[] symptoms = data.Split('|');

        foreach (string s in symptoms)
        {
            activeSymptoms.Add(s);
            orderedActiveSymptoms.Add(s);
        }

        if (orderedActiveSymptoms.Count > 0)
        {
            currentSymptomDisplayIndex = orderedActiveSymptoms.Count - 1;
            currentActiveSymptom = orderedActiveSymptoms[currentSymptomDisplayIndex];

            var mapping = symptomMappings
                .FirstOrDefault(m => m.symptomName == currentActiveSymptom);

            if (mapping != null)
            {
                customDropdown.gameObject.SetActive(true);
                objSymptomInformation.SetActive(true);
                isDropdownFirstActivated = true;

                symptomInformationText.text =
                    mapping.symptomInformation + "<br><br>" + instructionInformation;

                UpdateDropdownFromSelections();
            }
        }

        UpdateSymptomButtonVisuals();
        UpdateWarningLightsFromActiveSymptoms();
        UpdateSymptomNavigationButtons();
    }

    void UpdateSymptomButtonStates()
    {
        for (int i = 0; i < parentButtonSymptom.transform.childCount; i++)
        {
            if (i >= symptomMappings.Count) break;

            var btnObj = parentButtonSymptom.transform.GetChild(i);
            var state = btnObj.GetComponent<SymptomButtonState>();
            var mapping = symptomMappings[i];

            if (state == null) continue;

            state.isCompleted = mapping.isSymptomCompleted;
            state.isActive = activeSymptoms.Contains(mapping.symptomName);

            state.RefreshVisual();
        }
    }
    public void RestoreSymptomStateFromButtons()
    {
        activeSymptoms.Clear();
        orderedActiveSymptoms.Clear();

        for (int i = 0; i < parentButtonSymptom.transform.childCount; i++)
        {
            if (i >= symptomMappings.Count) break;

            var btnObj = parentButtonSymptom.transform.GetChild(i);
            var state = btnObj.GetComponent<SymptomButtonState>();

            if (state == null) continue;

            if (state.isActive && !state.isCompleted)
            {
                activeSymptoms.Add(state.symptomName);
                orderedActiveSymptoms.Add(state.symptomName);
            }

            state.RefreshVisual(); // pastikan warnanya balik
        }

        if (orderedActiveSymptoms.Count > 0)
        {
            currentSymptomDisplayIndex = orderedActiveSymptoms.Count - 1;
            currentActiveSymptom = orderedActiveSymptoms[currentSymptomDisplayIndex];

            var mapping = symptomMappings
                .FirstOrDefault(m => m.symptomName == currentActiveSymptom);

            if (mapping != null)
            {
                customDropdown.gameObject.SetActive(true);
                objSymptomInformation.SetActive(true);
                isDropdownFirstActivated = true;

                symptomInformationText.text =
                    mapping.symptomInformation + "<br><br>" + instructionInformation;

                UpdateDropdownFromSelections();
            }
        }
        else
        {
            customDropdown.gameObject.SetActive(false);
            objSymptomInformation.SetActive(false);
        }

        UpdateWarningLightsFromActiveSymptoms();
        UpdateSymptomNavigationButtons();
        PlayerPrefs.DeleteKey("RESUME_FROM_DIAGNOSTIC");
        PlayerPrefs.Save();
    }
    public void RefreshWarningLights(bool isSystemActive)
    {
        if (!isSystemActive)
        {
            // Matikan semua lampu jika mesin/listrik mati
            SetActiveObjects(new List<int>(), new List<bool>(), warningLights, false);
        }
        else
        {
            // Jalankan logika normal jika aktif
            UpdateWarningLightsFromActiveSymptoms();
        }
    }
}