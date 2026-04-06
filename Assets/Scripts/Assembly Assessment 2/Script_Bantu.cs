using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Script_Bantu : MonoBehaviour
{
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnMouseDown()
    {
        Script_Assembly_Assessment2.isRotating = true;
        Script_Assembly_Assessment3.isRotating = true;
    }

    private void OnMouseUp()
    {
        Script_Assembly_Assessment2.isRotating = false;
        Script_Assembly_Assessment3.isRotating = false;
    }
}
