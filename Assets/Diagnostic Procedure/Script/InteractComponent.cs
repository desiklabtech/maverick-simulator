using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Procedure/Steps/Interact Component Step")]
public class InteractComponent : ProcedureStep
{
    public string interactComponent;   // Nama objek yang bisa di-drag
    public string dropTargetName;        // Nama target tempat dijatuhkan
    public Vector3 position;        // Nama target tempat dijatuhkan
    public Vector3 rotation;        // Nama target tempat dijatuhkan
    public bool isInstall;
    public bool isStatus;
    public override void OnStartMainStep(StepExecutor executor)
    {
        GameObject target = GameObject.Find(dropTargetName);
        executor.WaitingKompAnim(interactComponent, target, this);


        //Debug.Log($"[DragAndDrop3DStep] Drag '{draggableObjectName}' ke '{dropTargetName}'");

        //GameObject draggable = GameObject.Find(draggableObjectName);
        //GameObject target = GameObject.Find(dropTargetName);

        ////if (draggable == null || target == null)
        ////{
        ////    Debug.LogWarning("⚠️ Object drag atau target tidak ditemukan!");
        ////    executor.OnStepCompleted(this);
        ////    return;
        ////}

        //// Tambahkan handler ke object draggable
        //var handler = draggable.GetComponent<Drag3DHandler>();
        //if (handler == null)
        //    handler = draggable.AddComponent<Drag3DHandler>();

        //handler.Initialize(this, draggable,target, executor);
    }

    public override void OnHold(GameObject objName, StepExecutor executor)
    {
        //ComponentInteraction comp_interact = objName.GetComponent<ComponentInteraction>();
        //if (comp_interact.state == ComponentInteraction.InstallState.Installed)
        //{
        if (objName != null)
        {
            executor.StartCoroutine(AnimationCall(objName));

        }
        //tambahanE
        //Debug.Log("12. bacaca");

        LiftControl interact = objName.GetComponent<LiftControl>();
        if (interact.isUp)
        {
            //Debug.Log("12. bacaca2");

            if (interact.gameObject.name == executor.waitingKompName)
            {
                if (interact.scAnim.norm_time > 0.7f)
                {
                    executor.NotifyInstructionProgress(InstructionData.InstructionTrigger.InteractComp);
                    executor.CompletedQuest(this);
                }
            }
        }
        else
        {
            //Debug.Log("12. bacaca3");

            if (interact.gameObject.name == executor.waitingKompName)
            {
                if (interact.scAnim.norm_time < 0.1f)
                {
                    executor.NotifyInstructionProgress(InstructionData.InstructionTrigger.InteractComp);
                    executor.CompletedQuest(this);
                }
            }
        }
        //executor.CompletedQuest(this);
        //tambahanE
        //Debug.Log("#NUM SPEC Khusus completed "+objName.name);
        //}
        //else if (comp_interact.state == ComponentInteraction.InstallState.Removed)
        //{
        //    executor.CompletedQuest(this);
        //}
    }
    private IEnumerator AnimationCall(GameObject komp)
    {
        if (komp.GetComponent<AnimationControllerDiagnostic>() != null)
        {
            if (komp.GetComponent<AnimationControllerDiagnostic>().anim != null)
            {
                komp.GetComponent<AnimationControllerDiagnostic>().open = isStatus;
            }
        }
        yield return new WaitForSeconds(1f);

    }
   
  
}
