// Contoh DiagnosticProcedure.cs
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Procedure", menuName = "Diagnostics/Diagnostic Procedure")]
public class DiagnosticProcedure : ScriptableObject
{
    [Header("Diagnostic Info")]
    public string obdCode;
    public string codeTitle;
    [Header("Configuration")]
    public PanelContent[] _panelContents;
    public Step[] procedureSteps;
    [Header("Component Data")]
    public List<CarComponentModel> carComponentModelList;
    public ComponentInfo[] component_good;
    [Header("Procedure Items")]
    public List<ItemRuntimeData> procedureItem;
    [Header("Runtime State")]
    public bool DiagnosticCompleted;
    public bool[] QuestCompleted;
    [Header("Active Procedure")]
    public List<ProcedureStep> steps = new List<ProcedureStep>();


}

[System.Serializable]
public class Step
{
    [TextArea(3, 10)]
    public string instructionText;
    public string ComponentName;
    public Sprite instructionImage;
}

[System.Serializable]
public class PanelContent
{
    public string panelName;
    [TextArea(3, 10)]
    public string contentDescription;
}

[System.Serializable]
public class ItemRuntimeData
{
    public string name_comp;
}