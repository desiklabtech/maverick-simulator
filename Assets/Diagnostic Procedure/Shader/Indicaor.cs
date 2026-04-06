using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Indicaor : MonoBehaviour
{
    public Transform target;

    [Header("Floating")]
    public float floatAmount = 0.2f;
    public float floatSpeed = 2f;

    Camera cam;
    Vector3 startPos;
    public Vector3 offset;

    void Start()
    {
        cam = Camera.main;
        startPos = transform.position;
    }
    void LateUpdate()
    {
        if (target == null || cam == null) return;

        // Ambil base position fresh tiap frame
        Vector3 basePos = transform.parent != null
            ? transform.parent.position
            : startPos;

        // Billboard
        transform.forward = cam.transform.forward;

        // Hitung arah dari BASE POSITION (bukan transform.position)
        Vector3 dir = target.position - basePos;

        float x = Vector3.Dot(dir, cam.transform.right);
        float y = Vector3.Dot(dir, cam.transform.up);

        float angle = Mathf.Atan2(y, x) * Mathf.Rad2Deg;

        transform.rotation =
            Quaternion.LookRotation(cam.transform.forward) *
            Quaternion.Euler(0, 0, angle - 90f);

        // Floating
        float floatOffset = Mathf.Sin(Time.time * floatSpeed) * floatAmount;

        Vector3 floatDir =
            (cam.transform.right * x +
             cam.transform.up * y).normalized;

        if (floatDir.sqrMagnitude < 0.001f)
            floatDir = Vector3.zero;

        transform.position = Vector3.Lerp(
    transform.position,
    basePos + floatDir * floatOffset,
    Time.deltaTime * 10f
);

    }
}
