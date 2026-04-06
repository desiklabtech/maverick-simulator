using UnityEngine;
using UnityEngine.Splines;
using Unity.Mathematics;
using System.Collections.Generic; // --- BARU ---

[RequireComponent(typeof(CarController))]
public class SplinePathController : MonoBehaviour
{
    [Header("Koneksi Spline")]
    public SplineContainer splineContainer;

    [Header("Pengaturan Roda")]
    public Transform frontLeftWheel;
    public Transform frontRightWheel;
    // --- DIUBAH: Menggunakan List agar lebih fleksibel di Inspector ---
    public List<Transform> rearWheels = new List<Transform>();
    public float wheelRadius = 0.35f;
    public float maxSteerAngle = 30f;
    // --- BARU: Ditambahkan dari script lama Anda untuk steering ---
    [Tooltip("Seberapa jauh 'melihat' ke depan di spline (dalam meter)")]
    public float lookAheadDistance = 2.0f;

    // Variabel Internal
    private CarController carController;
    private float currentDistance = 0f;
    private float splineLength;

    // --- BARU: Variabel untuk rotasi Quaternion yang stabil ---
    private Quaternion frontLeftInitialRotation, frontRightInitialRotation;
    private List<Quaternion> rearWheelsInitialRotation = new List<Quaternion>();
    private float totalSpinAngle = 0f;

    private float currentSteerAngle = 0f;
    public float steeringSmoothness = 10f;
    // -----------------------------------------------------------

    #region Membaca status saat kembali dari diagnostic
    private const string PREF_SPLINE_DIST = "SavedSplineDistance";
    #endregion

    void Start()
    {
        carController = GetComponent<CarController>();
        splineLength = splineContainer.CalculateLength();

        #region Membaca status saat kembali dari diagnostic
        currentDistance = 0f;
        if (PlayerPrefs.HasKey("SavedSplineDistance"))
        {
            currentDistance = PlayerPrefs.GetFloat("SavedSplineDistance");
        }
        #endregion

        if (splineContainer == null)
        {
            this.enabled = false;
            return;
        }

        // --- BARU: Simpan rotasi lokal awal semua roda ---
        if (frontLeftWheel)
            frontLeftInitialRotation = frontLeftWheel.localRotation;
        if (frontRightWheel)
            frontRightInitialRotation = frontRightWheel.localRotation;

        foreach (var wheel in rearWheels)
        {
            if (wheel)
                rearWheelsInitialRotation.Add(wheel.localRotation);
        }
        // ----------------------------------------------------
        
    }

    void Update()
    {
        if (splineContainer == null) return;

        // 1. DAPATKAN KECEPATAN
        float speedKPH = carController.currentSpeed;
        float speedMPS = speedKPH / 3.6f;

        // 2. HITUNG JARAK TEMPUH BARU
        currentDistance += speedMPS * Time.deltaTime;

        // 3. HANDLE LOOPING SPLINE
        if (currentDistance > splineLength)
            currentDistance -= splineLength;
        else if (currentDistance < 0)
            currentDistance += splineLength;

        // 4. DAPATKAN POSISI & ROTASI DARI SPLINE
        float t = currentDistance / splineLength;
        splineContainer.Evaluate(t, out float3 position, out float3 tangent, out float3 upVector);

        // --- BARU: Hitung "Look Ahead" untuk steering ---
        // Hitung 't' untuk posisi di depan mobil
        float lookAheadT = (currentDistance + lookAheadDistance) / splineLength;
        if (lookAheadT > 1.0f) lookAheadT -= 1.0f; // Handle looping

        // Ambil arah (tangent) di titik "look ahead"
        splineContainer.Evaluate(lookAheadT, out float3 _, out float3 futureTangent, out float3 _);
        // -------------------------------------------------

        // 5. TERAPKAN KE MOBIL
        transform.position = position;
        if (math.lengthsq(tangent) > 0)
        {
            transform.rotation = Quaternion.LookRotation(tangent, upVector);
        }

        // 6. ATUR VISUAL RODA (BERPUTAR & BELOK)
        // --- DIUBAH: Kirim 'futureTangent' (arah belok) ke HandleWheelVisuals ---
        HandleWheelVisuals(speedMPS, (Vector3)futureTangent, (Vector3)upVector);

    }

    // --- DIUBAH: Logika HandleWheelVisuals dirombak total ---
    void HandleWheelVisuals(float speedMPS, Vector3 futureTangent, Vector3 upVector)
    {
        // --- 1. KALKULASI ROTASI RODA (BERPUTAR / SPIN) ---
        float circumference = 2 * Mathf.PI * wheelRadius;
        // Hindari pembagian dengan nol jika radius 0
        float rotationPerSecond = (circumference > 0.01f) ? speedMPS / circumference : 0;
        float degreesPerSecond = rotationPerSecond * 360f;

        float maxVisualRotation = 720f;
        float clampedDegrees = Mathf.Min(degreesPerSecond, maxVisualRotation);
        // Tambahkan ke total putaran
        totalSpinAngle += clampedDegrees * Time.deltaTime;

        // Buat Quaternion untuk rotasi berputar (Spin) di sumbu X lokal
        Quaternion spinRotation = Quaternion.Euler(totalSpinAngle, 0, 0);

        // --- 2. KALKULASI STEERING (BELOK) ---
        // Hitung sudut antara arah 'maju' mobil saat ini dan arah 'masa depan' spline
        float steerAngle = Vector3.SignedAngle(
            transform.forward,    // Arah maju mobil saat ini
            futureTangent,        // Arah tujuan di spline (dari look ahead)
            upVector              // Sumbu rotasi (Y)
        );

        // Batasi sudut belok
        steerAngle = Mathf.Clamp(steerAngle, -maxSteerAngle, maxSteerAngle);

        currentSteerAngle = Mathf.Lerp(
            currentSteerAngle,
            steerAngle,
            Time.deltaTime * steeringSmoothness
            );

        // Buat Quaternion untuk rotasi belok (Steer) di sumbu Y lokal
        Quaternion steerRotation = Quaternion.Euler(0f, steerAngle, 0f);

        // --- 3. TERAPKAN KEDUA ROTASI ---
        // Gabungkan rotasi: (Rotasi Awal * Rotasi Belok * Rotasi Putar)
        // Ini adalah cara yang stabil dan benar
        if (frontLeftWheel != null)
            frontLeftWheel.localRotation = frontLeftInitialRotation * steerRotation * spinRotation;

        if (frontRightWheel != null)
            frontRightWheel.localRotation = frontRightInitialRotation * steerRotation * spinRotation;

        // Roda belakang tidak ikut belok, jadi hanya pakai spinRotation
        for (int i = 0; i < rearWheels.Count; i++)
        {
            if (rearWheels[i] != null)
                rearWheels[i].localRotation = rearWheelsInitialRotation[i] * spinRotation;
        }
    }
    // ---------------------------------------------------------
    public float GetCurrentDistance()
    {
        return currentDistance;
    }
}