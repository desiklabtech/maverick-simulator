using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

[System.Serializable]
public struct QuestsString
{
    public string indexPos;
    public string stepText;
    public string currentInstruction;
    public string[] allInstructions;
    public string allInstructions_inSingle;
}
public class TodoListManager : MonoBehaviour
{
    public static TodoListManager Instance;
    public StepExecutor scStep;
    [Space]
    public GameObject prefabProcedures;
    public GameObject prefabParentProcedures;
    public GameObject parentProcedures;

    [Space]
    [Header("Hint Component Position")]
    public Camera cam;
    public RectTransform positionMark;
    private Transform targetComp;
    public float edgePadding = 40f;
    public Outline[] _outlines;
    public Dictionary<string, Outline> questLookup;
    [Space]
    [Header("Lock On Workshop Mode")]
    public bool isLockOn_;
    public int indexFromRaycast;
    public int current_ProcedureIndex;
    public int[] currentIndex;
    public List<int> current_LockOnIndexes;
    [Space]
    public List<GameObject> _proceduresGO;
    public List<GameObject> _proceduresParGO;
    public List<ProcedureHandler> _proceduresPH;
    [Space]
    [SerializeField] public QuestsString singleQuest;
    [SerializeField] public QuestsString[] allQuest;
    public string text_cek;
    public string text_cek1;
    public int total_instruction = 0;
    public GameObject procedure_unlocked;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        InitiateInstructions();
        UpdateInstructions();

        questLookup = new Dictionary<string, Outline>();
        foreach (Outline panel in _outlines)
        {
            questLookup.Add(panel.name, panel);
        }
        indexFromRaycast = -1;
    }
    private void Update()
    {

    }

    public void GetInstructionsLockOn()//gadipake
    {
        if (scStep.diagnostics == null)
            return;

        //setting instruksi procedure
        singleQuest.stepText = scStep.diagnostics.procedureSteps[current_ProcedureIndex].instructionText;

        //setting instruksi to do yang lagi jalan
        if (scStep.diagnostics.steps[current_ProcedureIndex].instructionText.Count != 0)
        {
            singleQuest.currentInstruction = scStep.diagnostics.steps[current_ProcedureIndex].
                        instructionText[scStep.diagnostics.steps[current_ProcedureIndex].index].instructionText;
        }

        //setting semua instruksi to do 

        singleQuest.allInstructions = new string[scStep.diagnostics.steps[current_ProcedureIndex].instructionText.Count];
        for (int j = 0; j < singleQuest.allInstructions.Length; j++)
        {
            singleQuest.allInstructions[j] = scStep.diagnostics.steps[current_ProcedureIndex].instructionText[j].instructionText;
        }
    }

    void OnQuestSelected(string objectName)
    {
        Debug.Log("12. baca");
        //StartCoroutine(ShowOutlineWorkshop(objectName));//hint highlight komponen
        StartCoroutine(ShowPositionComp(objectName));//hint mark echo komponen
    }

    public IEnumerator ShowOutlineWorkshop(string objectName)
    {
        if (questLookup.TryGetValue(objectName, out Outline target))
        {
            target.enabled = true;
        }
        yield return new WaitForSeconds(2f);
        target.enabled = false;
    }

    public IEnumerator ShowPositionComp(string objectName)
    {
        if (questLookup.TryGetValue(objectName, out Outline target))
        {
            targetComp = target.transform;
        }
        else
        {
            yield break;
        }

        positionMark.gameObject.SetActive(true);
        Animator animEcho = positionMark.GetComponent<Animator>();
        for (int i = 0; i < _proceduresPH.Count; i++)
        {
            _proceduresPH[i].btnNavigate.interactable = false;
        }

        animEcho.SetFloat("speed", 0.5f);
        animEcho.Play("echo_effect", 0, 0f);

        float duration = 1.5f;
        float timer = 0f;

        while (timer < duration)
        {
            if (targetComp == null)
                break;

            Vector3 screenPos = cam.WorldToScreenPoint(targetComp.position);
            bool isBehind = screenPos.z < 0;

            if (isBehind)
            {
                screenPos.x = Screen.width - screenPos.x;
                screenPos.y = Screen.height - screenPos.y;
                screenPos.z = 0;
            }

            float x = Mathf.Clamp(screenPos.x, edgePadding, Screen.width - edgePadding);
            float y = Mathf.Clamp(screenPos.y, edgePadding, Screen.height - edgePadding);

            positionMark.position = new Vector2(x, y);

            timer += Time.deltaTime;
            yield return null; // update tiap frame
        }

        for (int i = 0; i < _proceduresPH.Count; i++)
        {
            if (!_proceduresPH[i].isProcedureCompleted)
            {
                _proceduresPH[i].btnNavigate.interactable = true;
            }
        }
        positionMark.gameObject.SetActive(false);
    }

    public void CompletedProcedure()
    {
        for (int i = 0; i < current_LockOnIndexes.Count; i++)
        {
            _proceduresPH[current_LockOnIndexes[i]].isProcedureCompleted = true;
            _proceduresPH[current_LockOnIndexes[i]].transform.GetChild(0).GetChild(1).GetComponent<Button>().interactable = false;
            _proceduresGO[current_LockOnIndexes[i]].GetComponent<Image>().color = new Color(1, 1, 1, 0.2f);
            _proceduresPH[current_LockOnIndexes[i]]._checklist.SetActive(true);
            _proceduresGO[current_LockOnIndexes[i]].transform.SetAsLastSibling();
        }
    }

    public void AnimationComplete()
    {
        _proceduresPH[current_LockOnIndexes[0]].animComplete.SetFloat("speed", 0.5f);
        _proceduresPH[current_LockOnIndexes[0]].animComplete.Play("quest_complete2", 0, 0f);
    }

    public List<int> CheckCompNameQuest(string compName)
    {
        List<int> matchedIndexes = new List<int>();
        List<int> notCompletedIndexes = new List<int>();

        for (int i = 0; i < allQuest.Length; i++)
        {
            if (allQuest[i].indexPos == compName)
            {
                matchedIndexes.Add(i);

                if (!_proceduresPH[i].isProcedureCompleted)
                {
                    notCompletedIndexes.Add(i);
                }
            }
        }

        int count = matchedIndexes.Count;

        if (count == 0)
            return new List<int>();

        if (count == 1)
        {
            return matchedIndexes;
        }

        if (notCompletedIndexes.Count > 0)
        {
            // Ambil hanya yang paling atas yang belum selesai
            return new List<int> { notCompletedIndexes[0] };
        }
        else
        {
            // Kalau semua sudah selesai return semuanya
            return matchedIndexes;
        }
    }

    public void DisableQuestHover(bool isLock)
    {
        for (int i = 0; i < _proceduresGO.Count; i++)
        {
            _proceduresGO[i].GetComponent<EventTrigger>().enabled = !isLock;
        }
    }

    //<============ SHOW ALL INSTRUCTIONS SETTINGS ============>
    public void InitiateInstructions()
    {
        if (scStep == null || scStep.currentProcedure == null)
            return;

        allQuest = new QuestsString[scStep.currentProcedure.steps.Count];
        for (int i = 0; i < allQuest.Length; i++)
        {
            GameObject ParentItemGO = Instantiate(prefabParentProcedures, parentProcedures.transform);
            GameObject itemGO = Instantiate(prefabProcedures, ParentItemGO.transform);
            ProcedureHandler itemPH = itemGO.GetComponent<ProcedureHandler>();
            _proceduresGO.Add(itemGO);
            _proceduresParGO.Add(ParentItemGO);
            _proceduresPH.Add(itemPH);

            string stringIndex = scStep.diagnostics.steps[i].stringPosition;
            _proceduresPH[i].btnNavigate.onClick.AddListener(() => OnQuestSelected(stringIndex));
        }

        for (int i = 0; i < allQuest.Length; i++)
        {
            if (scStep.currentProcedure.steps[i].isCompletedStep)
            {
                _proceduresPH[i].isProcedureCompleted = true;
                _proceduresPH[i].transform.GetChild(0).GetChild(1).GetComponent<Button>().interactable = false;
                _proceduresGO[i].GetComponent<Image>().color = new Color(1, 1, 1, 0.2f);
                _proceduresPH[i]._checklist.SetActive(true);
                _proceduresGO[i].transform.SetAsLastSibling();
            }
            else
            {
                _proceduresPH[i]._checklist.SetActive(false);
            }
        }
    }
    //public void InitiateInstructions()
    //{
    //    if (scQuest == null || scQuest.diagnostics == null)
    //        return;

    //    allQuest = new QuestsString[scQuest.diagnostics.steps.Count];
    //    for (int i = 0; i < allQuest.Length; i++)
    //    {
    //        GameObject itemGO = Instantiate(prefabProcedures, parentProcedures.transform);
    //        ProcedureHandler itemPH = itemGO.GetComponent<ProcedureHandler>();
    //        _proceduresGO.Add(itemGO);
    //        _proceduresPH.Add(itemPH);

    //        string stringIndex = scQuest.diagnostics.steps[i].stringPosition;
    //        itemPH.btnNavigate.onClick.AddListener(() => OnQuestSelected(stringIndex));
    //    }

    //    for (int i = 0; i < allQuest.Length; i++)
    //    {
    //        if (scQuest.diagnostics.steps[i].isCompletedStep)
    //        {
    //            _proceduresPH[i].isProcedureCompleted = true;
    //            _proceduresPH[i].transform.GetChild(0).GetChild(1).GetComponent<Button>().interactable = false;
    //            _proceduresGO[i].GetComponent<Image>().color = new Color(1, 1, 1, 0.2f);
    //            _proceduresPH[i]._checklist.SetActive(true);
    //            _proceduresGO[i].transform.SetAsLastSibling();
    //        }
    //        else
    //        {
    //            _proceduresPH[i]._checklist.SetActive(false);
    //        }
    //    }
    //}

    public void UpdateInstructions()
    {
        if (scStep == null || scStep.currentProcedure == null)
            return;

        DiagnosticProcedure runningProcedure = scStep.currentProcedure;

        allQuest = new QuestsString[runningProcedure.steps.Count];
        for (int i = 0; i < allQuest.Length; i++)
        {
            //setting indexpos
            string posIndex;
            posIndex = runningProcedure.steps[i].stringPosition;
            allQuest[i].indexPos = posIndex;

            string textProcedure;
            //setting instruksi procedure
            if (runningProcedure.steps[i].isCompletedStep)//untuk induk teks instruction => procedure step.instructoin
            {
                textProcedure = "<s>" + runningProcedure.procedureSteps[i].instructionText + "</s>";
            }
            else
            {
                textProcedure = runningProcedure.procedureSteps[i].instructionText;
            }
            allQuest[i].stepText = textProcedure;

            //setting instruksi to do yang lagi jalan
            GetChildInstructionStep();

            //setting semua instruksi to do 
            GetInstructionFromStep();


        }
        SettingUIInstructions();
    }
    public void GetChildInstructionStep()
    {
        DiagnosticProcedure runningProcedure = scStep.currentProcedure;
        currentIndex = new int[allQuest.Length];
        for (int i = 0; i < allQuest.Length; i++)
        {
            currentIndex[i] = runningProcedure.steps[i].GetCompletedInstructionCount();
            //currentIndex = StepExecutor.Instance.total_step_completed;

            var allInstructions = runningProcedure.steps[i].GetAllInstructions();

            if (allInstructions.Count == 0)
                continue;

            if (current_LockOnIndexes.Count != 0 && i == current_LockOnIndexes[0])
            {
                int safeIndex = Mathf.Clamp(currentIndex[i], 0, allInstructions.Count - 1);

                string tempCurrent = allInstructions[safeIndex];


                if (!runningProcedure.steps[i].isCompletedStep)
                {
                    allQuest[i].currentInstruction = tempCurrent;
                }
                else
                {
                    allQuest[i].currentInstruction = "<s>" + tempCurrent + "</s>";
                }

            }
            else
            {
                if (runningProcedure.QuestCompleted[i])
                {
                    allQuest[i].currentInstruction =
                        "<s>" + allInstructions[^1] + "</s>";
                }
                else
                {
                    allQuest[i].currentInstruction =
                        allInstructions[0];
                }
            }
        }
    }
    //public void GetChildInstructionStep()
    //{
    //    DiagnosticProcedure runningProcedure = scStep.currentProcedure;
    //    for (int i = 0; i < allQuest.Length; i++)
    //    {
    //        currentIndex = runningProcedure.steps[i].index;
    //        if (current_LockOnIndexes.Count != 0)
    //        {
    //            if (i == current_LockOnIndexes[0])
    //            {
    //                string tempCurrent;
    //                tempCurrent = runningProcedure.steps[i].instructionText[runningProcedure.steps[i].index].instructionText;
    //                if (!runningProcedure.steps[i].isCompletedStep)
    //                {
    //                    allQuest[i].currentInstruction = tempCurrent;
    //                }
    //                else
    //                {
    //                    allQuest[i].currentInstruction = "<s>" + tempCurrent + "</s>";//coret task terakhir
    //                }
    //            }
    //            else
    //            {
    //                if (runningProcedure.QuestCompleted[i])
    //                {//kalo task sudah selesai, current ambil yang terakhir
    //                    allQuest[i].currentInstruction = "<s>" +
    //                        runningProcedure.steps[i].instructionText[^1].instructionText
    //                        + "</s>";
    //                }
    //                else
    //                {//kalo task belum selesai, current ambil yang pertama
    //                    if (runningProcedure.steps[i].instructionText.Count != 0)
    //                    {
    //                        allQuest[i].currentInstruction =
    //                                              runningProcedure.steps[i].instructionText[0].instructionText;
    //                    }
    //                }
    //            }
    //        }
    //        else
    //        {
    //            if (runningProcedure.QuestCompleted[i])
    //            {//kalo task sudah selesai, current ambil yang terakhir
    //                allQuest[i].currentInstruction = "<s>" +
    //                    runningProcedure.steps[i].instructionText[^1].instructionText
    //                    + "</s>";
    //            }
    //            else
    //            {//kalo task belum selesai, current ambil yang pertama
    //                if (runningProcedure.steps[i].instructionText.Count != 0)
    //                {
    //                    allQuest[i].currentInstruction =
    //                                          runningProcedure.steps[i].instructionText[0].instructionText;
    //                }
    //            }
    //        }
    //    }
    //}
    public void GetInstructionFromStep()
    {
        DiagnosticProcedure runningProcedure = scStep.currentProcedure;

        for (int i = 0; i < allQuest.Length; i++)
        {
            string finalText = "";

            var allInstructions = runningProcedure.steps[i].GetAllInstructions();
            allQuest[i].allInstructions = allInstructions.ToArray();
            for (int j = 0; j < allInstructions.Count; j++)
            {
                string instruction = allQuest[i].allInstructions[j];

                if (runningProcedure.steps[i].isCompletedStep)
                {
                    finalText += "<s>• " + instruction + "</s>\n";
                    Debug.Log("TodoListManager-397" + instruction);

                }
                else
                {
                    if (j < currentIndex[i])
                    {
                        finalText += "<s>• " + instruction + "</s>\n";
                        Debug.Log("TodoListManager-405" + instruction);

                    }
                    else
                    {
                        finalText += "• " + instruction + "\n";
                        Debug.Log("TodoListManager-411" + instruction);

                    }
                }
               
            }
            allQuest[i].allInstructions_inSingle = finalText;
            text_cek = finalText;
        }
    }
    public void SettingUIInstructions()
    {
        DiagnosticProcedure runningProcedure = scStep.currentProcedure;

        for (int i = 0; i < _proceduresGO.Count; i++)
        {
            ProcedureHandler itemPH = _proceduresGO[i].GetComponent<ProcedureHandler>();
            itemPH.txtProcedure.text = allQuest[i].stepText;

            //setting instruksi to do yang lagi jalan
            itemPH.singleTMP.text = allQuest[i].currentInstruction;

            //setting semua instruksi to do 
            for (int j = 0; j < allQuest[i].allInstructions.Length; j++)//setting text instuction
            {
                itemPH.multipleInstructions.transform.GetChild(0).GetChild(0).
                    GetChild(0).GetComponent<TextMeshProUGUI>().text = allQuest[i].allInstructions_inSingle;
            }

            //itemPH.isProcedureCompleted = scQuest.diagnostics.steps[i].isCompletedStep;
            if (runningProcedure.steps[i].isCompletedStep)
            {
                CompletedProcedure();
            }
        }
    }

    public void LockingOn(bool isLockOn)
    {
        isLockOn_ = isLockOn;
        for (int i = 0; i < _proceduresParGO.Count; i++)
        {
            if (isLockOn)
            {
                bool isIncluded = current_LockOnIndexes.Contains(i);
                if (isIncluded)
                {
                    _proceduresParGO[i].gameObject.SetActive(true);

                    //_proceduresParGO[i]
                    //    .transform.GetChild(0)
                    //    .GetChild(1)
                    //    .GetComponent<Button>().interactable = false;
                }
                else
                {
                    _proceduresParGO[i].gameObject.SetActive(false);
                }
            }
            else
            {
                _proceduresParGO[i].gameObject.SetActive(true);
                //if (!_proceduresPH[i].isProcedureCompleted)
                //{
                //    _proceduresParGO[i]
                //        .transform.GetChild(0)
                //        .GetChild(1)
                //        .GetComponent<Button>().interactable = true;
                //}
            }
            //_proceduresPH[i].singleInstructions.transform.parent.gameObject.SetActive(isLockOn);
        }
        DisableQuestHover(isLockOn);
    }
    //untuk khusus step yang ter unlocked
    public void SpawnLockStepInstruction(ProcedureStep step_)
    {
        if (isLockOn_)
        {
            procedure_unlocked = Instantiate(prefabProcedures, _proceduresParGO[current_LockOnIndexes[0]].transform);
            ProcedureHandler itemPH = procedure_unlocked.GetComponent<ProcedureHandler>();
            var allInstructions = step_.GetAllInstructions();
            string[] quest = allInstructions.ToArray();
            string finalText = "";
            int current_index = step_.currentSubIndex;
            if (current_index < 0)
            {
                current_index = 0;
            }
            else if (current_index >= quest.Length)
            {
                current_index = quest.Length - 1;
            }

            for (int i = 0; i < quest.Length; i++)
            {
                finalText += "• " + quest[i] + "\n";
                Debug.Log("TodoListManager-563" + quest[i]);
            }
            itemPH.txtProcedure.text = step_.stepName;
            Debug.Log("TodoListManager-572 => index berapa : " + current_index);
            itemPH.singleTMP.text = quest[current_index];

            itemPH.multipleInstructions.transform.GetChild(0).GetChild(0).
                 GetChild(0).GetComponent<TextMeshProUGUI>().text = finalText;
        }
    }

    public void SetInstruction(ProcedureStep step_)
    {
        ProcedureHandler itemPH = procedure_unlocked.GetComponent<ProcedureHandler>();

        var allInstructions = step_.GetAllInstructions();
        string[] quest = allInstructions.ToArray();
        int current_index = step_.currentSubIndex;
        string finalText = "";

        if (current_index < 0)
        {
            current_index = 0;
        }
        else if (current_index >= quest.Length)
        {
            current_index = quest.Length - 1;
        }

        for (int i = 0; i < quest.Length; i++)
        {
            if (i <= current_index)
            {
                finalText += "<s>• " + quest[i] + "</s>\n";
            }
            else
            {
                finalText += "• " + quest[i] + "\n";
            }
        }
        if (current_index + 1 < quest.Length)
        {
            itemPH.singleTMP.text = quest[current_index + 1];
        }
        else
        {
            itemPH.singleTMP.text = "<s>"+quest[^1]+"</s>";
            itemPH.txtProcedure.text = "<s>" + step_.stepName+ "</s>";

            //
            itemPH._checklist.SetActive(true);
            itemPH.animComplete.SetFloat("speed", 0.5f);
            itemPH.animComplete.Play("quest_complete2", 0, 0f);
        }

        Debug.Log("TodoListManager-620 => index ke - "+ current_index);
        itemPH.multipleInstructions.transform.GetChild(0).GetChild(0).
                 GetChild(0).GetComponent<TextMeshProUGUI>().text = finalText;
    }

    
}
