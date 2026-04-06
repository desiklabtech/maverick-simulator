using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[CreateAssetMenu(menuName = "Procedure/Steps/Inspect Component Step")]
public class InspectComponentStep : ProcedureStep
{
    [Header("Inspect Component Step")]
    public string targetComponentName;
    public float inspectDistance = 0.1f;

    private GameObject inspectedObj;
    private Transform originalParent;
    private Vector3 originalPos;
    private Quaternion originalRot;
    [Header("Data Inspect Component")]
    public ComponentInteraction.Diagnosis diagnosis;

    public override void OnStartMainStep(StepExecutor executor)
    {
        GameObject target = GameObject.Find(targetComponentName);
        ComponentInteraction comp_interact = target.GetComponent<ComponentInteraction>();
        comp_interact.condition = ComponentInteraction.StateComponent.Change;
        comp_interact.real_diagnosis = diagnosis;
        Debug.Log("🔍 Inspect Step Started");
    }

    public override void OnHold(GameObject obj, StepExecutor executor)
    {
        if (obj.name != targetComponentName) return;

        if (inspectedObj == null)
        {
            Debug.Log("#WELL");
            StartInspect(obj, executor);
        }
    }

    void StartInspect(GameObject obj, StepExecutor executor)
    {
        inspectedObj = obj;
       
        originalParent = obj.transform.parent;
        originalPos = obj.transform.position;
        originalRot = obj.transform.rotation;
        executor.sc_progres.parent.SetActive(true);
        executor.info_name.SetActive(false);
        executor.crosshair.SetActive(false);
        executor.tooltips.SetActive(false);
        executor.close_button.SetActive(false);
        SetDOF(executor, true);

        GameObject camObj = GameObject.FindGameObjectWithTag("Inspect");

        if (camObj == null)
        {
            Debug.LogError("Camera dengan tag Inspect tidak ditemukan");
            return;
        }

        Camera cam = camObj.GetComponent<Camera>();

        int inspectLayer = LayerMask.NameToLayer("rak");
        SetLayerRecursively(obj, inspectLayer);
        obj.AddComponent<InspectRotate>();
        obj.transform.SetParent(cam.transform);
        obj.transform.localPosition = new Vector3(0, 0, inspectDistance);
        obj.transform.localRotation = Quaternion.identity;
        obj.transform.GetComponent<Outline>().enabled = false;

        var rotator = obj.GetComponent<InspectRotate>();

        rotator.OnProgress.AddListener(executor.sc_progres.SetProgress);
        rotator.OnCompleted.AddListener(() =>
        {
            executor.StartCoroutine(
                SmoothFinishInspect(executor, obj, rotator)
            );
        });

        PlayerController.input_on = false;
        RaycastInteractor.ray_on = false;
    }
    IEnumerator SmoothFinishInspect(
    StepExecutor executor,
    GameObject obj,
    InspectRotate rotator
)
    {
        // 1. LOCK ROTASI
        if (rotator != null)
            rotator.Lock();

        // 2. SIMPAN POSISI LOCAL SAAT INI
        Vector3 startPos = obj.transform.localPosition;
        Vector3 endPos = startPos + new Vector3(0, 0, 0.25f);

        float duration =2f;
        float t = 0f;

        // 3. LERP MENJAUH DARI KAMERA
        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            obj.transform.localPosition = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }

        // 4. DELAY KECIL (BIAR ADA "SELESAI")
        yield return new WaitForSeconds(0.15f);

        // 5. BALIK KE KONDISI AWAL
        FinishInspect(executor, obj);
    }
    void FinishInspect(StepExecutor executor, GameObject obj)
    {
        inspectedObj.transform.SetParent(originalParent);
        inspectedObj.transform.position = originalPos;
        inspectedObj.transform.rotation = originalRot;

        ComponentInteraction comp_int = obj.GetComponent<ComponentInteraction>();
        comp_int.current_diagnosis = comp_int.real_diagnosis;//nentuin diagnosis

        executor.sc_progres.parent.SetActive(false);
        executor.info_name.SetActive(true);
        executor.crosshair.SetActive(true);
        executor.tooltips.SetActive(true);
        executor.close_button.SetActive(true);
        

        int inspectLayer = LayerMask.NameToLayer("InteractiveObject");
        SetLayerRecursively(obj, inspectLayer);
        SetDOF(executor, false);

        //PlayerController.input_on = true;
        RaycastInteractor.ray_on = true;

        executor.NotifyInstructionProgress(InstructionData.InstructionTrigger.InteractComp);

        inspectedObj = null;
        executor.OnStepCompleted(this);
    }
    void SetLayerRecursively(GameObject obj, int layer)
    {
        obj.layer = layer;
        foreach (Transform child in obj.transform)
        {
            SetLayerRecursively(child.gameObject, layer);
        }
    }

    public void SetDOF(StepExecutor executor, bool val)
    {
       

        if (executor.global_vol != null &&
            executor.global_vol.profile.TryGet(out DepthOfField dof))
        {
            dof.active = val;
        }
        else
        {
            Debug.LogError("❌ DepthOfField tidak ditemukan di Volume Profile");
        }
    }
}
