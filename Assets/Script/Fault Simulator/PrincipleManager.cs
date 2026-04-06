using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrincipleManager : MonoBehaviour
{
    public GameObject[] Penghalang;
    [SerializeField] PanelController symptoms, controller, instruments;
    public bool isFirstPlay = true;
    public static bool isAppJustStarted = true;
    // Start is called before the first frame update

    // Keys untuk PlayerPrefs
    private const string PREF_FIRST_PLAY = "SavedFirstPlay";
    private const string PREF_SHOW_SYMPTOMS = "PanelSymptomsShow";
    private const string PREF_SHOW_CONTROLLER = "PanelControllerShow";
    private const string PREF_SHOW_INSTRUMENTS = "PanelInstrumentsShow";

    [SerializeField] GameObject buttonPlay;
    [SerializeField] GameObject buttonPause;
    bool isResumeFromDiagnostic;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void OnBeforeSceneLoad()
    {
        // Akan terpanggil SETIAP kali tombol Play ditekan di Unity
        isAppJustStarted = true;
    }
    private void Awake()
    {
        // Cek apakah baru saja pindah scene dari Diagnostic
        isResumeFromDiagnostic = PlayerPrefs.GetInt("RESUME_FROM_DIAGNOSTIC", 0) == 1;

        // Jika aplikasi baru benar-benar dimulai (Fresh Start)
        if (isAppJustStarted)
        {
            isResumeFromDiagnostic = false;
            PlayerPrefs.SetInt("RESUME_FROM_DIAGNOSTIC", 0);
            PlayerPrefs.DeleteKey(PREF_FIRST_PLAY); // Reset status permainan
            isAppJustStarted = false;
        }

        if (!isResumeFromDiagnostic)
        {
            // Kondisi Awal: Semua Panel MATI
            instruments.isShow = false;
            controller.isShow = false;
            symptoms.isShow = false;

            // Paksa status permainan ke awal
            isFirstPlay = true;

            // Aktifkan Penghalang
            foreach (var p in Penghalang)
                p.SetActive(true);

            // PAKSA Tombol Play Aktif, Pause Mati
            SetPlayPauseUI(false);
        }
        else
        {
            // Jika resume, biarkan LoadGameState yang mengatur
            LoadGameState();
            SetPlayPauseUI(!isFirstPlay);
        }
    }
    void Start()
    {
        if (isResumeFromDiagnostic)
        {
            LoadGameState();                 // baca state lama
            SetPlayPauseUI(!isFirstPlay);    // restore UI
        }

        // reset flag setelah dipakai
        //PlayerPrefs.DeleteKey("RESUME_FROM_DIAGNOSTIC");
    }
    void InitFreshApp()
    {
        // UI
        SetPlayPauseUI(false); // Play aktif

        // PANEL — PAKSA MATI SEMUA
        instruments.isShow = false;
        controller.isShow = false;
        symptoms.isShow = false;

        // HALANGAN
        foreach (var p in Penghalang)
            p.SetActive(true);
    }
    void LoadResumeState()
    {
        LoadGameState(); // hanya baca data

        // UI ikut state terakhir
        SetPlayPauseUI(!isFirstPlay);
    }
    public void PlayGame()
    {
        if (isFirstPlay/* && symptoms.isShow*/)
        {

        }
        instruments.isShow = true;
        controller.isShow = true;
        symptoms.isShow = false;
        isFirstPlay = false;

        SetPlayPauseUI(true);

        for (int i = 0; i < Penghalang.Length; i++)
            Penghalang[i].SetActive(false);

        SaveGameState();
        Time.timeScale = 1;
    }
    public void PauseGame()
    {

        for (int i = 0; i < Penghalang.Length; i++)
            Penghalang[i].SetActive(true);

        SetPlayPauseUI(false);

        SaveGameState();
        Time.timeScale = 0;
    }
    void SetPlayPauseUI(bool isPlaying)
    {
        buttonPlay.SetActive(!isPlaying);
        buttonPause.SetActive(isPlaying);
    }

    // Fungsi untuk menyimpan kondisi ke PlayerPrefs
    public void SaveGameState()
    {
        PlayerPrefs.SetInt(PREF_FIRST_PLAY, isFirstPlay ? 1 : 0);
        PlayerPrefs.SetInt(PREF_SHOW_SYMPTOMS, symptoms.isShow ? 1 : 0);
        PlayerPrefs.SetInt(PREF_SHOW_CONTROLLER, controller.isShow ? 1 : 0);
        PlayerPrefs.SetInt(PREF_SHOW_INSTRUMENTS, instruments.isShow ? 1 : 0);
        PlayerPrefs.Save();
    }

    // Fungsi untuk memuat kondisi dari PlayerPrefs
    private void LoadGameState()
    {
        if (!PlayerPrefs.HasKey(PREF_FIRST_PLAY))
        {
            // ===== BENAR-BENAR PERTAMA KALI MAIN =====
            isFirstPlay = true;

            // Paksa kondisi awal panel
            symptoms.isShow = false;
            controller.isShow = false;
            instruments.isShow = false;

            // Aktifkan penghalang
            for (int i = 0; i < Penghalang.Length; i++)
                Penghalang[i].SetActive(true);

            // Simpan state awal supaya konsisten
            return;
        }

        // ===== SUDAH PERNAH MAIN =====
        isFirstPlay = PlayerPrefs.GetInt(PREF_FIRST_PLAY) == 1;

        symptoms.isShow = PlayerPrefs.GetInt(PREF_SHOW_SYMPTOMS) == 1;
        controller.isShow = PlayerPrefs.GetInt(PREF_SHOW_CONTROLLER) == 1;
        instruments.isShow = PlayerPrefs.GetInt(PREF_SHOW_INSTRUMENTS) == 1;

        // Nonaktifkan penghalang (karena sudah pernah main / resume)
        for (int i = 0; i < Penghalang.Length; i++)
            Penghalang[i].SetActive(false);
    }
}