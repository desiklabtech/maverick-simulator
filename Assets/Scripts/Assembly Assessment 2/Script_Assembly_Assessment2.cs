using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


[System.Serializable]
public struct CombineObj2
{
    public GameObject[] obj_combined;

    public Vector3[] pos_obj_combine;
    public Vector3[] pos_shadow;
    public Vector3[] rot_obj_combine;
    public Vector3[] rot_shadow;
    public Vector3[] scale_obj_combine;
    public Vector3[] scale_shadow;

    public bool[] isCombined;
}
public class Script_Assembly_Assessment2 : MonoBehaviour
{
    [Header("Please Fill object and The Description")]
    public GameObject[] obj_contoh;
    public GameObject[] obj_soal;
    public GameObject[] obj_combine_temp_parent;
    public bool[] which_obj_need_combine;
    public float Jarak_Soal_Dan_Contoh;

    [HideInInspector] public Vector3[] pos_awal_soal;
    [HideInInspector] public Vector3[] pos_contoh;
    [HideInInspector] Vector3[] pos_soal;
    [HideInInspector] Vector3[] rot_soal;
    public CombineObj2[] obj_need_combine;
    public BoxCollider collider_rotate_obj;
    Vector3 collider_rotate_obj_def;
    public GameObject center_pos;
    public GameObject obj_soal_temp, obj_soal_ori;

    [Header("Please Don't Change")]
    public Slider slider_persentase;
    public TextMeshProUGUI text_hint, text_name_comp;
    public TextMeshProUGUI text_time, text_total_comp, text_incorrect_comp, text_incorrect_pos, text_hint_used, text_persentase;
    public GameObject final_result, hint_info, text_drop_here;
    public BoxCollider combine_collider, assembly_collider;

    public GameObject ui_slider_persentase;
    public GameObject next_buttons, takeout_button;
    public Script_Menu_Assembly_Assessment sc_menu_button;
    public GameObject success_combine;
    public Camera camera_assessment;
    //HELP TOOL
    public int nomor_soal, total_soal, no_obj_now, installed_comp, hint_used;
    [HideInInspector] public int nomor_soal_combine;
    [HideInInspector] public float persentase, minute, sec, timer;
    [HideInInspector] public int salah_posisi, salah_komponen;
    //toleransi untuk objek utama
    [HideInInspector] public float minimum_nilai_toleransi_x, maximum_nilai_toleransi_x;
    [HideInInspector] public float minimum_nilai_toleransi_y, maximum_nilai_toleransi_y;
    //toleransi untuk part objek combine
    [HideInInspector] public float min_toleransi_combine_x, max_toleransi_combine_x;
    [HideInInspector] public float min_toleransi_combine_y, max_toleransi_combine_y;
    public bool isQuestion, isWrongPos, isCek, TryAnother, inUse;
    public bool needCombine, isCombined, isCombining, firstObj;
    [HideInInspector] public int type;
    [HideInInspector] public List<int> index_obj_combined;

    public int no_ke, total_obj_need_combine;

    public int nomor_soal_temp;
    public static bool isRotating;
    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1;

        ui_slider_persentase.SetActive(true);
        total_soal = obj_soal.Length;
        pos_awal_soal = new Vector3[total_soal];
        pos_contoh = new Vector3[total_soal];
        pos_soal = new Vector3[total_soal];
        rot_soal = new Vector3[total_soal];

        collider_rotate_obj_def = collider_rotate_obj.GetComponent<Transform>().transform.eulerAngles;


        for (int i = 0; i < total_soal; i++)
        {
            pos_awal_soal[i] = obj_soal[i].transform.position;
            pos_contoh[i] = obj_contoh[i].transform.position;
            pos_soal[i] = obj_soal[i].transform.position;
            rot_soal[i] = obj_soal[i].transform.eulerAngles;
            obj_contoh[i].SetActive(false);

            if (which_obj_need_combine[i])
            {

                index_obj_combined.Add(i);

                obj_soal[i].GetComponent<BoxCollider>().enabled = false;
                total_obj_need_combine++;
                obj_need_combine = new CombineObj2[total_obj_need_combine];
            }
        }
        for (int i = 0; i < total_soal; i++)
        {
            obj_contoh[i].transform.position = center_pos.transform.position;
        }


        for (int i = 0; i < obj_need_combine.Length; i++)
        {
            obj_need_combine[i].obj_combined = new GameObject[obj_soal[index_obj_combined[i]].transform.childCount];

            obj_need_combine[i].pos_obj_combine = new Vector3[obj_need_combine[i].obj_combined.Length];
            obj_need_combine[i].rot_obj_combine = new Vector3[obj_need_combine[i].obj_combined.Length];
            obj_need_combine[i].scale_obj_combine = new Vector3[obj_need_combine[i].obj_combined.Length];
            obj_need_combine[i].isCombined = new bool[obj_need_combine[i].obj_combined.Length];
        }

        //ambil transform part obj combine
        for (int i = 0; i < index_obj_combined.Count; i++)//4
        {
            for (int j = 0; j < obj_soal[index_obj_combined[i]].transform.childCount; j++)//2
            {
                obj_need_combine[i].obj_combined[j] = obj_soal[index_obj_combined[i]].transform.GetChild(j).gameObject;
                obj_need_combine[i].pos_obj_combine[j] = obj_need_combine[i].obj_combined[j].transform.position;
                obj_need_combine[i].rot_obj_combine[j] = obj_need_combine[i].obj_combined[j].transform.eulerAngles;
                obj_need_combine[i].scale_obj_combine[j] = obj_need_combine[i].obj_combined[j].transform.localScale;

                obj_need_combine[i].pos_shadow = new Vector3[obj_need_combine[i].obj_combined.Length];
                obj_need_combine[i].rot_shadow = new Vector3[obj_need_combine[i].obj_combined.Length];
                obj_need_combine[i].scale_shadow = new Vector3[obj_need_combine[i].obj_combined.Length];

            }
        }

        //ambil tranform obj contoh untuk part obj combine
        for (int i = 0; i < index_obj_combined.Count; i++)//4
        {
            for (int j = 0; j < obj_soal[index_obj_combined[i]].transform.childCount; j++)//2
            {
                obj_need_combine[i].pos_shadow[j] = obj_contoh[index_obj_combined[i]].transform.GetChild(j).transform.localPosition;
                obj_need_combine[i].rot_shadow[j] = obj_contoh[index_obj_combined[i]].transform.GetChild(j).transform.localEulerAngles;
                obj_need_combine[i].scale_shadow[j] = obj_contoh[index_obj_combined[i]].transform.GetChild(j).transform.localScale;

            }
        }

        for (int i = 0; i < obj_contoh.Length; i++)
        {
            obj_contoh[i].transform.position = pos_contoh[i];
            if (which_obj_need_combine[i])
            {
                obj_soal[i].transform.position = center_pos.transform.position;
                //GameObject obj_combine_temp = Instantiate(obj_soal[i], new Vector3(0, 0, 0), Quaternion.identity);


            }
        }
        for (int i = 0; i < obj_combine_temp_parent.Length; i++)
        {
            obj_combine_temp_parent[i].transform.position = center_pos.transform.position;
            obj_combine_temp_parent[i].transform.eulerAngles = rot_soal[index_obj_combined[i]];
        }
        nomor_soal_combine = -1;

        CheckIfObjNeedCombine();
        if (nomor_soal_combine == 0)
        {
            CheckIfObjCombined();
        }
        SettingPlaceObj();
        AutoSwitchCondition();
        Persentase();

        collider_rotate_obj.enabled = false;
        for (int i = 0; i < index_obj_combined.Count; i++)//2 //memindahkan part objek combine ke parent lain sementara
        {
            for (int j = 0; j < obj_need_combine[i].obj_combined.Length; j++)//2
            {
                obj_need_combine[i].obj_combined[j].transform.SetParent(obj_combine_temp_parent[i].transform);

            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        //untuk melihat max dan min jarak antar soal dan contoh
        if (no_ke >= 0 && nomor_soal_combine >= 0)
        {
            (min_toleransi_combine_x, max_toleransi_combine_x, min_toleransi_combine_y, max_toleransi_combine_y) = GetMinMaxToleransi(Jarak_Soal_Dan_Contoh, obj_need_combine[nomor_soal_combine].pos_shadow[no_ke]);
        }
        (minimum_nilai_toleransi_x, maximum_nilai_toleransi_x, minimum_nilai_toleransi_y, maximum_nilai_toleransi_y) = GetMinMaxToleransi(Jarak_Soal_Dan_Contoh, obj_contoh[nomor_soal].transform.position);


     


        if (persentase < 100)
        {
            timer += Time.deltaTime;
            UsedTimeCalc(timer);
        }

        if (inUse)
        {
            if (Input.GetMouseButtonUp(0))
            {

                //if (!isCombining)
                //{
                //    CombineObjPosDefault();
                //}

                if (!isQuestion)
                {

                    if (nomor_soal != no_obj_now)
                    {
                        type = 2;
                    }
                    else
                    {
                        type = 1;
                    }

                    BackToPosAwal();
                    //SettingPlaceObj();
                    Debug.Log("COBA BACA");
                }

            }
            if (!needCombine)
            {
                if (Input.GetMouseButtonUp(0))
                {
                    if (isQuestion)
                    {
                        if (nomor_soal == 0)
                        {
                            CorrectPositionAndQuestion();
                            text_drop_here.SetActive(false);
                            collider_rotate_obj.enabled = true;

                            type = 3;
                        }
                        else if (obj_soal[nomor_soal].transform.position.x > minimum_nilai_toleransi_x && obj_soal[nomor_soal].transform.position.x < maximum_nilai_toleransi_x && obj_soal[nomor_soal].transform.position.y > minimum_nilai_toleransi_y && obj_soal[nomor_soal].transform.position.y < maximum_nilai_toleransi_y)
                        {
                            CorrectPositionAndQuestion();
                            type = 3;
                        }
                        else
                        {
                            type = 1;
                            BackToPosAwal();
                        }
                    }
                    inUse = false;
                }
            }
            else if (needCombine)
            {
                if (Input.GetMouseButtonUp(0))
                {
                    if (isCombining)
                    {
                        if (firstObj)
                        {
                            CombineObj();
                            CheckIfObjCombined();
                            text_drop_here.SetActive(false);
                            collider_rotate_obj.enabled = true;

                            type = 3;
                            Debug.Log("PERTAMA");

                        }
                        else if (obj_need_combine[nomor_soal_combine].obj_combined[no_ke].transform.localPosition.x > min_toleransi_combine_x && obj_need_combine[nomor_soal_combine].obj_combined[no_ke].transform.localPosition.x < max_toleransi_combine_x &&
                            obj_need_combine[nomor_soal_combine].obj_combined[no_ke].transform.localPosition.y > min_toleransi_combine_y && obj_need_combine[nomor_soal_combine].obj_combined[no_ke].transform.localPosition.y < max_toleransi_combine_y)
                        {
                            CombineObj();
                            CheckIfObjCombined();
                            type = 3;
                            Debug.Log("BENAR MASUK");

                        }

                        else
                        {
                            CombineObjPosDefault();
                            Debug.Log("SALAH");

                            type = 1;
                        }

                    }
                    isCombining = false;
                    inUse = false;
                }
            }

            AnswerCheck();
        }
    }

    public void CorrectPositionAndQuestion()
    {
        obj_contoh[nomor_soal].SetActive(true);
        obj_soal[nomor_soal].SetActive(false);
        //guna ternayta
        obj_soal[nomor_soal].transform.position = pos_awal_soal[nomor_soal];
        isQuestion = false;
        installed_comp++;
        //AutoSwitchCondition();
        Persentase();
        if (nomor_soal < total_soal - 1)
        {
            //nomor_soal++;
            DisableEnableBoxColider(false);
            next_buttons.SetActive(true);
        }
        else
        {
            final_result.SetActive(true);
            hint_info.SetActive(false);
            sc_menu_button.combine_btn.GetComponent<Button>().interactable = false;
            sc_menu_button.combine_btn.transform.GetChild(0).gameObject.SetActive(false);
            sc_menu_button.assembly_btn.GetComponent<Button>().interactable = false;
            sc_menu_button.assembly_btn.transform.GetChild(0).gameObject.SetActive(false);
            CompletedAssessment();
        }

    }


    public void CombineObj()
    {
        for (int i = 0; i < index_obj_combined.Count; i++)
        {
            if (index_obj_combined[i] == no_obj_now)
            {
                obj_need_combine[i].obj_combined[no_ke].transform.localPosition = obj_contoh[no_obj_now].transform.GetChild(no_ke).transform.localPosition;
                obj_need_combine[i].obj_combined[no_ke].transform.GetComponent<BoxCollider>().enabled = false;
            }

        }
    }

    public void CombineObjPosDefault()
    {
        if (no_ke >= 0)
        {
            for (int i = 0; i < index_obj_combined.Count; i++)
            {
                if (index_obj_combined[i] == no_obj_now)
                {
                    obj_need_combine[i].obj_combined[no_ke].transform.position = obj_need_combine[i].pos_obj_combine[no_ke];
                }

            }
        }
    }
    public void CheckIfObjNeedCombine()
    {

        needCombine = which_obj_need_combine[nomor_soal];
        if (which_obj_need_combine[nomor_soal])
        {

            collider_rotate_obj.enabled = false;
            nomor_soal_combine++;
            if (nomor_soal_combine >= obj_need_combine.Length)
            {
                nomor_soal_combine = obj_need_combine.Length - 1;
                CheckIfObjCombined();
            }
            else
            {
                CheckIfObjCombined();
            }

        }

    }

    public void AutoSwitchCondition()
    {
        if (needCombine)
        {
            sc_menu_button.CombineButton();
        }
        else
        {
            sc_menu_button.AssemblyButton();
        }
    }

    public void CheckIfObjCombined()
    {

        isCombined = true;
        firstObj = true;
        for (int i = 0; i < obj_need_combine[nomor_soal_combine].isCombined.Length; i++)
        {
            if (!obj_need_combine[nomor_soal_combine].isCombined[i])
            {
                isCombined = false;
            }
            if (obj_need_combine[nomor_soal_combine].isCombined[i])
            {
                firstObj = false;
            }
        }
        if (isCombined)
        {
            AnimationSuccess();
            takeout_button.SetActive(true);
            DisableEnableBoxColider(false);

        }

        //obj_soal[nomor_soal].GetComponent<BoxCollider>().enabled = isCombined;
        needCombine = !isCombined;

        //ForTakeOutCombinedObj();

    }
    public void SettingPlaceObj()
    {
        for (int i = 0; i < index_obj_combined.Count; i++)
        {
            for (int j = 0; j < obj_need_combine[i].obj_combined.Length; j++)
            {
                if (!obj_need_combine[i].isCombined[j])
                {
                    obj_need_combine[i].obj_combined[j].transform.position = obj_need_combine[i].pos_obj_combine[j];
                    obj_need_combine[i].obj_combined[j].transform.eulerAngles = obj_need_combine[i].rot_obj_combine[j];
                }
            }
        }
    }
    public void ForTakeOutCombinedObj()
    {
        if (isCombined)
        {

            DisableEnableBoxColider(true);
            //combine_collider.enabled = false;
            collider_rotate_obj.GetComponent<Transform>().transform.eulerAngles = collider_rotate_obj_def;

            obj_soal[nomor_soal].GetComponent<BoxCollider>().enabled = isCombined;

            obj_soal[nomor_soal].transform.position = pos_soal[nomor_soal];
            obj_soal[nomor_soal].transform.eulerAngles = rot_soal[nomor_soal];
            AutoSwitchCondition();
            obj_soal[nomor_soal].transform.SetParent(obj_soal_ori.transform);

        }
        takeout_button.SetActive(false);
    }
    public void UsingHint()
    {
        hint_used++;
        if (needCombine)
        {
            for (int i = obj_need_combine[nomor_soal_combine].obj_combined.Length - 1; i >= 0; i--)
            {
                if (!obj_need_combine[nomor_soal_combine].isCombined[i])
                {
                    text_name_comp.text = obj_need_combine[nomor_soal_combine].obj_combined[i].gameObject.name;
                }
            }
            text_hint.text = "Combine object into " + obj_soal[nomor_soal].name;
        }
        else
        {
            text_name_comp.text = obj_soal[nomor_soal].gameObject.name;
            text_hint.text = "Mount object";

        }
    }

    public void NextCondition()
    {
        collider_rotate_obj.GetComponent<Transform>().transform.eulerAngles = collider_rotate_obj_def;

        DisableEnableBoxColider(true);
        nomor_soal++;

        CheckIfObjNeedCombine();
        AutoSwitchCondition();
        next_buttons.SetActive(false);
    }
    public void AnimationSuccess()
    {
        StartCoroutine(coba());
    }
    IEnumerator coba()
    {
        success_combine.SetActive(true);
        yield return new WaitForSeconds(1f);
        success_combine.SetActive(false);
    }
    public void CompletedAssessment()
    {

        text_total_comp.text = ":   " + total_soal.ToString();
        text_incorrect_comp.text = ":   " + salah_komponen.ToString();
        text_incorrect_pos.text = ":   " + salah_posisi.ToString();
        text_hint_used.text = ":   " + hint_used.ToString();
        text_name_comp.text = "Finish";
        ui_slider_persentase.SetActive(false);
        sc_menu_button.assembly_btn.SetActive(false);
        sc_menu_button.combine_btn.SetActive(false);
    }

    public void Persentase()
    {
        persentase = (((float)installed_comp) / ((float)total_soal)) * 100;
        text_persentase.text = persentase.ToString("F0") + "%";
        slider_persentase.value = persentase;
    }

    public void BackToPosAwal()
    {
        for (int i = 0; i < obj_soal.Length; i++)
        {
            obj_soal[i].transform.position = pos_awal_soal[i];
            if (which_obj_need_combine[i] && !isCombined)
            {
                obj_soal[i].transform.position = center_pos.transform.position;
            }
        }

        SettingPlaceObj();
    }
    public void DisableEnableBoxColider(bool isOn)
    {
        for (int i = 0; i < index_obj_combined.Count; i++)//2 //memindahkan part objek combine ke parent lain sementara
        {
            for (int j = 0; j < obj_need_combine[i].obj_combined.Length; j++)//2
            {
                if (!obj_need_combine[i].isCombined[j])
                {
                    obj_need_combine[i].obj_combined[j].GetComponent<BoxCollider>().enabled = isOn;
                }

            }
        }
     
        for (int i = 0; i < obj_soal.Length; i++)
        {
            if (!which_obj_need_combine[i])
            {
                obj_soal[i].GetComponent<BoxCollider>().enabled = isOn;
            }
        }

    }
    (float, float, float, float) GetMinMaxToleransi(float toleransi, Vector3 pos_soal_now)
    {
        return (pos_soal_now.x - toleransi, pos_soal_now.x + toleransi, pos_soal_now.y - toleransi, pos_soal_now.y + toleransi);
    }

    public void AnswerCheck()
    {
        switch (type)
        {
            case 1:
                salah_posisi++;
                if (isWrongPos)
                {
                    isWrongPos = false;
                    text_hint.text = "Incorrect, Try Again!";
                }
                else
                {
                    isWrongPos = true;
                    text_hint.text = "Incorrect, Try Again!";
                }
                type = 0;
                break;
            case 2:
                salah_komponen++;
                isWrongPos = false;
                if (TryAnother)
                {
                    TryAnother = false;
                    text_hint.text = "Incorrect, Try Again!";

                }
                else
                {
                    TryAnother = true;
                    text_hint.text = "Incorrect, Try Again!";
                }
                type = 0;
                break;
            case 3:
                isWrongPos = false;
                TryAnother = false;
                text_hint.text = "Good Job";
                type = 0;
                break;
            default:
                type = 0;
                break;
        }

    }

    public void UsedTimeCalc(float total_time)
    {
        if (total_time >= 60f)
        {
            minute = total_time / 60f;
            sec = total_time % 60f;
        }
        else
        {
            sec = total_time;
        }

        if (timer >= 60)
        {
            if (minute > 2)
            {
                if (sec > 2)
                {
                    text_time.text = ":   " + minute.ToString("F0") + " Minutes " + sec.ToString("F0") + " Seconds";
                }
                else
                {
                    text_time.text = ":   " + minute.ToString("F0") + " Minutes " + sec.ToString("F0") + " Second";
                }
            }
            else
            {
                if (sec > 2)
                {
                    text_time.text = ":   " + minute.ToString("F0") + " Minute " + sec.ToString("F0") + " Seconds";
                }
                else
                {
                    text_time.text = ":   " + minute.ToString("F0") + " Minute " + sec.ToString("F0") + " Second";
                }
            }
        }
        else
        {
            if (timer > 1) text_time.text = ":   " + sec.ToString("F0") + " Seconds ";
            else text_time.text = ":   " + sec.ToString("F0") + " Second ";
        }
    }


}
