    using UnityEngine;
using System;
using System.Collections.Generic;
[System.Serializable]
public class InstructionData
{
    [TextArea]
    public string instructionText;
    public MarkerLocation markerID;
    public enum InstructionTrigger
    {
        None,
        Removed,
        PutInCabinet,
        TakeFromCabinet,
        Installed,
        TakeTools,
        UseTools,
        IsToolFinished,
        PutTools,
        InteractComp
    }
    public InstructionTrigger completeBy;
}

public enum PointNavigation
{
    Depan, GasCap, Exhaust, Canister
}
public abstract class ProcedureStep : ScriptableObject
{

    public List<ProcedureStep> subSteps;
    public List<InstructionData> instructionText;
    [Header("Data Step")]
    public string stepName;
    public string stringPosition;
    public string location_name;
    public string stepType;
    public string startAnimation;
    [Header("Unlock Step")]
    public List<ProcedureStep> unlockSteps;

    [Header("Status Step")]
    public bool isCompletedStep;
    public bool isUnlocked;
    public int currentSubIndex = -1;
    public int index = -1;
    private StepExecutor executorRef;
    [Header("Arah Tujuan Step")]
    public PointNavigation point_nav;//untuk arah path line

    public virtual void StartStep(StepExecutor executor)
    {
        executorRef = executor;
        index = 0;
       
        // SUBSTEP CHECK
        if (subSteps != null && subSteps.Count > 0)
        {
            currentSubIndex = 0;
            //Debug.Log("()()()=> khusus nomor sub index awal " + currentSubIndex + " sama step " + stepName);

            if (!subSteps[currentSubIndex]. isCompletedStep)
            {
                //Debug.Log($"▶️ Mulai substep: {subSteps[currentSubIndex].stepName}");
                subSteps[currentSubIndex].OnStartMainStep(executor);
                //Debug.Log("()()()=> khusus nomor sub index dalam if sub " + currentSubIndex + " sama step " + stepName);

            }
            else
            {
                OnSubStepCompleted(this);
                //Debug.Log("()()()=> khusus nomor sub index dalam if main " + currentSubIndex + " sama step " + stepName);

            }
            //Debug.Log("()()()=> khusus nomor sub index mid " + currentSubIndex + " sama step " + stepName);

        }
        else
        {
            OnStartMainStep(executor);
        }

    }
    public abstract void OnStartMainStep(StepExecutor executor);
 
    // Ketika substep selesai, lanjut ke berikutnya
    public void OnSubStepCompleted(ProcedureStep completed)
    {
        currentSubIndex++;
        if (currentSubIndex < subSteps.Count)
        {
            //Debug.Log($"➡️ Lanjut ke substep berikutnya: {subSteps[currentSubIndex].stepName}");
            if (!subSteps[currentSubIndex].isCompletedStep)
            {
                executorRef.sc_indicator.target = GameObject.Find(subSteps[currentSubIndex].location_name).transform;

            }
            subSteps[currentSubIndex].StartStep(executorRef);
            //TodoListManager.Instance.UpdateInstructions();

        }
        else
        {
            CompleteStep(executorRef);
        }
    }

   
    // Dipanggil ketika step selesai
    public virtual void CompleteStep(StepExecutor executor)
    {
        isCompletedStep = true;
        // Unlock step tertentu
        if (unlockSteps != null)
        {
            foreach (var step in unlockSteps)
            {
                step.isUnlocked = false;//sementara, untuk debug aja
                step.currentSubIndex = 0;//sementara, untuk debug aja

                if (!step.isUnlocked)
                {
                    TodoListManager.Instance.SpawnLockStepInstruction(step);
                    step.isUnlocked = true;
                    step.StartStep(executor);
                }
            }
        }
        Debug.Log("ProcedurStep-127=>");
        executor.CompletedQuest(this);
    }

    public virtual void OnHold(GameObject objName, StepExecutor executor) { }
    public virtual void OnObjectClicked(string objName, StepExecutor executor) { }
    public virtual void OnObjectDropped(string from, string to, StepExecutor executor) { }
    public virtual void OnKnobRotated(string objName, float angle, StepExecutor executor) { }
    public virtual void OnUIButtonPressed(string obj_name, StepExecutor executor) { }
    public virtual void OnScanComponent(string objName, StepExecutor executor) { }
    public virtual void OnNotifyToolInteraction(string toolName, GameObject target, StepExecutor executor) { }

    public void ResetStep()
    {
        index = 0;
    }

    public InstructionData GetCurrentInstruction()
    {
        if (index >= instructionText.Count)
            return null;

        return instructionText[index];
    }

    public bool TryCompleteInstruction(InstructionData.InstructionTrigger trigger)
    {
        InstructionData current = GetCurrentInstruction();
        if (current == null)
            return false;
        Debug.Log("ProcedurStep-161 " + index+ " nama step "+stepName);

        if (current.completeBy == trigger)
        {
            Debug.Log("ProcedurStep-165 " + index + " nama step " + stepName);

            if (index < instructionText.Count)
            {
                index++;
                Debug.Log("ProcedurStep-170 " + index + " nama step " + stepName);
            }
            else
            {
                isCompletedStep = true;
            }
            return true;
        }

        return false;
    }

    public bool IsFinished()
    {
        return index >= instructionText.Count;
    }
    public ProcedureStep GetActiveStep()
    {
        if (subSteps != null &&
            subSteps.Count > 0 &&
            currentSubIndex >= 0 &&
            currentSubIndex < subSteps.Count)
        {
            return subSteps[currentSubIndex].GetActiveStep();
        }

        return this;
    }
    public List<string> GetAllInstructions()
    {
        List<string> result = new List<string>();

        if (instructionText != null)
        {
            foreach (var ins in instructionText)
            {
                result.Add(ins.instructionText);
            }
        }

        if (subSteps != null)
        {
            foreach (var sub in subSteps)
            {
                result.AddRange(sub.GetAllInstructions());
            }
        }

        return result;
    }

    public int GetCompletedInstructionCount()
    {
        int total = Mathf.Max(index, 0);

        if (subSteps != null && subSteps.Count > 0)
        {
            for (int i = 0; i < subSteps.Count; i++)
            {
                if (i < currentSubIndex)
                {
                    total += subSteps[i].GetTotalInstructionCount();
                }
                else if (i == currentSubIndex)
                {
                    total += subSteps[i].GetCompletedInstructionCount();
                }
            }
        }

        return total;
    }
    public int GetTotalInstructionCount()
    {
        int total = instructionText != null ? instructionText.Count : 0;

        if (subSteps != null)
        {
            foreach (var sub in subSteps)
            {
                total += sub.GetTotalInstructionCount();
            }
        }

        return total;
    }
}
