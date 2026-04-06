using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Component_Check_Answer : MonoBehaviour
{
    Component_Location_Assessment script_CLA;

    // Start is called before the first frame update
    void Start()
    {
        script_CLA = FindObjectOfType<Component_Location_Assessment>();

    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnMouseDown()
    {
        if (gameObject.name == script_CLA.question_obj[Component_Location_Assessment.num_quest].name)
        {
            script_CLA.CheckAnswer(true);
        }
        else
        {
            script_CLA.CheckAnswer(false);
        }

    }
}
