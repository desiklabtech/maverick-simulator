using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Procedure/Steps/Use Tool Step")]
public class UseTools : ProcedureStep
{
    [Header("Use Tool Step")]
    public string requiredToolName;
    public string targetName;

    public override void OnStartMainStep(StepExecutor exec)
    {
        GameObject target = GameObject.Find(targetName);
        exec.WaitingSpawn(requiredToolName, target, this);


        ComponentInteraction comp_interact = target.GetComponent<ComponentInteraction>();
        comp_interact.condition = ComponentInteraction.StateComponent.Testing; 
        comp_interact.real_diagnosis = ComponentInteraction.Diagnosis.Testing; 
        comp_interact.current_diagnosis = ComponentInteraction.Diagnosis.Testing; 
        Debug.Log("==> AILAH WOI " + comp_interact.current_diagnosis.ToString());
    }

    public void OnNotifyToolInteraction(string toolName, ComponentInteraction target, StepExecutor exec)
    {
        if (toolName == requiredToolName && (target.name == targetName))
        {
            Debug.Log($"✅ Step selesai dengan {toolName}");
           
            CompleteStep(exec);
        }
    }
   
    //public override void OnStartMainStep(StepExecutor executor)
    //{
    //    throw new System.NotImplementedException();
    //}
}

