using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Procedure/Steps/Drag and Drop 3D Step")]
public class DragAndDrop3DStep : ProcedureStep
{
    [Header("Drag Drop Interaction")]
    public string draggableObjectName;   // Nama objek yang bisa di-drag
    public string dropTargetName;        // Nama target tempat dijatuhkan
    [Header("Debugging")]
    public bool isInstall;
    public bool cek;
    public override void OnStartMainStep(StepExecutor executor)
    {
        GameObject target = GameObject.Find(dropTargetName);
        executor.WaitingKomp(draggableObjectName, target, this);
        Debug.Log("DragDropComponent-17=>baca gak ini");
        ComponentInteraction comp_int = target.GetComponent<ComponentInteraction>();
        comp_int.condition = ComponentInteraction.StateComponent.Change;
        if (comp_int.real_diagnosis != ComponentInteraction.Diagnosis.Broken)
        {
            comp_int.real_diagnosis = ComponentInteraction.Diagnosis.Broken;
            comp_int.current_diagnosis = comp_int.real_diagnosis;//nentuin diagnosis
        }
    }

    public override void OnHold(GameObject objName, StepExecutor executor)
    {
     
        if (objName != null)
        {
            executor.StartCoroutine(AnimationCall(objName));
        }
       
        if (isInstall)//untuk bisa nyelesaikan stepnya instal => untuk instruction text
        {
            executor.NotifyInstructionProgress(InstructionData.InstructionTrigger.Installed);
            Debug.Log("DragDropComponent.cs-38 KEBACA");
        }
        else//untuk bisa nyelesaikan stepnya remove => untuk instruction text
        {
            executor.NotifyInstructionProgress(InstructionData.InstructionTrigger.Removed);
            Debug.Log("DragDropComponent.cs-43");

        }
        CompleteStep(executor);
        //executor.OnStepCompleted(this);
    }
    private IEnumerator AnimationCall(GameObject komp)
    {
        if (komp.GetComponent<ComponentInteraction>() != null)
        {
            if (komp.GetComponent<ComponentInteraction>().anim != null)
                komp.GetComponent<ComponentInteraction>().anim.open = cek;
        }
        yield return new WaitForSeconds(1f);
    }
}
