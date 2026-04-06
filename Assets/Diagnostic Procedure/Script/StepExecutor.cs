using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Rendering;
using System.Linq;

public class StepExecutor : MonoBehaviour
{
    public static StepExecutor Instance;
    [Header("External Reference")]
    public QuestIndicator sc_indicator;
    public CameraControllerDiagnostic cameraController;
    public TodoListManager scTodo;
    [SerializeField] public DiagnosticProcedure currentProcedure;
    [SerializeField] public int currentIndex;
    [SerializeField] public ProcedureStep currentStep;
    public Animator animator;
    public static event System.Action OnStepCompletedEvent;
    [SerializeField] public string waitingToolName;
    [SerializeField] private UseTools waitingToolStep;

    [SerializeField] public string waitingKompName;
    [SerializeField] public GameObject waitingKomptarget;
    [SerializeField] public GameObject waitingKompChange;
    [SerializeField] public DragAndDrop3DStep waitingKompStep;
    [SerializeField] public InteractComponent waitingKompStepAnim;
    public AutoPath sc_autopath;
    [Header("Diagnostic Data")]
    public DiagnosticProcedure[] all_diagnostics;
    public DiagnosticProcedure diagnostics;

    [Header("UI Elements")]
    [Header("Button")]
    public GameObject close_button;

    [Header("Text")]
    public TextMeshProUGUI resultText;
    public GameObject info_name;
    public GameObject par_resultText;

    [Header("Indicators & Overlay")]
    public GameObject crosshair;
    public GameObject tooltips;

    [Header("Progress & Effects")]
    public InspectProgressUI sc_progres;
    public Volume global_vol;

    [Header("Real State")]
    public bool allTaskCompleted;
    public int total_step_completed;
    public string name_symptom;
    public bool hasUnlockedStep;
    public ProcedureStep step;


    private void Awake()
    {
        Instance = this;
        name_symptom = SymptomController.getCode;
        //name_symptom = "P0TEST";
        for (int i = 0; i < all_diagnostics.Length; i++)
        {
            if (all_diagnostics[i].obdCode == name_symptom)
            {
                diagnostics = all_diagnostics[i];
            }
        }
        SaveData.Instance.LoadQuestDataFromPrefs();//mati sementara buat cek
        SaveData.Instance.LoadSpawnedObjects();//mati sementara buat cek
    }
    private void Start()
    {
        AllStepCompleted();
    }
    public void StartProcedure(DiagnosticProcedure procedure)
    {
        currentProcedure = procedure;
        currentIndex = GetFirstUncompletedIndex();
        QuestIndicator.isShow = false;
        StartCurrentStep();
    }

    void StartCurrentStep()
    {
        if (currentIndex >= currentProcedure.steps.Count)
        {
            QuestIndicator.isShow = false;

            return;
        }

        currentStep = currentProcedure.steps[currentIndex];
        currentStep.currentSubIndex = -1;
        currentStep.StartStep(this);
        SetPointNav();
        GetPositionIndicator();
        QuestIndicator.isShow = !currentProcedure.DiagnosticCompleted;
        if (!currentStep.isCompletedStep)
        {
            ShowInstruction();
        }
    }

    public void OnStepCompleted(ProcedureStep step)
    {
        foreach (var mainStep in currentProcedure.steps)//cek step dari diagnostic 
        {
            for (int i = 0; i < mainStep.subSteps.Count; i++)//cek apakah step ini ada step yang terkunci gak
            {
                if (mainStep.subSteps[i].unlockSteps.Count != 0)//ini ada step terkunci
                {
                    var parent_unlocked = FindParentStep(mainStep.subSteps[i].unlockSteps[0], step);

                    if (parent_unlocked != null)
                    {
                        hasUnlockedStep = true;
                        TodoListManager.Instance.SetInstruction(mainStep.subSteps[i].unlockSteps[0]);
                        step.isCompletedStep = true;
                        parent_unlocked.OnSubStepCompleted(step);
                        return;
                    }
                }
                else//ini gada step terkunci
                {

                    var parent = FindParentStep(mainStep, step);

                    if (parent != null)
                    {
                        step.isCompletedStep = true;
                        parent.OnSubStepCompleted(step);
                        return;
                    }

                }
            }
        }
        if (!hasUnlockedStep)
        {
            currentStep.isCompletedStep = true;
            currentProcedure.QuestCompleted[currentIndex] = true;
            TodoListManager.Instance.AnimationComplete();
            OnStepCompletedEvent?.Invoke();
            AllStepCompleted();

            if (currentIndex < currentProcedure.QuestCompleted.Length - 1)
            {
                currentIndex++;
                StartCurrentStep();
            }
            else
            {
                QuestIndicator.isShow = false;
                sc_autopath.target = sc_autopath.nav_pos[4];
                StartCoroutine(RaycastInteractor.Instance.DelayNotification
                    (RaycastInteractor.Instance.panelCompleted, 4));

            }
        }

        hasUnlockedStep = false;

        // Jika tidak punya parent berarti ini MAIN STEP

        TodoListManager.Instance.UpdateInstructions();

    }
    ProcedureStep FindParentStep(ProcedureStep parent, ProcedureStep target)
    {
        if (parent.subSteps == null) return null;

        foreach (var sub in parent.subSteps)
        {
            if (sub == target)
                return parent;

            var result = FindParentStep(sub, target);
            if (result != null)
                return result;
        }

        return null;
    }


    public void CompletedQuest(ProcedureStep curr_step) //ini untuk cek lagi apakah quest sudah terselesaikan
    {
        Debug.Log("StepExecutor-199 "+curr_step.stepName);
        OnStepCompleted(curr_step);
    }
    public void GetPositionIndicator()
    {
        if (currentStep.subSteps.Count == 0)
        {
            if (!currentStep.isCompletedStep)
            {
                sc_indicator.target = GameObject.Find(currentStep.location_name).transform;
            }
        }
        else
        {
            if (currentStep.currentSubIndex != -1)
            {
                if (!currentStep.subSteps[currentStep.currentSubIndex].isCompletedStep)
                {
                    sc_indicator.target = GameObject.Find(currentStep.subSteps[currentStep.currentSubIndex].location_name).transform;

                }
            }
        }
    }
    public void AllStepCompleted()//cek smua task dalam kondisi selesai
    {
        bool isCompleted = true;
        for (int i = 0; i < currentProcedure.QuestCompleted.Length; i++)
        {
            if (!currentProcedure.QuestCompleted[i])
            {
                isCompleted = false;
            }
        }
        allTaskCompleted = isCompleted;
        diagnostics.DiagnosticCompleted = allTaskCompleted;
        if (allTaskCompleted)
        {
            sc_autopath.target = sc_autopath.nav_pos[4];
        }
    }

    void ShowInstruction()
    {
        InstructionData current = currentStep.GetCurrentInstruction();

        if (current == null)
        {
            return;
        }
        var marker = QuestIndicator.Instance.Get(currentStep.instructionText[currentStep.index].markerID);
        if (marker != null)
        {
            sc_indicator.target = marker.transform;
        }

    }

    // ====== Event-Driven Interaction System ======
    public void RegisterSpawnedTool(GameObject obj)
    {
        BaseToolBehaviour tool = obj.GetComponent<BaseToolBehaviour>();

        if (tool != null && waitingToolStep is UseTools step)
        {
            tool.Initialize(step, this);
        }
    }

    // 🔥 DIPANGGIL GAMEPLAY
    public void NotifyInstructionProgress(InstructionData.InstructionTrigger trigger)
    {
        if (currentStep == null)
            return;
        ProcedureStep activeStep = currentStep.GetActiveStep();
        if (activeStep == null)
            return;
        bool done = activeStep.TryCompleteInstruction(trigger);
        Debug.Log("StepExecutor-261 ");
        if (done)
        {
            ShowInstruction();
        }
        // 🔥 GAK PERLU total_step_completed++
        int completed = currentStep.GetCompletedInstructionCount();
        int total = currentStep.GetTotalInstructionCount();

        Debug.Log("#Progress => Completed: "+completed+" Total: "+total);
        TodoListManager.Instance.UpdateInstructions();
    }

  
    public void OnObjectClicked(string objName)
    {
        currentStep?.OnObjectClicked(objName, this);
    }
    public void WaitingSpawn(string name_komp, GameObject target, UseTools tools)
    {
        waitingToolName = name_komp;
        waitingToolStep = tools;
        waitingKomptarget = target;

        waitingKomptarget.GetComponent<ComponentInteraction>().thisActive = true;
    }


    public void RegisterSpawnedTool(BaseToolBehaviour tool)
    {
        if (tool.toolName == waitingToolName)
        {
            //Debug.Log($"🔗 Tool {tool.toolName} aktif dan sesuai dengan step.");
            tool.executor = this;
            tool.currentStep = waitingToolStep;
        }
        else
        {
            //Debug.Log($"⚠️ Tool {tool.toolName} di-spawn tapi tidak diperlukan untuk step ini.");
        }
    }
    public void WaitingKomp(string name_komp, GameObject target, DragAndDrop3DStep komp_)
    {
        waitingKompName = name_komp;
        waitingKomptarget = target;
        waitingKompChange = target.GetComponent<ComponentInteraction>().good_comp;
        waitingKompStep = komp_;
        if (!komp_.isCompletedStep)
        {
            waitingKomptarget.GetComponent<ComponentInteraction>().thisActive = true;
        }

        if (currentStep.stepType == "change")
        {
            waitingKomptarget.GetComponent<ComponentInteraction>().condition = ComponentInteraction.StateComponent.Change;
        }
        else if (currentStep.stepType == "check")
        {
            waitingKomptarget.GetComponent<ComponentInteraction>().condition = ComponentInteraction.StateComponent.Check;

        }
        else if (currentStep.stepType == "testing")
        {
            waitingKomptarget.GetComponent<ComponentInteraction>().condition = ComponentInteraction.StateComponent.Testing;

        }

    }
    public void WaitingKompAnim(string name_komp, GameObject target, InteractComponent komp_)
    {
        waitingKompName = name_komp;
        waitingKomptarget = target;
        waitingKompStepAnim = komp_;

    }

    public void OnHold(GameObject from)
    {
        if (currentStep == null) return;

        ProcedureStep activeStep = currentStep.GetActiveStep();
        step = activeStep;
        if (activeStep.location_name == from.name)
        {
            activeStep.OnHold(from, this);
            Debug.Log("Active Step: " + activeStep.name);
        }
    }

    public void OnObjectDropped(string from, string to)
    {
        currentStep?.OnObjectDropped(from, to, this);
    }

    public void OnKnobRotated(string objName, float angle)
    {
        currentStep?.OnKnobRotated(objName, angle, this);
    }

    public void OnUIButtonPressed(string obj_name)
    {
        currentStep?.OnUIButtonPressed(obj_name, this);
    }

    public void OnScanComponent(string objName)
    {
        currentStep?.OnScanComponent(objName, this);
    }

    public void NotifyToolUsed(BaseToolBehaviour tool, ComponentInteraction target)
    {
        if (currentStep == null) return;
        Debug.Log("#INI GMNA 112");
        ProcedureStep activeStep = currentStep.GetActiveStep();
        step = activeStep;
        // Pastikan step ini adalah UseTools
        if (waitingToolStep is UseTools useToolStep)
        {
            useToolStep.OnNotifyToolInteraction(
                tool.toolName,
                target,
                this
            );
        }
    }

    int GetFirstUncompletedIndex()
    {
        if (currentProcedure == null || currentProcedure.QuestCompleted == null)
            return 0;

        for (int i = 0; i < currentProcedure.QuestCompleted.Length; i++)
        {
            if (!currentProcedure.QuestCompleted[i])
                return i;
        }

        // kalau semua sudah selesai
        return currentProcedure.QuestCompleted.Length;
    }

    public float resultShowDuration = 2f;
    Coroutine resultRoutine;
    public void NotifyTestResult(BaseToolBehaviour.TestResult result)
    {
        if (resultRoutine != null)
            StopCoroutine(resultRoutine);

        resultRoutine = StartCoroutine(
            ShowResultTemporarily(result)
        );
    }
    IEnumerator ShowResultTemporarily(BaseToolBehaviour.TestResult result)
    {
        // TAMPILKAN
        par_resultText.SetActive(true);
        resultText.gameObject.SetActive(true);

        if (result == BaseToolBehaviour.TestResult.Pass)
        {
            resultText.text = "Result: PASS";
            resultText.color = Color.green;
        }
        else if (result == BaseToolBehaviour.TestResult.Fail)
        {
            resultText.text = "Result: FAIL";
            resultText.color = Color.red;
        }

        // TUNGGU
        yield return new WaitForSeconds(resultShowDuration);

        // SEMBUNYIKAN
        resultText.gameObject.SetActive(false);
        par_resultText.SetActive(false);

    }
    public void SaveData_()
    {
        SaveData.Instance.SaveAllQuests(diagnostics.steps.ToList(), diagnostics);
    }
    public void ResetScene()
    {
        currentIndex = 0;
        for (int i = 0; i < diagnostics.QuestCompleted.Length; i++)
        {
            diagnostics.QuestCompleted[i] = false;
        }

        for (int i = 0; i < diagnostics.QuestCompleted.Length; i++)
        {
            diagnostics.steps[i].isCompletedStep = false;
        }
    }
    public void SetPointNav()
    {
        foreach (var pos in sc_autopath.nav_pos)
        {
            if (pos.name == currentStep.point_nav.ToString())
            {
                sc_autopath.target = pos;
            }
        }
    }

}
