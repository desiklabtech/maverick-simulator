using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public struct Library_Setting_Material4
{
    public MeshRenderer[] mesh_komponen;
    public Library_Material4[] setting_material;
}

[System.Serializable]
public struct Library_Setting_Material_Other4
{
    public MeshRenderer[] mesh_komponen_other;
    public Library_Material_Other4[] setting_material_other;
}

[System.Serializable]
public struct Library_Material4
{
    public Material[] material_ori;
}

[System.Serializable]
public struct Library_Material_Other4
{
    public Material[] material_ori_other;
}

[System.Serializable]
public struct LineLibrary4
{
    public LineComposition4[] line_;
}
[System.Serializable]
public struct LineComposition4
{
    public Transform LinestartPositions, ListnameCompchild;
    public GameObject _panelNameKomp;
    public bool isinfovlist;
}

public class Script_Component_Identification4 : MonoBehaviour
{
    [Header("Please Fill object and The Description")]
    public GameObject OBJ_;
    public bool needOtherObj;
    public GameObject OBJ_OTHER;
    public Transform tujuan;
    public string[] Desc;
    [Range(0.2f, 10f)]
    public float[] max_scale;// minimal = 0.2 maximal = 10

    [Header("If You Need Line Renderer in CI")]
    public bool isUsingLine;
    public Transform viewEyePosition;
    public LineLibrary4[] line_contents;
    [SerializeField] LayerMask layermask_;
    public float maxAngle;
    public float maxRadius;
    public int numbTrue;
    [HideInInspector] public bool isInFov = false;
    [HideInInspector] public GameObject[] button_;

    [Header("Please Don't Change")]
    public Scrollbar scrollbar_vertical;
    [HideInInspector] public int kondisi;
    public static int ID_OnSelect_Prev;
    public static int ID_OnSelect;
    public static int ID_CheckRepeatSelected;
    public static bool obj_selected;
    public static bool hasArrived;
    public GameObject Prefab_Button_CI;
    public GameObject Button_Reset;
    public GameObject panel_Description, Content_Button_CI;
    public TextMeshProUGUI txt_Desc, txt_Title_Desc;
    public Material material_transparan;
    Vector3[] pos_default, rot_Default, scale_default;
    public Library_Setting_Material4[] komponen_library;
    public Library_Setting_Material_Other4 komponen_other_library;
    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1;
        Script_Button_Option_CI.choose_type = Script_Button_Option_CI.TypeCI.CI4;

        panel_Description.SetActive(false);
        GameObject[] komponen = new GameObject[Desc.Length];
        pos_default = new Vector3[komponen.Length];
        rot_Default = new Vector3[komponen.Length];
        scale_default = new Vector3[komponen.Length];
        komponen_library = new Library_Setting_Material4[komponen.Length];
        button_ = new GameObject[komponen.Length];
        for (int i = 0; i < komponen.Length; i++)
        {
            komponen[i] = OBJ_.transform.GetChild(i).gameObject;
            pos_default[i] = komponen[i].transform.localPosition;
            rot_Default[i] = komponen[i].transform.localEulerAngles;
            scale_default[i] = komponen[i].transform.localScale;
            komponen[i].GetComponent<BoxCollider>().enabled = false;
            GameObject button_temp = Instantiate(Prefab_Button_CI, Content_Button_CI.transform) as GameObject;
            button_temp.name = komponen[i].name;
            button_[i] = button_temp;
            TextMeshProUGUI txt_button = button_temp.GetComponentInChildren<TextMeshProUGUI>();
            txt_button.text = komponen[i].name;
            Script_Button_Option_CI sc_button_ci = button_temp.GetComponent<Script_Button_Option_CI>();
            sc_button_ci.id_button_option = i;

            komponen_library[i].mesh_komponen = OBJ_.transform.GetChild(i).gameObject.GetComponentsInChildren<MeshRenderer>();
            komponen_library[i].setting_material = new Library_Material4[komponen_library[i].mesh_komponen.Length];
            for (int j = 0; j < komponen_library[i].mesh_komponen.Length; j++)
            {
                komponen_library[i].setting_material[j].material_ori = komponen_library[i].mesh_komponen[j].materials;
            }

        }
        //untuk object other
        komponen_other_library.mesh_komponen_other = OBJ_OTHER.transform.gameObject.GetComponentsInChildren<MeshRenderer>();
        komponen_other_library.setting_material_other = new Library_Material_Other4[komponen_other_library.mesh_komponen_other.Length];
        for (int i = 0; i < komponen_other_library.mesh_komponen_other.Length; i++)
        {
            komponen_other_library.setting_material_other[i].material_ori_other = komponen_other_library.mesh_komponen_other[i].materials;
        }

        if (komponen.Length <= 10)
        {
            VerticalLayoutGroup VLG = Content_Button_CI.GetComponent<VerticalLayoutGroup>();
            VLG.padding.left = 14;
        }

        obj_selected = false;
        hasArrived = false;
        ID_OnSelect_Prev = -1;
        ID_OnSelect = -1;
        Debug.Log("BACA");

    }

    // Update is called once per frame
    void Update()
    {
      

        if (hasArrived)
        {

            MoveToTujuan();

            if (obj_selected)
            {
                scrollbar_vertical.value = 1;
                switch (kondisi)
                {
                    case 0:

                        ChangeMaterials();
                        ResetRotateDefault();
                        UIConditionWhenButtonClick();

                        break;
                    case 1:
                        if (ID_OnSelect_Prev == ID_OnSelect)
                        {
                            kondisi = 0;
                            ID_OnSelect_Prev = -1;
                            for (int i = 0; i < komponen_library.Length; i++)
                            {
                                for (int j = 0; j < komponen_library[i].mesh_komponen.Length; j++)
                                {
                                    komponen_library[i].mesh_komponen[j].materials = komponen_library[i].setting_material[j].material_ori;
                                }
                            }


                            for (int i = 0; i < komponen_other_library.mesh_komponen_other.Length; i++)
                            {
                                komponen_other_library.mesh_komponen_other[i].materials = komponen_other_library.setting_material_other[i].material_ori_other;
                            }

                            DisabledAllRotateObj();
                            ResetRotateDefault();
                            UIConditionWhenButtonClick();

                        }
                        else
                        {

                            ResetRotateDefault();
                            ChangeMaterials();
                            UIConditionWhenButtonClick();

                        }
                        break;
                }
                obj_selected = false;
            }
        }

        if (isUsingLine)
        {
            for (int i = 0; i < line_contents.Length; i++)
            {
                for (int j = 0; j < line_contents[i].line_.Length; j++)
                {
                    line_contents[i].line_[j].isinfovlist = inFOV(line_contents[i].line_[j].LinestartPositions, line_contents[i].line_[j].ListnameCompchild, maxAngle, maxRadius);
                }
            }

            for (int i = 0; i < line_contents.Length; i++)
            {
                for (int j = 0; j < line_contents[i].line_.Length; j++)
                {
                    if (line_contents[i].line_[j].isinfovlist)
                    {
                        numbTrue = j;
                    }
                    if (ID_OnSelect_Prev != -1)
                    {
                        if (i == ID_OnSelect)
                        {
                            SimplifyLine(i, j);
                        }
                        else
                        {
                            for (int a = 0; a < line_contents[i].line_.Length; a++)
                            {
                                line_contents[i].line_[j].LinestartPositions.gameObject.SetActive(false);
                                line_contents[i].line_[j]._panelNameKomp.SetActive(false);
                            }

                        }

                    }
                    else
                    {
                        for (int a = 0; a < line_contents[i].line_.Length; a++)
                        {
                            line_contents[i].line_[a].LinestartPositions.gameObject.SetActive(false);
                            line_contents[i].line_[a]._panelNameKomp.SetActive(false);

                        }

                    }
                }

            }
        }
        else
        {
            for (int i = 0; i < line_contents.Length; i++)
            {
                for (int a = 0; a < line_contents[i].line_.Length; a++)
                {
                    line_contents[i].line_[a].LinestartPositions.gameObject.SetActive(false);
                    line_contents[i].line_[a]._panelNameKomp.SetActive(false);

                }
            }

        }
    }

    public void ChangeMaterials()
    {
        if (ID_OnSelect_Prev != ID_OnSelect)
        {
            for (int i = 0; i < komponen_library.Length; i++)
            {
                for (int j = 0; j < komponen_library[i].mesh_komponen.Length; j++)
                {
                    if (i == ID_OnSelect)
                    {
                        komponen_library[i].mesh_komponen[j].materials = komponen_library[i].setting_material[j].material_ori;
                    }
                    else
                    {
                        Material[] setting_material_trans = new Material[komponen_library[i].mesh_komponen[j].materials.Length];
                        for (int k = 0; k < setting_material_trans.Length; k++)
                        {
                            setting_material_trans[k] = material_transparan;
                        }
                        komponen_library[i].mesh_komponen[j].materials = setting_material_trans;
                    }

                }
            }

            for (int i = 0; i < komponen_other_library.mesh_komponen_other.Length; i++)
            {
                Material[] setting_material_trans_other = new Material[komponen_other_library.mesh_komponen_other[i].materials.Length];
                for (int k = 0; k < setting_material_trans_other.Length; k++)
                {
                    setting_material_trans_other[k] = material_transparan;
                }
                komponen_other_library.mesh_komponen_other[i].materials = setting_material_trans_other;
            }

            kondisi = 1;
            ID_OnSelect_Prev = ID_OnSelect;
            DisabledAllRotateObj();
            EnableRotateObjSelected(ID_OnSelect);
        }

    }

    public void MoveToTujuan()
    {
        if (hasArrived)
        {
            for (int i = 0; i < Desc.Length; i++)
            {
                if (ID_OnSelect == ID_OnSelect_Prev && ID_OnSelect != ID_CheckRepeatSelected)//ketika menekan button komponen yang berbeda
                {
                    if (i == ID_OnSelect)
                    {
                        OnOffColliderChildComp(false, i);
                        OBJ_.transform.GetChild(i).transform.localPosition = Vector3.Lerp(OBJ_.transform.GetChild(i).transform.localPosition, tujuan.transform.localPosition, 0.05f);
                        OBJ_.transform.GetChild(i).transform.localScale = Vector3.Lerp(OBJ_.transform.GetChild(i).transform.localScale, new Vector3(max_scale[i], max_scale[i], max_scale[i]), 0.05f);
                        if (OBJ_.transform.GetChild(i).transform.localPosition == tujuan.transform.localPosition)
                        {
                            hasArrived = false;
                        }
                    }
                    else
                    {
                        OBJ_.transform.GetChild(i).transform.localPosition = pos_default[i];
                        OBJ_.transform.GetChild(i).transform.localScale = scale_default[i];
                    }
                }

                if (ID_OnSelect == ID_CheckRepeatSelected && ID_OnSelect != ID_OnSelect_Prev)//ketika menekan button komponen yang sama
                {

                    if (OBJ_.transform.GetChild(i).transform.localPosition != pos_default[i])
                    {
                        OnOffColliderChildComp(false, i);

                        OBJ_.transform.GetChild(i).transform.localPosition = Vector3.Lerp(OBJ_.transform.GetChild(i).transform.localPosition, pos_default[i], 0.05f);
                        OBJ_.transform.GetChild(i).transform.localScale = Vector3.Lerp(OBJ_.transform.GetChild(i).transform.localScale, scale_default[i], 0.05f);
                        OBJ_.transform.GetChild(i).GetComponent<BoxCollider>().enabled = false;

                        if (OBJ_.transform.GetChild(i).transform.localPosition == pos_default[i])
                        {
                            hasArrived = false;
                        }
                    }
                }
            }
        }

    }

    public void UIConditionWhenButtonClick()
    {
        for (int i = 0; i < button_.Length; i++)
        {
            if (ID_OnSelect == ID_CheckRepeatSelected && ID_OnSelect != ID_OnSelect_Prev)
            {
                button_[i].GetComponent<Image>().color = new Color(1, 1, 1, 1);
                panel_Description.SetActive(false);
                Button_Reset.SetActive(false);



            }
            if (ID_OnSelect == ID_OnSelect_Prev && ID_OnSelect != ID_CheckRepeatSelected)
            {
                if (i == ID_OnSelect)
                {
                    panel_Description.SetActive(true);
                    Button_Reset.SetActive(true);

                    txt_Desc.text = Desc[i];
                    txt_Title_Desc.text = OBJ_.transform.GetChild(i).name;
                    button_[i].GetComponent<Image>().color = new Color(0.8392158f, 0.4784314f, 0.1294118f, 1);
                }
                else
                {
                    button_[i].GetComponent<Image>().color = new Color(1, 1, 1, 1);
                }
            }
        }
    }

    public void CloseDescription()
    {
        ID_CheckRepeatSelected = ID_OnSelect_Prev;
        obj_selected = true;
        hasArrived = true;
    }

    public void DisabledAllRotateObj()
    {
        for (int i = 0; i < Desc.Length; i++)
        {
            OBJ_.transform.GetChild(i).GetComponent<Script_Rotate_Drag_OBJ>().rotON = false;
        }
    }

    public void EnableRotateObjSelected(int selected_obj)
    {
        OBJ_.transform.GetChild(selected_obj).GetComponent<Script_Rotate_Drag_OBJ>().rotON = true;
    }

    public void ResetRotateDefault()
    {
        for (int i = 0; i < Desc.Length; i++)
        {
            OBJ_.transform.GetChild(i).transform.localEulerAngles = rot_Default[i];
        }
    }

 
    public void OnOffColliderChildComp(bool isOn, int num_comp)
    {
        for (int i = 0; i < Desc.Length; i++)
        {
            OBJ_.transform.GetChild(i).GetComponent<BoxCollider>().enabled = isOn;
        }   
        OBJ_.transform.GetChild(num_comp).GetComponent<BoxCollider>().enabled = (num_comp == ID_OnSelect);

    }
    private void OnDrawGizmos()
    {
        if (isUsingLine)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(viewEyePosition.position, maxRadius);

            Vector3 fovLine1 = Quaternion.AngleAxis(maxAngle, viewEyePosition.up) * viewEyePosition.forward * maxRadius;
            Vector3 fovLine2 = Quaternion.AngleAxis(-maxAngle, viewEyePosition.up) * viewEyePosition.forward * maxRadius;

            Gizmos.color = Color.blue;
            Gizmos.DrawRay(viewEyePosition.position, fovLine1);
            Gizmos.DrawRay(viewEyePosition.position, fovLine2);

            for (int i = 0; i < line_contents.Length; i++)
            {
                for (int j = 0; j < line_contents[i].line_.Length; j++)
                {
                    if (!line_contents[i].line_[j].isinfovlist)
                        Gizmos.color = Color.red;
                    else
                        Gizmos.color = Color.green;
                    Gizmos.DrawRay(viewEyePosition.position, (line_contents[i].line_[j].ListnameCompchild.position - viewEyePosition.position).normalized * maxRadius);
                }

            }

            Gizmos.color = Color.black;
            Gizmos.DrawRay(viewEyePosition.position, transform.forward * maxRadius);
        }
    }

    public bool inFOV(Transform checkingObject, Transform target, float maxAngle, float maxRadius)
    {

        Collider[] overlaps = new Collider[35];
        int count = Physics.OverlapSphereNonAlloc(checkingObject.position, maxRadius, overlaps);

        for (int i = 0; i < count + 1; i++)
        {
            if (overlaps[i] != null)
            {
                if (overlaps[i].transform == target)
                {
                    Vector3 directionBetween = (target.position - checkingObject.position).normalized;
                    directionBetween.y *= 0;

                    float angle = Vector3.Angle(checkingObject.forward, directionBetween);

                    if (angle <= maxAngle)
                    {

                        Ray ray = new Ray(checkingObject.position, target.position - checkingObject.position);
                        RaycastHit hit;

                        if (Physics.Raycast(ray, out hit, maxRadius, layermask_))
                        {

                            if (hit.transform == target)

                                return true;

                        }
                    }
                }
            }
        }
        return false;

    }

    public void SimplifyLine(int i, int j)
    {

        if (line_contents[i].line_[j].isinfovlist)
        {
            line_contents[i].line_[j].LinestartPositions.gameObject.SetActive(true);
            line_contents[i].line_[j]._panelNameKomp.SetActive(true);

        }
        else
        {
            line_contents[i].line_[j].LinestartPositions.gameObject.SetActive(false);
            line_contents[i].line_[j]._panelNameKomp.SetActive(false);

        }
    }


}







