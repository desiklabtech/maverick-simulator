using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProcedureStarter : MonoBehaviour
{
    public StepExecutor executor;
    public DiagnosticProcedure procedureAsset;
    // Start is called before the first frame update
    void Start()
    {
        procedureAsset = executor.diagnostics;
        executor.StartProcedure(procedureAsset);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
