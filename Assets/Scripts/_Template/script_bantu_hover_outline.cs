using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class script_bantu_hover_outline : MonoBehaviour
{

    public Outline obj_outline;
    int line_thickness = 20;
    // Start is called before the first frame update
    void Start()
    {



    }

    // Update is called once per frame
    void Update()
    {

    }
   
    private void OnMouseEnter()
    {
        gameObject.AddComponent<Outline>();
        obj_outline = GetComponent<Outline>();
        obj_outline.isHover = true;
        obj_outline.valueOutline = line_thickness;
    }

    private void OnMouseExit()
    {
        Destroy(GetComponent<Outline>());
    }
}
