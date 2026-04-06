using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Script_Drag_Drop3 : MonoBehaviour
{
    public Script_Assembly_Assessment3 script_assembly_assessment;
    public Camera cam_assessment;
    Vector3 screenPoint;
    Vector3 offset;
    [HideInInspector] public float pos_z;
    [HideInInspector] public bool isObjSelected;
    [HideInInspector] public static bool inOutside;
    [HideInInspector] int jumlah_soal;
    [HideInInspector] public Transform[] obj_contoh, obj_soal;
    [HideInInspector] public Vector3[] pos_obj_contoh, rot_obj_contoh, scale_obj_contoh, pos_obj_soal, rot_obj_soal, scale_obj_soal;
    public int no_ke;


    // Start is called before the first frame update
    void Start()
    {
        inOutside = true;
        jumlah_soal = script_assembly_assessment.obj_soal.Length;
        obj_contoh = new Transform[script_assembly_assessment.obj_contoh.Length];
        pos_obj_contoh = new Vector3[script_assembly_assessment.obj_contoh.Length];
        rot_obj_contoh = new Vector3[script_assembly_assessment.obj_contoh.Length];
        scale_obj_contoh = new Vector3[script_assembly_assessment.obj_contoh.Length];

        obj_soal = new Transform[script_assembly_assessment.obj_soal.Length];
        pos_obj_soal = new Vector3[script_assembly_assessment.obj_soal.Length];
        rot_obj_soal = new Vector3[script_assembly_assessment.obj_soal.Length];
        scale_obj_soal = new Vector3[script_assembly_assessment.obj_soal.Length];

        for (int i = 0; i < jumlah_soal; i++)
        {

            obj_contoh[i] = script_assembly_assessment.obj_contoh[i].transform;
            pos_obj_contoh[i] = script_assembly_assessment.obj_contoh[i].transform.position;
            rot_obj_contoh[i] = script_assembly_assessment.obj_contoh[i].transform.localEulerAngles;
            scale_obj_contoh[i] = script_assembly_assessment.obj_contoh[i].transform.localScale;
            obj_soal[i] = script_assembly_assessment.obj_soal[i].transform;
            pos_obj_soal[i] = script_assembly_assessment.obj_soal[i].transform.localPosition;
            rot_obj_soal[i] = script_assembly_assessment.obj_soal[i].transform.localEulerAngles;
            scale_obj_soal[i] = script_assembly_assessment.obj_soal[i].transform.localScale;
        }
    }

    private void Update()
    {
        if (Script_Connect_Rotate.isRotating)
        {
            for (int i = 0; i < jumlah_soal; i++)
            {
                pos_obj_contoh[i] = script_assembly_assessment.obj_contoh[i].transform.position;
            }
        }
        //Debug.Log(script_assembly_assessment.nomor_soal);
        Debug.Log(cam_assessment.WorldToScreenPoint(gameObject.transform.position).z);
        Debug.Log(pos_obj_contoh[script_assembly_assessment.no_obj_now].z);

    }

    void OnMouseExit()
    {

        script_assembly_assessment.text_name_comp.text = "Components Name";


    }

    void OnMouseEnter()
    {

        script_assembly_assessment.text_name_comp.text = gameObject.name;

    }
    void OnMouseDown()
    {
        for (int i = 0; i < script_assembly_assessment.obj_soal.Length; i++)
        {
            if (gameObject.name == obj_soal[i].name || transform.parent.name == obj_soal[i].name)
            {
                script_assembly_assessment.no_obj_now = i;
            }
        }
        for (int i = 0; i < script_assembly_assessment.obj_need_combine.Length; i++)
        {
            for (int j = 0; j < script_assembly_assessment.obj_need_combine[i].obj_combined.Length; j++)
            {
                if (gameObject.name == script_assembly_assessment.obj_need_combine[i].obj_combined[j].name)
                {
                    script_assembly_assessment.nomor_soal_combine = i;
                }
            }

        }

        if (script_assembly_assessment.needCombine)
        {
            pos_z = script_assembly_assessment.obj_need_combine[script_assembly_assessment.nomor_soal_combine].pos_shadow[script_assembly_assessment.no_ke].z + cam_assessment.WorldToScreenPoint(gameObject.transform.position).z;
        }
        else
        {
            pos_z = pos_obj_contoh[script_assembly_assessment.no_obj_now].z + cam_assessment.WorldToScreenPoint(gameObject.transform.position).z;
        }

        offset = gameObject.transform.position - cam_assessment.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, pos_z));
        script_assembly_assessment.inUse = true;
    }

    void OnMouseDrag()
    {
        Vector3 currentScreenPoint = new Vector3(Input.mousePosition.x, Input.mousePosition.y, pos_z);

        Vector3 currentPosition = cam_assessment.ScreenToWorldPoint(currentScreenPoint);
        transform.position = currentPosition;
    }

    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.name == "Trigger Drop Here")
        {

            if (gameObject.name == script_assembly_assessment.obj_soal[script_assembly_assessment.nomor_soal].name)
            {
                script_assembly_assessment.isQuestion = true;
                gameObject.transform.SetParent(script_assembly_assessment.obj_soal_temp.transform);

            }
            for (int i = 0; i < script_assembly_assessment.obj_soal.Length; i++)
            {
                if (gameObject.name == script_assembly_assessment.obj_soal[i].name)
                {
                    transform.localEulerAngles = rot_obj_contoh[i];
                    transform.localScale = scale_obj_contoh[i];
                }
            }
        }


        if (col.gameObject.name == "For Combine")
        {
            if (script_assembly_assessment.nomor_soal_combine >= 0)
            {
                for (int i = 0; i < script_assembly_assessment.obj_need_combine[script_assembly_assessment.nomor_soal_combine].obj_combined.Length; i++)
                {
                    if (gameObject.name == script_assembly_assessment.obj_need_combine[script_assembly_assessment.nomor_soal_combine].obj_combined[i].name)
                    {
                        script_assembly_assessment.no_ke = i;

                    }
                }
                for (int i = 0; i < script_assembly_assessment.index_obj_combined.Count; i++)
                {
                    if (script_assembly_assessment.index_obj_combined[i] == script_assembly_assessment.no_obj_now && !script_assembly_assessment.obj_need_combine[i].isCombined[script_assembly_assessment.no_ke])
                    {
                        script_assembly_assessment.obj_need_combine[i].obj_combined[script_assembly_assessment.no_ke].transform.SetParent(script_assembly_assessment.obj_soal[script_assembly_assessment.index_obj_combined[i]].transform);

                    }

                }
                for (int i = 0; i < script_assembly_assessment.obj_need_combine[script_assembly_assessment.nomor_soal_combine].obj_combined.Length; i++)
                {
                    if (gameObject.name == script_assembly_assessment.obj_need_combine[script_assembly_assessment.nomor_soal_combine].obj_combined[i].name)
                    {
                        script_assembly_assessment.isCombining = true;

                        transform.localEulerAngles = script_assembly_assessment.obj_need_combine[script_assembly_assessment.nomor_soal_combine].rot_shadow[i];
                        transform.localScale = script_assembly_assessment.obj_need_combine[script_assembly_assessment.nomor_soal_combine].scale_shadow[i];

                        script_assembly_assessment.obj_need_combine[script_assembly_assessment.nomor_soal_combine].isCombined[i] = true;

                    }
                }

               



            }
        }




    }

    void OnCollisionExit(Collision col)
    {
        if (col.gameObject.name == "Trigger Drop Here")
        {

            if (gameObject.name == script_assembly_assessment.obj_soal[script_assembly_assessment.nomor_soal].name)
            {
                script_assembly_assessment.isQuestion = false;
                gameObject.transform.SetParent(script_assembly_assessment.obj_soal_ori.transform);

            }
            for (int i = 0; i < script_assembly_assessment.obj_soal.Length; i++)
            {
                if (gameObject.name == script_assembly_assessment.obj_soal[i].name)
                {
                    transform.localEulerAngles = rot_obj_soal[i];
                    transform.localScale = scale_obj_soal[i];
                }
            }
        }


        if (col.gameObject.name == "For Combine")
        {
            if (script_assembly_assessment.nomor_soal_combine >= 0)
            {
              

                for (int i = 0; i < script_assembly_assessment.obj_need_combine[script_assembly_assessment.nomor_soal_combine].obj_combined.Length; i++)
                {
                    if (gameObject.name == script_assembly_assessment.obj_need_combine[script_assembly_assessment.nomor_soal_combine].obj_combined[i].name)
                    {
                        script_assembly_assessment.isCombining = false;
                        transform.eulerAngles = script_assembly_assessment.obj_need_combine[script_assembly_assessment.nomor_soal_combine].rot_obj_combine[i];
                        transform.localScale = script_assembly_assessment.obj_need_combine[script_assembly_assessment.nomor_soal_combine].scale_obj_combine[i];
                        
                        script_assembly_assessment.obj_need_combine[script_assembly_assessment.nomor_soal_combine].isCombined[i] = false;
                        //script_assembly_assessment.no_ke = -1;
                    }
                }


                for (int i = 0; i < script_assembly_assessment.index_obj_combined.Count; i++)
                {
                    if (script_assembly_assessment.index_obj_combined[i] == script_assembly_assessment.no_obj_now && !script_assembly_assessment.obj_need_combine[i].isCombined[script_assembly_assessment.no_ke])
                    {
                        script_assembly_assessment.obj_need_combine[i].obj_combined[script_assembly_assessment.no_ke].transform.SetParent(script_assembly_assessment.obj_combine_temp_parent[i].transform);

                    }

                }
            }

        }
    }
}


