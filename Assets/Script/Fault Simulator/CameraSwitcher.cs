using UnityEngine;
using System.Collections;
using System;

public class CameraSwitcher : MonoBehaviour
{
    [Header("Positions")]
    public Transform targetSymptom;
    public float duration = 1.5f;
    public AnimationCurve curve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    public Action OnMovementComplete;
    public bool moveToTarget;

    private Vector3 startLocalPos;
    private Quaternion startLocalRot;
    private Coroutine currentRoutine;
    private bool lastMoveState;

    void Awake()
    {
        startLocalPos = transform.localPosition;
        startLocalRot = transform.localRotation;
    }

    void Update()
    {
        // Mendeteksi perubahan bool dari SymptomController
        if (moveToTarget != lastMoveState)
        {
            lastMoveState = moveToTarget;
            if (moveToTarget) GoToSymptom();
            else GoBackToStart();
        }
    }

    public void GoToSymptom() { MoveTo(targetSymptom.localPosition, targetSymptom.localRotation); }
    public void GoBackToStart() { MoveTo(startLocalPos, startLocalRot); }

    private void MoveTo(Vector3 destPos, Quaternion destRot)
    {
        if (currentRoutine != null) StopCoroutine(currentRoutine);
        currentRoutine = StartCoroutine(Transition(destPos, destRot));
    }

    private IEnumerator Transition(Vector3 targetLPos, Quaternion targetLRot)
    {
        Vector3 initialLPos = transform.localPosition;
        Quaternion initialLRot = transform.localRotation;
        float elapsed = 0;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float percent = Mathf.Clamp01(elapsed / duration);
            float curvePercent = curve.Evaluate(percent);
            transform.localPosition = Vector3.Lerp(initialLPos, targetLPos, curvePercent);
            transform.localRotation = Quaternion.Lerp(initialLRot, targetLRot, curvePercent);
            yield return null;
        }

        transform.localPosition = targetLPos;
        transform.localRotation = targetLRot;

        // Callback ini akan dikirim ke SymptomController
        OnMovementComplete?.Invoke();
    }
}