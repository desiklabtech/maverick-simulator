using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Procedure/Steps/Rotate via UI Button Step")]
public class RotateComponentWithUI : ProcedureStep
{
    public string targetObjectName;
    public Vector3 rotationAngle;
    public Vector3 position;
    public Vector3 def_rot;
    public Vector3 def_pos;
    public float duration = 1.5f;
    public bool needBack;
    public override void OnStartMainStep(StepExecutor executor)
    {
        GameObject obj = GameObject.Find(targetObjectName);
        def_rot = obj.transform.localEulerAngles;
        def_pos = obj.transform.localPosition;
    }

    public override void OnHold(GameObject obj_name, StepExecutor executor)
    {
        if (obj_name.name == targetObjectName)
        {
            GameObject obj = GameObject.Find(targetObjectName);
            if (obj != null)
            {
                // Jalankan coroutine lewat executor
                executor.StartCoroutine(RotateSmooth(obj, rotationAngle, position, duration, executor));
            }
            else
            {
                //Debug.LogWarning($"⚠️ Object {targetObjectName} not found!");
                //Debug.LogWarning($"⚠️ PASTI GEGARA NULL INI KAN Object {targetObjectName} not found!");
                executor.OnStepCompleted(this);

            }
        }
    }
    private IEnumerator RotateSmooth(GameObject obj, Vector3 targetRotation, Vector3 targetPosition,float duration, StepExecutor executor)
    {
        //Debug.Log($"🔄 Rotating {obj.name} smoothly...");
        Vector3 startRot = obj.transform.localEulerAngles;
        Vector3 startPos = obj.transform.localPosition;
        float time = 0f;
        yield return RotateRoutine(obj, startRot, targetRotation, startPos, targetPosition, duration);

        // ===== PHASE 2 : BALIK KE AWAL =====
        if (needBack)
        {
            yield return new WaitForSeconds(2f); // opsional jeda
            yield return RotateRoutine(
                obj,
                targetRotation,
                def_rot,
                targetPosition,
                def_pos,
                duration
            );
        }
        if (obj.GetComponent<ComponentInteraction>().anim != null)
        {
            obj.GetComponent<ComponentInteraction>().anim.open = !obj.GetComponent<ComponentInteraction>().anim.open;

        }
        yield return new WaitForSeconds(1f);
        executor.CompletedQuest(this);  
    }
    private IEnumerator RotateRoutine(
    GameObject obj,
    Vector3 fromRot,
    Vector3 toRot,
    Vector3 fromPos,
    Vector3 toPos,
    float duration)
    {
        float time = 0f;

        while (time < duration)
        {
            float t = time / duration;
            obj.transform.localEulerAngles = Vector3.Lerp(fromRot, toRot, t);
            obj.transform.localPosition = Vector3.Lerp(fromPos, toPos, t);
            time += Time.deltaTime;
            yield return null;
        }

        obj.transform.localEulerAngles = toRot;
        obj.transform.localPosition = toPos;
    }

    //public override void OnStartMainStep(StepExecutor executor)
    //{
    //    throw new System.NotImplementedException();
    //}
}
