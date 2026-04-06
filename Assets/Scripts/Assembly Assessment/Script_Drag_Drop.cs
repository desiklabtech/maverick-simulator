using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Script_Drag_Drop : MonoBehaviour
{
    public Script_Assembly_Assessment script_assembly_assessment;
    Vector3 screenPoint;
    Vector3 offset;
    [HideInInspector] public float pos_z;
    [HideInInspector] public bool isObjSelected;
    [HideInInspector] public static bool inOutside;
    [HideInInspector] int jumlah_soal;
    [HideInInspector] public Transform[] obj_contoh, obj_soal;
    [HideInInspector] public Vector3[] pos_obj_contoh, rot_obj_contoh, scale_obj_contoh, pos_obj_soal, rot_obj_soal, scale_obj_soal;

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

    }

    void OnMouseExit()
    {
        script_assembly_assessment.Convert();
        script_assembly_assessment.text_name_comp.text = script_assembly_assessment.script_convert_number.word + " Components Name";


    }

    void OnMouseEnter()
    {

        for (int i = 0; i < script_assembly_assessment.obj_soal.Length; i++)
        {
            if (gameObject.name == script_assembly_assessment.obj_soal[i].name)
            {
                script_assembly_assessment.text_name_comp.text = gameObject.name;
            }
        }


    }
    void OnMouseDown()
    {
        for (int i = 0; i < script_assembly_assessment.obj_soal.Length; i++)
        {
            if (gameObject.name == obj_soal[i].name)
            {
                script_assembly_assessment.no_obj_now = i;
            }
        }
        //untuk matiin colider di obj contoh
        script_assembly_assessment.obj_contoh_colider.enabled = false;
        pos_z = pos_obj_contoh[script_assembly_assessment.no_obj_now].z + script_assembly_assessment.camera_assessment.WorldToScreenPoint(gameObject.transform.position).z;
        offset = gameObject.transform.position - script_assembly_assessment.camera_assessment.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, pos_z));
        script_assembly_assessment.inUse = true;
    }
    private void OnMouseUp()
    {
        //untuk matiin colider di obj contoh
        script_assembly_assessment.obj_contoh_colider.enabled = true;
    }
    void OnMouseDrag()
    {
        Vector3 currentScreenPoint = new Vector3(Input.mousePosition.x, Input.mousePosition.y, pos_z);

        Vector3 currentPosition = script_assembly_assessment.camera_assessment.ScreenToWorldPoint(currentScreenPoint);
        transform.position = currentPosition;
    }
    void OnCollisionEnter(Collision col)
    {
        
        if (col.gameObject.name == "Trigger Drop Here")
        {
            gameObject.transform.SetParent(script_assembly_assessment.obj_soal_temp.transform);
            if (gameObject.name == script_assembly_assessment.obj_soal[script_assembly_assessment.nomor_soal].name)
            {
                script_assembly_assessment.isQuestion = true;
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
    }

    void OnCollisionExit(Collision col)
    {
        
        if (col.gameObject.name == "Trigger Drop Here")
        {
            gameObject.transform.SetParent(script_assembly_assessment.obj_soal_ori.transform);

            if (gameObject.name == script_assembly_assessment.obj_soal[script_assembly_assessment.nomor_soal].name)
            {
                script_assembly_assessment.isQuestion = false;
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
    }

}
