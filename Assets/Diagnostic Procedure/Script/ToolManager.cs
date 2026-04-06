using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToolManager : MonoBehaviour
{
    public static ToolManager Instance;
    public BaseToolBehaviour CurrentTool { get; private set; }
    public GameObject notification;
    private BaseToolBehaviour base_tool;

    private void Awake()
    {
        Instance = this;
    }

    public void SetTool(BaseToolBehaviour tool)
    {
        CurrentTool = tool;
    }

    public void ClearTool()
    {
        CurrentTool = null;
    }

    public void SetComponent(ComponentInteraction comp)
    {
        if (CurrentTool != null)
        {
            CurrentTool.comp_interact = comp;
            CurrentTool.target_location = comp.gameObject;
        }
    }
}
