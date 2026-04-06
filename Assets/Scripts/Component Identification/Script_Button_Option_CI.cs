using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Script_Button_Option_CI : MonoBehaviour
{
    [HideInInspector]public int id_button_option;
    public enum TypeCI
    {
        CI,
        CI1,
        CI2,
        CI3,
        CI4
    }

    public static TypeCI choose_type;

    // Start is called before the first frame update
    private void Start()
    {

    }
    void Update()
    {

    }

    // Update is called once per frame
    public void StoreID()
    {
        if (choose_type == TypeCI.CI)
        {
            Script_Component_Identification.ID_CheckRepeatSelected = Script_Component_Identification.ID_OnSelect_Prev;
            Script_Component_Identification.ID_OnSelect = id_button_option;
            Script_Component_Identification.obj_selected = true;
            Script_Component_Identification.hasArrived = true;
        }else if (choose_type == TypeCI.CI1)
        {
            Script_Component_Identification1.ID_CheckRepeatSelected = Script_Component_Identification1.ID_OnSelect_Prev;
            Script_Component_Identification1.ID_OnSelect = id_button_option;
            Script_Component_Identification1.obj_selected = true;
            
        }else if (choose_type == TypeCI.CI2)
        {
            Script_Component_Identification2.ID_CheckRepeatSelected = Script_Component_Identification2.ID_OnSelect_Prev;
            Script_Component_Identification2.ID_OnSelect = id_button_option;
            Script_Component_Identification2.obj_selected = true;
            Script_Component_Identification2.hasArrived = true;
        }
        else if (choose_type == TypeCI.CI3)
        {
            Script_Component_Identification3.ID_CheckRepeatSelected = Script_Component_Identification3.ID_OnSelect_Prev;
            Script_Component_Identification3.ID_OnSelect = id_button_option;
            Script_Component_Identification3.obj_selected = true;
            Script_Component_Identification3.hasArrived = true;
        }else if (choose_type == TypeCI.CI4)
        {
            Script_Component_Identification4.ID_CheckRepeatSelected = Script_Component_Identification4.ID_OnSelect_Prev;
            Script_Component_Identification4.ID_OnSelect = id_button_option;
            Script_Component_Identification4.obj_selected = true;
            Script_Component_Identification4.hasArrived = true;
        }
    }
}



