using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

[System.Serializable]
public class ComponentSaveData
{
    public string id;
    public Vector3 position;
    public string error_code;
    public GameObject comp_go;
    public float value;
    public bool isActive;
}
[System.Serializable]
public class LibrarySaveData
{
    public string questName;
    public string errorCode;
    public bool isCompleted;
    public int questID;
    public string komp;
    public string kompParent;
    public Vector3 pos;
    public Vector3 rot;
    // ✅ Tambahkan ini:
    public override bool Equals(object obj)
    {
        if (obj is LibrarySaveData other)
        {
            return errorCode == other.errorCode &&
                   questID == other.questID &&
                   komp == other.komp &&
                   kompParent == other.kompParent &&
                   pos == other.pos &&
                   rot == other.rot;
        }
        return false;
    }

    public override int GetHashCode()
    {
        return (questID, questName, errorCode).GetHashCode();
    }
}

[System.Serializable]
public class LibrarySaveDataWrapper
{
    public List<LibrarySaveData> quests = new List<LibrarySaveData>();
}
[System.Serializable]
public struct DiagnosticLibrary
{
    public string error_code;
    public bool isComplete;
}

public class SaveData : MonoBehaviour
{
    public static SaveData Instance { get; private set; }
    public LibrarySaveDataWrapper loadedData; // tampil di Inspector
    public List<DiagnosticLibrary> diagnostic_status; // tampil di Inspector
    public bool status;
    public List<DiagnosticProcedure> diag;
    public GameObject[] allPrefabs; // isi di Inspector semua prefab yang bisa di-spawn
    public List<GameObject> allKompDisable; // isi di Inspector semua prefab yang bisa di-spawn

    public StepExecutor sc_step;
    public int ambil_nilai;
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        loadedData = new LibrarySaveDataWrapper();
        loadedData.quests = new List<LibrarySaveData>();
        string json = PlayerPrefs.GetString("QuestData", "");
        //Debug.Log(json +" awake");

        if (loadedData.quests.Count == 0)
        {
            if (sc_step != null)
            {
                for (int i = 0; i < sc_step.all_diagnostics.Length; i++)
                {
                    for (int j = 0; j < sc_step.all_diagnostics[i].steps.Count; j++)
                    {
                        //Debug.Log("Banyaknya "+ sc_manager.diagnostics.steps.Count+" ini ada ke "+i);
                        if (sc_step.all_diagnostics[i].steps[j] != null)
                        {
                            //sc_manager.all_diagnostics[i].steps[j].isCompletedStep = false;
                        }
                    }
                }
            }
           
        }
   
        LoadQuestDataFromPrefs();
        //Debug.Log("QUEST COUNT RUNTIME = " + loadedData.quests.Count);
       
        CheckDiagnosticStatus();
    }
    private void Start()
    {
        CheckDiagnosticStatus();
        if(GetComponent<SymptomController>() != null)
            GetComponent<SymptomController>().CheckCodesOnSymptom();
    }



   
    public void CheckDiagnostic(DiagnosticProcedure sc_diagnostic)
    {
        bool isFinished = true;
        for (int i = 0; i < sc_diagnostic.QuestCompleted.Length; i++)
        {
            if (!sc_diagnostic.QuestCompleted[i])
            {
                isFinished = false;
            }
        }
        sc_diagnostic.DiagnosticCompleted = isFinished;


        DiagnosticLibrary data = new DiagnosticLibrary
        {
            error_code = sc_diagnostic.obdCode,
            isComplete = isFinished
        };
        // ✅ Cek apakah error_code sudah ada sebelumnya
        if (!diagnostic_status.Any(d => d.error_code == sc_diagnostic.obdCode))
        {
            diagnostic_status.Add(data);
        }
        else
        {
            // ✅ Kalau sudah ada, update saja nilai "isComplete"
            var existing = diagnostic_status.First(d => d.error_code == sc_diagnostic.obdCode);
            existing.isComplete = isFinished;
        }
        //Debug.Log(isFinished+" kode aneh 111"+ sc_diagnostic.obdCode);
    }
    public void CheckDiagnosticStatus()
    {
        // Kosongkan list biar gak dobel data lama
        diagnostic_status.Clear();
        for (int i = 0; i < diag.Count; i++)
        {
            diag[i].DiagnosticCompleted = true;

            for (int j = 0; j < diag[i].steps.Count; j++)
            {
                if (!diag[i].QuestCompleted[j])
                {
                    diag[i].DiagnosticCompleted = false;
                    break;
                }
            }
            //Debug.Log("#CODE 404 : " + diag[i].DiagnosticCompleted + " NAMA " + diag[i].obdCode);

        }
        for (int j= 0; j < diag.Count; j++)
        {
            // Loop semua quest yang ada di loadedData
            for (int i = 0; i < loadedData.quests.Count; i++)
            {

                DiagnosticLibrary data = new DiagnosticLibrary
                {
                    error_code = loadedData.quests[i].errorCode,
                    isComplete = diag[j].DiagnosticCompleted
                };
                if (!diagnostic_status.Any(d => d.error_code == data.error_code))
                {
                    diagnostic_status.Add(data);
                }

            }
        }
       

        //Debug.Log("#999 CEK INI DULU");
    }

    public void LoadSpawnedObjects()
    {
        //Debug.Log("#1111 INI KEBACA GAK");
        if (loadedData == null || loadedData.quests == null || loadedData.quests.Count == 0)
        {
            //Debug.LogWarning("⚠️ Tidak ada data yang bisa diload!");
            return;
        }

        foreach (var q in loadedData.quests)
        {
            // cari prefab yang cocok berdasarkan nama
            GameObject prefab = System.Array.Find(allPrefabs, p => p.name == q.komp);
            if (prefab == null)
            {
                //Debug.LogWarning($"Prefab '{q.komp}' tidak ditemukan di daftar allPrefabs!");
                continue;
            }

            // buat posisi dan rotasi
            Vector3 pos = q.pos;
            Vector3 rot = q.rot;

            // spawn objek
            GameObject obj = Instantiate(prefab, pos, Quaternion.identity);
            obj.name = q.komp; // biar nama rapi
            obj.transform.eulerAngles = q.rot; // biar rotasi sesuai

            // kalau ada parent, coba pasangkan
            if (!string.IsNullOrEmpty(q.kompParent))
            {
                GameObject parentObj = GameObject.Find(q.kompParent);
                if (parentObj != null)
                {
                    obj.transform.SetParent(parentObj.transform);
                }
            }

            //Debug.Log($"✅ Spawned {q.komp} di {pos} dengan parent {q.kompParent}");
        }
    }
    [ContextMenu("Load Quest Data from PlayerPrefs")]
    public void LoadQuestDataFromPrefs()
    {
        string json = PlayerPrefs.GetString("QuestData", "");

        if (string.IsNullOrEmpty(json))
        {
            //Debug.LogWarning("⚠️ Tidak ada data Quest tersimpan di PlayerPrefs.");
            loadedData = new LibrarySaveDataWrapper();
            return;
        }
        loadedData = JsonUtility.FromJson<LibrarySaveDataWrapper>(json);
        //Debug.Log($"✅ Berhasil load {loadedData.quests.Count} quest dari PlayerPrefs2!");

        if (sc_step != null)
        {
            for (int i = 0; i < loadedData.quests.Count; i++)
            {
                if (sc_step.diagnostics != null)
                {
                    for (int j = 0; j < sc_step.diagnostics.steps.Count; j++)
                    {
                        if (loadedData.quests[i].questName == sc_step.diagnostics.steps[j].stepName)
                        {
                            if (j == loadedData.quests[i].questID)
                            {
                                sc_step.diagnostics.steps[j].isCompletedStep = loadedData.quests[i].isCompleted;

                            }
                        }
                    }
                }
              
            }
        }
      
      
        //Debug.Log(json + " load");

     
    }
    public void ResetAllStep()
    {
        for (int i = 0; i < diag.Count; i++)
        {
            diag[i].DiagnosticCompleted = false;
            for (int j = 0; j < diag[i].steps.Count; j++)
            {
                diag[i].steps[j].isCompletedStep = false;
                if (diag[i].steps[j].subSteps.Count > 0)
                {
                    for (int k = 0; k < diag[i].steps[j].subSteps.Count; k++)
                    {
                        diag[i].steps[j].subSteps[k].isCompletedStep = false;
                    }
                }
              
            }
        }
    }
    public void SaveAllQuests(List<ProcedureStep> questList, DiagnosticProcedure diagnostic)
    {
        //LibrarySaveDataWrapper wrapper = new LibrarySaveDataWrapper();
        int index = 0;
        foreach (var q in questList)
        {

            LibrarySaveData data = new LibrarySaveData
            {
                errorCode = diagnostic.obdCode,
                isCompleted = q.isCompletedStep,
                questID = index,
                questName = q.stepName
                

            };
            bool exists = loadedData.quests.Any(q =>
    q.errorCode == data.errorCode &&
    q.questID == data.questID &&
    q.questName == data.questName);

            if (!exists)
            {
                loadedData.quests.Add(data);
                //Debug.Log("error code " + data.errorCode + data.questName+" ini jumlah  data loaded "+loadedData.quests.Count);

            }
            index++;
        }

        string json = JsonUtility.ToJson(loadedData);
        PlayerPrefs.SetString("QuestData", json);

        
        PlayerPrefs.Save();
        //Debug.Log("✅ Semua quest tersimpan ke PlayerPrefs!");
    }

    public void SaveProcedureData(ProcedureStep proc)
    {

    }

    [ContextMenu("Reset All PlayerPrefs")]
    public void ResetAllPlayerPrefs()
    {
        ResetAllStep();
        diagnostic_status.Clear();
        PlayerPrefs.DeleteKey("QuestData");
        PlayerPrefs.SetString("QuestData", "{}");
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();


        // 1. HAPUS SEMUA PLAYERPREFS
        //PlayerPrefs.DeleteAll();
        //PlayerPrefs.Save();

        // 2. PAKSA DATA RUNTIME KOSONG
        loadedData = new LibrarySaveDataWrapper();
        loadedData.quests = new List<LibrarySaveData>();

        // 3. DEBUG VALIDASI
        //Debug.Log("🔥 QUEST DATA BENAR-BENAR DICLEAR");
        //Debug.Log("QUEST COUNT = " + loadedData.quests.Count);
        LoadQuestDataFromPrefs();
    }

    public List<LibrarySaveData> LoadAllQuests()
    {
        string json = PlayerPrefs.GetString("QuestData", "");

        if (string.IsNullOrEmpty(json))
        {
            //Debug.LogWarning("⚠️ Belum ada data quest tersimpan!");
            return new List<LibrarySaveData>();
        }

        LibrarySaveDataWrapper wrapper = JsonUtility.FromJson<LibrarySaveDataWrapper>(json);
        //Debug.Log($"✅ Berhasil load {wrapper.quests.Count} quest dari PlayerPrefs!");
        return wrapper.quests;
    }
}
