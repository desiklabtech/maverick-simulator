using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Procedure/Steps/Main Step")]

public class MainStep : ProcedureStep
{

    public override void OnStartMainStep(StepExecutor exec)
    {
        StartStep(exec);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
