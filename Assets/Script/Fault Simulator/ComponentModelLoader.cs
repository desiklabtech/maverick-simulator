// ComponentModelLoader.cs
using UnityEngine;
using System.Collections.Generic;

public class ComponentModelLoader : MonoBehaviour
{
    [Header("Data References")]
    [Tooltip("Masukkan SEMUA aset DiagnosticProcedure yang sudah Anda buat di sini.")]
    [SerializeField] private List<DiagnosticProcedure> allDiagnosticProcedures;

    [Header("Scene Setup")]
    [Tooltip("Drag & drop GameObject root dari mobil Anda ke sini. Semua komponen akan menjadi child dari objek ini.")]
    [SerializeField] private Transform carParentTransform;

    private Dictionary<string, GameObject> currentlyLoadedModels = new Dictionary<string, GameObject>();

    public void LoadComponentsForCode(string obdCode)
    {
        ClearAllComponents();

        // Cari data prosedur yang sesuai untuk kode yang dipilih
        DiagnosticProcedure data = allDiagnosticProcedures.Find(d => d.obdCode == obdCode);

        if (data != null)
        {
            // Munculkan semua prefab yang ada di carComponentModelList
            foreach (var component in data.carComponentModelList)
            {
                if (component.componentPrefab != null && carParentTransform != null)
                {
                    // --- LOGIKA UTAMA YANG DIUBAH ---

                    // 1. Munculkan prefab sebagai child dari mobil
                    GameObject newModel = Instantiate(component.componentPrefab, carParentTransform);

                    // 2. Terapkan posisi, rotasi, dan skala lokal dari data
                    newModel.transform.localPosition = component.position;
                    newModel.transform.localRotation = Quaternion.Euler(component.rotation);
                    newModel.transform.localScale = component.scale;

                    // Simpan referensi ke model yang baru dibuat
                    currentlyLoadedModels.Add(component.componentName, newModel);
                    Debug.Log($"Loaded model: {component.componentName} at {component.position}");
                }
            }
        }
        else
        {
            Debug.LogWarning($"Tidak ada data komponen yang ditemukan untuk kode: {obdCode}");
        }
    }

    public void ClearAllComponents()
    {
        foreach (var model in currentlyLoadedModels.Values)
        {
            Destroy(model);
        }
        currentlyLoadedModels.Clear();
    }
}