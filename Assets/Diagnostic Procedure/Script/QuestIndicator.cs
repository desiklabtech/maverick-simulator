using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public enum MarkerLocation
{
    MarkerRack,
    MarkerCabinet,
    MarkerLiftUp,
    MarkerLiftDown,
    MarkerFuelInjector,
    MarkerIgnitionCoil,
    MarkerSparkPlug,
    MarkerFuelPressure,
    MarkerAreaSmoke,
    MarkerMAF,
    MarkerThermostat,
    MarkerECT,
    MarkerIAT,
    MarkerCanister,
    MarkerPCV,
    MarkerVacuum,
    MarkerExhaust,
    MarkerSolenoid,
    MarkerO2Sensor,
    MarkerCoolant,
    MarkerEVAP,
    MarkerGasCap
}
public class QuestIndicator : MonoBehaviour
{
    public static QuestIndicator Instance;
   
    public static bool isShow;
    public bool isShow_;
    private Dictionary<MarkerLocation, LocationMarker> markers = new Dictionary<MarkerLocation, LocationMarker>();

    public Transform target;
    public Transform arrow;
    public Camera cam;

    [Header("Floating")]
    public float floatAmount = 0.25f;
    public float floatSpeed = 2f;

    [Header("Height Offset")]
    public float heightOffset = 0.5f;
    void Awake()
    {
        Instance = this;
        foreach (var m in FindObjectsOfType<LocationMarker>())
        {
            markers[m.id] = m;
        }
    }
    void LateUpdate()
    {
        if (!target || !cam) return;

        // === Posisi dasar selalu ikut target ===
        float verticalDir = Mathf.Sign(target.position.y - cam.transform.position.y);

        Vector3 basePos = target.position + Vector3.up * heightOffset * -verticalDir;

        // === Billboard ke kamera ===
        arrow.forward = cam.transform.forward;

        // === Hitung arah DARI POSISI ARROW ke target ===
        Vector3 dir = target.position - basePos;

        float x = Vector3.Dot(dir, cam.transform.right);
        float y = Vector3.Dot(dir, cam.transform.up);

        float angle = Mathf.Atan2(y, x) * Mathf.Rad2Deg;

        arrow.rotation =
            Quaternion.LookRotation(cam.transform.forward) *
            Quaternion.Euler(0, 0, angle - 90f);

        // === Floating stabil ===
        float floatOffset = Mathf.Sin(Time.time * floatSpeed) * floatAmount;

        Vector3 floatDir =
            (cam.transform.right * x +
             cam.transform.up * y).normalized;

        if (floatDir.sqrMagnitude < 0.001f)
            floatDir = Vector3.zero;

        arrow.position = basePos + floatDir * floatOffset;

        if (isShow)
        {
            arrow.gameObject.SetActive(true);
            Debug.Log("QUAD TRUE");

        }
        else
        {
            arrow.gameObject.SetActive(false);
            Debug.Log("QUAD FALSE");
        }
    }


    public LocationMarker Get(MarkerLocation id)
    {
        return markers.TryGetValue(id, out var m) ? m : null;
    }
}
