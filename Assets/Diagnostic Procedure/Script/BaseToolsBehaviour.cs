using UnityEngine;

[RequireComponent(typeof(Collider))]
public abstract class BaseToolBehaviour : MonoBehaviour, ITools
{
    public enum Type
    {
        Tools,
        Component
    }
    public enum TestResult
    {
        None,
        Pass,
        Fail
    }

    public UseTools currentStep;
    public Type type_comp;
    public StepExecutor executor;
    public ComponentInteraction comp_interact;
    public GameObject target_location;
    protected Camera cam;
    protected bool isActive;
    public bool inHand;
    public bool alreadyTested;

    public string toolName;

    public void Initialize(UseTools step, StepExecutor exec)
    {
        currentStep = step;
        executor = exec;

        cam = Camera.main;

        Debug.Log("WER");
    }

    public abstract void Activate();
    public abstract void PickUp(GameObject tangan_kiri);
    public abstract void Drop(GameObject tangan_kiri);
    public abstract void Deactivate();
    public abstract void CheckInteraction();
    public abstract void ConnectComp(ComponentInteraction comp);
    public abstract void DisconnectComp();
    public void FinishTest(ComponentInteraction comp)
    {
        bool pass = comp.IsValueValid(); // logika teknis
        alreadyTested = true;
        if (pass)
        {
            executor.NotifyInstructionProgress(
                InstructionData.InstructionTrigger.UseTools
            );

            executor.NotifyTestResult(TestResult.Pass);
        }
        else
        {
            executor.NotifyTestResult(TestResult.Fail);
        }
    }

    public void ConnectComp()
    {
        throw new System.NotImplementedException();
    }
}
