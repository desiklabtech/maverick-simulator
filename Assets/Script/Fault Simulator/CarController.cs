using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;
using System.Linq;
public class CarController : MonoBehaviour
{
    [Header("Status Mobil (Internal)")]
    [SerializeField] private bool isElectricsOn = false;
    [SerializeField] private bool isEngineOn = false;
    [SerializeField] private bool isBrakePressed = false;
    [SerializeField] private bool isGasPressed = false;

    // --- BARU: State untuk logika 'hesitation' ---
    private bool isHesitating = false;
    // ------------------------------------------
    [Header("Parameter Fisik")]
    public float currentSpeed = 0f;
    public static float maxSpeed = 100f;
    public float acceleration = 20f;
    public float brakingForce = 40f;
    public float naturalDeceleration = 3f;
    //tambahan
    public float fuel = 100;
    public float fuelDecreasingValue;
    public float fuelMax;
    public float minDegreeFuelGauge, maxDegreeFuelGauge;
    [Space]
    [Header("Temperature Setting")]
    public float temperature_ = 1000;
    public float temperatureChangingValue;
    public float temperatureMax = 250;
    public float temperatureMin = 100;
    public float optimalMin = 180f;
    public float optimalMax = 190f;
    public float faultyOptimalMax = 140f;
    public float minDegreeTempGauge, maxDegreeTempGauge;
    [Space]
    [Header("RPM Setting")]
    public float rpm;
    public Text rpmText;
    public GameObject objRPMGauge;
    public float minDegreeRPMGauge, maxDegreeRPMGauge;
    [Tooltip("Batas atas RPM pada skala jarum gauge (misal: 8000)")]
    public float rpmGaugeMaxScale = 8000f;
    [Space]
    [Header("Speed Setting")]
    public float speed;
    public Text speedText;
    public GameObject objSpeedGauge;
    public float minDegreeSpeedGauge, maxDegreeSpeedGauge;
    [Tooltip("Batas atas RPM pada skala jarum gauge (misal: 8000)")]
    public float speedGaugeMaxScale = 160f;
    [Space]
    [Header("Koneksi UI")]
    public GameObject instrumentPanelUI;
    //public TextMeshProUGUI speedText;
    public TextMeshProUGUI fuelText;//tambahan
    public GameObject buttonEngineOn;
    public GameObject buttonEngineOff;
    public GameObject buttonBrake;

    [Header("Suspension Effect Settings")]
    [Tooltip("Objek yang merepresentasikan bodi mobil (harus bergerak relatif terhadap sumbu Y/Z).")]
    public Transform carBodyTransform;
    public float maxDive = -0.1f; // Posisi Y maksimum saat rem keras (turun 10 cm)
    public float maxSquat = 0.05f; // Posisi Y maksimum saat akselerasi (naik 5 cm)
    public float suspensionDamping = 8f; // Kecepatan kembali ke posisi istirahat
    public float maxDiveAngle = 3f;
    public float maxSquatAngle = -1f;
    private Vector3 originalCarBodyLocalPos;
    private Quaternion originalCarBodyLocalRot;


    [Header("Visual Feedback Skala Tombol")]
    public Vector3 buttonNormalScale = Vector3.one;
    public Vector3 buttonSmallScale = new Vector3(0.85f, 0.85f, 0.85f);

    [Header("Koneksi Audio")]
    public AudioSource engineStartSound;
    public AudioSource engineStopSound;
    public AudioSource engineIdleLoop;
    public AudioSource engineAccelSound;
    public AudioSource engineBackfireSound;
    public AudioSource engineDecelSound;

    [Header("Sistem Getaran (Fault)")]
    public GameObject engineModelObject;
    public float shakeIntensity = 0.05f;
    public float shakeSpeed = 25f;

    private Vector3 engineOriginalPos;
    public ParticleSystem engineMisfireEffect;
    public ParticleSystem fuellsmellEffect;

    [Header("Fuel Fault")]
    public GameObject objFuelGauge;
    public GameObject fuelNotify;

    [Header("Temperature Fault")]
    public GameObject objtemperatureGauge;


    // --- DIUBAH: Parameter untuk Gejala Kerusakan ---
    [Header("Definisi Gejala Kerusakan")]
    [Tooltip("Masukkan SEMUA nama gejala yang menyebabkan getaran.")]
    public List<string> vibrationSymptomNames = new List<string>();

    [Tooltip("Masukkan SEMUA nama gejala yang menyebabkan mobil 'tidak bertenaga' (hesitation).")]
    public List<string> noPowerSymptomNames = new List<string>();
    public List<string> backfireSymptomNames = new List<string>();

    //tambahan
    [Tooltip("Masukkan SEMUA nama gejala yang menyebabkan fuel bocor.")]
    public List<string> fuelSymptomNames = new List<string>();
    public List<string> fuelsmellSymptomNames = new List<string>();

    [Tooltip("Masukkan SEMUA nama gejala yang menyebabkan fuel bocor.")]
    public List<string> temperatureSymptomNames = new List<string>();
    //tambahan
    //public static bool currentActiveSymptomStatus_;

    [Tooltip("Kecepatan MAKSIMAL yang bisa dicapai saat 'hesitation'.")]
    public float hesitationTopSpeed = 60f;
    [Tooltip("Kecepatan akan turun ke angka INI saat 'hesitation'.")]
    public float hesitationDropSpeed = 40f;
    // ----------------------------------------------------
    public SymptomController symptomController;

    #region Membaca status saat kembali dari diagnostic
    private const string PREF_CAR_SPEED = "SavedCarSpeed";
    private const string PREF_ENGINE_STATUS = "SavedEngineStatus";
    #endregion
    void Start()
    {
        isElectricsOn = false;
        isEngineOn = false;
        isBrakePressed = false;
        isHesitating = false; // Pastikan state awal false
        currentSpeed = 0;

        #region Membaca status saat kembali dari diagnostic
        if (PlayerPrefs.HasKey("SavedCarSpeed"))
        {
            currentSpeed = PlayerPrefs.GetFloat("SavedCarSpeed");
            isEngineOn = PlayerPrefs.GetInt("SavedEngineStatus") == 1;
            isElectricsOn = isEngineOn;
        }
        #endregion
        //UpdateInstrumentPanel();
        UpdateEngineButtonState();
        UpdateBrakeButtonScale();

        if (engineModelObject != null)
        {
            engineOriginalPos = engineModelObject.transform.localPosition;
        }
        else
        {
            Debug.LogWarning("engineModelObject belum di-assign di CarController. Efek getaran tidak akan berfungsi.");
        }

        fuelMax = fuel;
        engineMisfireEffect.Stop();

        fuelNotify.SetActive(false);
        SyncSymptomButtons();

        if (carBodyTransform != null)
        {
            originalCarBodyLocalPos = carBodyTransform.localPosition;
            originalCarBodyLocalRot = carBodyTransform.localRotation;
        }

        UpdateAllUI();
    }

    // --- DIUBAH: Fungsi Update() sekarang berisi logika 'hesitation' ---
    void Update()
    {
        // Cek dulu apakah gejala 'no power' sedang aktif
        bool isNoPowerSymptomActive = false;

        if (isEngineOn && SymptomController.activeSymptoms != null && SymptomController.activeSymptoms.Count > 0)
        {
            isNoPowerSymptomActive = noPowerSymptomNames.Any(symptomName => SymptomController.activeSymptoms.Contains(symptomName));
        }
        // --- LOGIKA FISIKA UTAMA ---
        if (isBrakePressed)
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, brakingForce * Time.deltaTime);
            isHesitating = false; // Reset state saat ngerem
        }
        else if (isGasPressed && isEngineOn && fuel > 0)
        {
            // --- LOGIKA GEJALA 3: HESITATION (BARU) ---
            if (isNoPowerSymptomActive)
            {
                if (isHesitating)
                {
                    // FASE TURUN: Mobil "kehilangan tenaga", targetkan 'hesitationDropSpeed' (40)
                    // Kita gunakan 'brakingForce' agar penurunan terasa dipaksa (seperti rem mesin)
                    currentSpeed = Mathf.MoveTowards(currentSpeed, hesitationDropSpeed, acceleration * Time.deltaTime);

                    // Jika sudah mencapai 40, mulai fase naik lagi
                    if (currentSpeed <= hesitationDropSpeed + 0.1f)
                    {
                        isHesitating = false;
                    }
                }
                else
                {
                    // FASE NAIK: Mobil akselerasi normal, targetkan 'hesitationTopSpeed' (60)
                    currentSpeed = Mathf.MoveTowards(currentSpeed, hesitationTopSpeed, acceleration * Time.deltaTime);
                    isHesitating = false;
                    // Jika sudah mencapai 60, mulai fase turun
                    if (currentSpeed >= hesitationTopSpeed)
                    {
                        isHesitating = true;
                    }
                }
            }
            // --- LOGIKA NORMAL (Tanpa Gejala) ---
            else
            {
                currentSpeed = Mathf.MoveTowards(currentSpeed, maxSpeed, acceleration * Time.deltaTime);
                isHesitating = false; // Pastikan reset jika gejala hilang
            }
        }
        // --- LOGIKA JALAN PELAN (Gas dilepas) ---
        else
        {
            if (isGasPressed && fuel <= 0 && isEngineOn)
            {
                fuelNotify.SetActive(true);
                Debug.Log("Bensin Habis! Mobil tidak bisa berakselerasi.");
            }
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, naturalDeceleration * Time.deltaTime);
            isHesitating = false; // Reset state saat gas dilepas
        }


        // Update UI Text
        if (speedText != null)
        {
            speedText.text = currentSpeed.ToString("F0");
        }

        if (fuelText != null)
        {
            fuelText.text = fuel.ToString("F0");
        }

        // Handle Audio & Getaran (Tidak berubah)
        HandleEngineAudio();
        HandleVibration();
        HandleSuspension();

        //tambahan
        HandleFuel();
        HandleTemperature();
        HandleFuelLeak();
        HandleRPM();
        HandleSpeed();

    }

    // --- FUNGSI TOMBOL ENGINE (Tidak berubah) ---
    public void OnButtonEngineOffPressed()
    {
        if (isBrakePressed)
        {
            StartEngine();
        }
        else
        {
            isElectricsOn = true;
            isEngineOn = false;
        }
        UpdateAllUI();
        ResetBrakeState();
        SyncSymptomButtons();
        if (symptomController != null) symptomController.RefreshWarningLights(isElectricsOn);
    }
    public void OnButtonEngineOnPressed()
    {
        if (isBrakePressed)
        {
            StartEngine();
        }
        else
        {
            if (currentSpeed < 0.1f)
            {
                isElectricsOn = false;
                isEngineOn = false;
                if (engineStopSound) engineStopSound.Play();

                if (symptomController != null) symptomController.RefreshWarningLights(false);
            }
        }
        UpdateAllUI();
        ResetBrakeState();
        SyncSymptomButtons();
    }
    private void StartEngine()
    {
        // (Tidak berubah)
        if (!isEngineOn)
        {
            if (engineStartSound) engineStartSound.Play();
        }
        isEngineOn = true;
        isElectricsOn = true;
        SyncSymptomButtons();
    }
    private void HandleFuel()
    {
        if (objFuelGauge == null) return; // agar tidak missing saat pindah scene
        bool isFuelSymptomActive = false;
        if (SymptomController.activeSymptoms != null && SymptomController.activeSymptoms.Count > 0)
        {
            // Menggunakan nama list yang benar: fuelSymptomNames
            isFuelSymptomActive = fuelSymptomNames.Any(symptomName => SymptomController.activeSymptoms.Contains(symptomName));
        }

        float valueFuelSymptom = isFuelSymptomActive ? 3f : 1f;
        float valueFuelEngine = isEngineOn ? 0.25f : 0f;
        float valueFuelGas = isGasPressed ? 0.25f : 0f;

        if (fuel == 0)
        {
            fuelDecreasingValue = 0;
        }
        else
        {
            fuelDecreasingValue = ((1 * valueFuelEngine) + (valueFuelGas)) * (valueFuelSymptom);
            if (fuel > 0)
            {
                fuel -= Time.deltaTime * fuelDecreasingValue;
                fuel = Mathf.Clamp(fuel, 0f, fuelMax); // pastikan fuel di antara 0 dan 100
            }
        }

        //float sementara;
        //sementara = (180 * (fuel / fuelMax));
        float needleX = minDegreeFuelGauge + (fuel - 0) * (maxDegreeFuelGauge - minDegreeFuelGauge) / (fuelMax - 0);

        objFuelGauge.transform.localEulerAngles = new Vector3(0, 0, needleX);
    }
    public void HandleTemperature()
    {
        bool isTemperatureSymptomActive = false;
        if (SymptomController.activeSymptoms != null && SymptomController.activeSymptoms.Count > 0)
        {
            // Menggunakan nama list yang benar: fuelSymptomNames
            isTemperatureSymptomActive = temperatureSymptomNames.Any(symptomName => SymptomController.activeSymptoms.Contains(symptomName));
        }
        float currentTargetMax;
        if (isTemperatureSymptomActive)
            currentTargetMax = faultyOptimalMax;
        else
            currentTargetMax = optimalMax;

        float baseRate = 10f;
        float valueTempEngine = isEngineOn ? 1f : 0;
        float gasBoost = isGasPressed ? 2 : 1f;
        float symptomValue = isTemperatureSymptomActive ? 0.2f : 1f;
        //float optimalValue = temperature_ > optimalMin ? 0.5f : 1f;

        temperatureChangingValue = baseRate * gasBoost * valueTempEngine * symptomValue;

        if (isEngineOn)
        {
            if (temperature_ < currentTargetMax)//optimalMax sementara
            {
                temperature_ += Time.deltaTime * temperatureChangingValue;
                temperature_ = Mathf.Clamp(temperature_, temperatureMin, currentTargetMax);//optimalMax sementara
            }
            else if (temperature_ > currentTargetMax)
            {
                temperature_ -= Time.deltaTime * 15f;
                temperature_ = Mathf.Clamp(temperature_, temperatureMin, temperatureMax);
            }
        }
        else
        {
            if (temperature_ > temperatureMin)
            {
                temperature_ -= Time.deltaTime * 15;
                temperature_ = Mathf.Clamp(temperature_, temperatureMin, temperatureMax);
            }
        }

        float needleX = minDegreeTempGauge + (temperature_ - temperatureMin) * (maxDegreeTempGauge - minDegreeTempGauge) / (temperatureMax - temperatureMin);

        objtemperatureGauge.transform.localEulerAngles = new Vector3(0, 0, needleX);
    }
    private void HandleEngineAudio()
    {
        // (Tidak berubah)
        if (engineIdleLoop == null || engineAccelSound == null) return;
        if (isEngineOn)
        {
            if (isGasPressed)
            {
                if (!engineAccelSound.isPlaying) engineAccelSound.Play();

                if (engineIdleLoop.isPlaying) engineIdleLoop.Stop();
                if (engineDecelSound.isPlaying) engineDecelSound.Stop();

            }
            else
            {
                if (currentSpeed > 0.5f) // Masih bergerak
                {
                    // Putar suara mesin saat meluncur (Decel)
                    if (!engineDecelSound.isPlaying) engineDecelSound.Play();

                    if (engineIdleLoop.isPlaying) engineIdleLoop.Stop();
                    if (engineAccelSound.isPlaying) engineAccelSound.Stop();
                }
                else // Sudah berhenti atau hampir nol
                {
                    // Kembali ke suara Idle standar
                    if (!engineIdleLoop.isPlaying) engineIdleLoop.Play();

                    if (engineDecelSound.isPlaying) engineDecelSound.Stop();
                    if (engineAccelSound.isPlaying) engineAccelSound.Stop();
                }
            }
        }
        else
        {
            if (engineIdleLoop.isPlaying) engineIdleLoop.Stop();
            if (engineAccelSound.isPlaying) engineAccelSound.Stop();
            if (engineDecelSound.isPlaying) engineDecelSound.Stop();
        }
    }
    private void HandleFuelLeak()
    {
        if (fuellsmellEffect == null) return;

        // 1. Cek apakah gejala 'fuel leak' sedang aktif
        bool isFuelLeakSymptomActive = false;
        if (isEngineOn && SymptomController.activeSymptoms != null && SymptomController.activeSymptoms.Count > 0)
        {
            isFuelLeakSymptomActive = fuelsmellSymptomNames.Any(symptomName => SymptomController.activeSymptoms.Contains(symptomName));
        }

        // 2. Mainkan atau hentikan particle system
        if (isFuelLeakSymptomActive)
        {
            // Jika gejala aktif dan particle belum main, mainkan
            if (!fuellsmellEffect.isPlaying)
            {
                fuellsmellEffect.Play();
            }
        }
        else
        {
            // Jika gejala tidak aktif dan particle masih main, hentikan
            if (fuellsmellEffect.isPlaying)
            {
                fuellsmellEffect.Stop();
            }
        }
    } //a
    private void HandleVibration()
    {
        if (engineModelObject == null) return;

        bool isVibrationSymptomActive = false;
        if (SymptomController.activeSymptoms != null && SymptomController.activeSymptoms.Count > 0)
        {
            isVibrationSymptomActive = vibrationSymptomNames.Any(symptomName => SymptomController.activeSymptoms.Contains(symptomName));
        }
        if (isEngineOn && !isGasPressed && isVibrationSymptomActive && currentSpeed < 0.1f)
        {
            float xOffset = (Mathf.PerlinNoise(Time.time * shakeSpeed, 0.0f) * 2.0f - 1.0f) * shakeIntensity;
            float yOffset = (Mathf.PerlinNoise(0.0f, Time.time * shakeSpeed) * 2.0f - 1.0f) * shakeIntensity;
            engineModelObject.transform.localPosition = new Vector3(engineOriginalPos.x + xOffset, engineOriginalPos.y + yOffset, engineOriginalPos.z);
        }
        else
        {
            engineModelObject.transform.localPosition = Vector3.Lerp(engineModelObject.transform.localPosition, engineOriginalPos, Time.deltaTime * 5f);
        }
    }
    private void HandleRPM()
    {
        if (objRPMGauge == null) return; // agar tidak missing saat pindah scene

        if (isEngineOn)
        {
            // Logika: Speed 0 = 1100 RPM, Speed 100 = 3000 RPM
            // Selisih RPM (3000 - 1100 = 1900) dibagi selisih Speed (100 - 0 = 100) = 19
            // Jadi setiap naik 1 km/jam, RPM naik 19 unit.
            float targetRPM = 1100f + (currentSpeed * 19f);

            rpm = Mathf.MoveTowards(rpm, targetRPM, 3000f * Time.deltaTime);
        }
        else
        {
            // Jika mesin mati, RPM perlahan turun ke 0
            rpm = Mathf.MoveTowards(rpm, 0f, 5000f * Time.deltaTime);
        }

        // Update Teks RPM
        if (rpmText != null)
        {
            rpmText.text = rpm.ToString("F0");
        }

        // Update Jarum Gauge RPM
        if (objRPMGauge != null)
        {
            // Menghitung rotasi jarum berdasarkan persentase terhadap skala maksimal gauge
            float needleZ = minDegreeRPMGauge + (rpm / rpmGaugeMaxScale) * (maxDegreeRPMGauge - minDegreeRPMGauge);
            objRPMGauge.transform.localEulerAngles = new Vector3(0, 0, needleZ);
        }
    }
    private void HandleSpeed()
    {
        if (objSpeedGauge == null) return;

        if (maxSpeed <= 0) return;

        // Hitung nilai rotasi jarum (needleZ)
        // Menggunakan Linear Interpolation/Mapping:
        // (Nilai Saat Ini - Nilai Minimum) * (Rentang Maksimum Output - Rentang Minimum Output) / (Rentang Maksimum Input - Rentang Minimum Input) + Rentang Minimum Output

        // Input: 0 sampai maxSpeed
        // Output: minDegreeSpeedGauge sampai maxDegreeSpeedGauge

        float needleZ = minDegreeSpeedGauge +
                        (currentSpeed - 0) * (maxDegreeSpeedGauge - minDegreeSpeedGauge) /
                        (maxSpeed - 0);

        // Terapkan rotasi
        objSpeedGauge.transform.localEulerAngles = new Vector3(0, 0, needleZ);
    }
    private void HandleSuspension()
    {
        if (carBodyTransform == null) return;

        float targetAngle = 0f;

        if (isBrakePressed && currentSpeed > 5f)
        {
            // Efek Brake Dive: Mobil menukik ke bawah (Y negatif)
            // Intensitas dive akan tergantung pada seberapa cepat kita ngerem
            targetAngle = maxDiveAngle;
        }
        else if (isGasPressed && isEngineOn && fuel > 0 && currentSpeed < maxSpeed * 0.5f)
        {
            // Efek Squat: Mobil sedikit terangkat ke atas (Y positif) saat akselerasi
            // Batasi squat di kecepatan rendah/menengah
            targetAngle = maxSquatAngle;
        }

        Quaternion targetRot = originalCarBodyLocalRot * Quaternion.Euler(targetAngle, 0, 0);

        // Interpolasi Rotasi (Smooth Movement)
        carBodyTransform.localRotation = Quaternion.Slerp(
            carBodyTransform.localRotation,
            targetRot,
            Time.deltaTime * suspensionDamping
        );
        // Buat posisi target baru
        //Vector3 targetPos = originalCarBodyLocalPos + new Vector3(0, targetYOffset, 0);

        //// Interpolasi posisi bodi mobil (Smooth Movement)
        //carBodyTransform.localPosition = Vector3.Lerp(
        //    carBodyTransform.localPosition,
        //    targetPos,
        //    Time.deltaTime * suspensionDamping
        //);
    }
    private void UpdateAllUI()
    {
        UpdateInstrumentPanel();
        UpdateEngineButtonState();
    }
    private void UpdateInstrumentPanel()
    {
        Image imgInstrument = instrumentPanelUI.transform.
             GetChild(instrumentPanelUI.transform.childCount - 1).GetComponent<Image>();//img background paling bawah

        if (isElectricsOn)
        {
            imgInstrument.color = Color.clear;
        }
        else
        {
            imgInstrument.color = new Color(0, 0, 0, 0.5f);
        }
    }
    private void UpdateEngineButtonState()
    {
        bool isSystemActive = isElectricsOn || isEngineOn;
        if (buttonEngineOn != null) buttonEngineOn.SetActive(isSystemActive);
        if (buttonEngineOff != null) buttonEngineOff.SetActive(!isSystemActive);
    }
    private void ResetBrakeState()
    {
        isBrakePressed = false;
        UpdateBrakeButtonScale();
    }
    private void UpdateBrakeButtonScale()
    {
        if (buttonBrake == null) return;
        buttonBrake.transform.localScale = isBrakePressed ? buttonSmallScale : buttonNormalScale;
    }
    // --- FUNGSI EVENT TRIGGER (GAS & REM) --- (Tidak berubah)
    public void OnGasButtonDown()
    {
        isGasPressed = true;
    }
    public void OnGasButtonUp()
    {
        isGasPressed = false;

        // 2. Cek apakah gejala backfire aktif
        bool isBackfireSymptomActive = false;
        if (SymptomController.activeSymptoms != null && SymptomController.activeSymptoms.Count > 0)
        {
            // Menggunakan nama list yang benar: backfireSymptomNames
            isBackfireSymptomActive = backfireSymptomNames.Any(symptomName => SymptomController.activeSymptoms.Contains(symptomName));
        }

        // 3. Mainkan suara jika gejala aktif DAN mesin sedang menyala
        if (isBackfireSymptomActive && isEngineOn)
        {
            if (engineBackfireSound != null)
            {
                engineBackfireSound.Play();
            }
            if (engineMisfireEffect != null)
            {
                engineMisfireEffect.Play();
            }
        }
    }//a
    public void OnBrakeButtonDown()
    {
        if (isEngineOn)
        {
            isBrakePressed = true;
            UpdateBrakeButtonScale();
        }
        else
        {
            isBrakePressed = !isBrakePressed;
            UpdateBrakeButtonScale();
        }
    }
    public void OnBrakeButtonUp()
    {
        if (isEngineOn)
        {
            isBrakePressed = false;
            UpdateBrakeButtonScale();
        }
    }
    private void SyncSymptomButtons()
    {
        if (symptomController != null)
        {
            // Tombol aktif jika mesin ON ATAU kelistrikan ON
            bool canInteract = isEngineOn || isElectricsOn;
            symptomController.SetSymptomButtonsInteractable(canInteract);
        }
    }

    #region Membaca status saat kembali dari diagnostic
    public void SaveCarStateBeforeSceneChange()
    {
        PlayerPrefs.SetFloat(PREF_CAR_SPEED, currentSpeed);
        PlayerPrefs.SetInt(PREF_ENGINE_STATUS, isEngineOn ? 1 : 0);
        PlayerPrefs.Save();
    }
    public void SaveCurrentCarState()
    {
        // Simpan status mesin dan kecepatan
        PlayerPrefs.SetFloat("SavedCarSpeed", currentSpeed);
        PlayerPrefs.SetInt("SavedEngineStatus", isEngineOn ? 1 : 0);

        // Simpan jarak spline (ambil dari script SplinePathController)
        SplinePathController splineCtrl = GetComponent<SplinePathController>();
        if (splineCtrl != null)
        {
            // Kita butuh akses ke variabel currentDistance di SplinePathController
            PlayerPrefs.SetFloat("SavedSplineDistance", splineCtrl.GetCurrentDistance());
        }
        PrincipleManager pManager = FindObjectOfType<PrincipleManager>();
        if (pManager != null)
        {
            pManager.SaveGameState();
        }
        PlayerPrefs.Save();
    }
    #endregion
}