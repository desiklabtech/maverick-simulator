using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class script_bantu_parent_ci_rot : MonoBehaviour
{
    public static bool isRotating;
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
        isRotating = true;
    }

    private void OnMouseUp()
    {
        isRotating = false;

    }

}
