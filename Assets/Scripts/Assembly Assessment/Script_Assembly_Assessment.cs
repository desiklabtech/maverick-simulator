using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class Script_Assembly_Assessment : MonoBehaviour
{
    [Header("Please Fill object and The Description")]
    public GameObject[] obj_contoh;
    public GameObject[] obj_soal;
    public GameObject obj_soal_temp, obj_soal_ori;
    public float Jarak_Soal_Dan_Contoh;

    [Header("Please Don't Change")]
    public Slider slider_persentase;
    public TextMeshProUGUI text_hint, text_name_comp;
    public TextMeshProUGUI text_time, text_total_comp, text_incorrect_comp, text_incorrect_pos, text_hint_used, text_persentase;
    public GameObject final_result, hint_info, text_drop_here, persentase_info;
    public GameObject text_tooltip_rotate;
    public GameObject false_panel, correct_panel;
    public BoxCollider obj_contoh_colider;
    public Camera camera_assessment;
    [HideInInspector] public Vector3[] pos_awal_soal;
    [HideInInspector] public Vector3[] pos_contoh;
    [HideInInspector] public Vector3[] pos_soal;
    public convert_number_to_word script_convert_number;

    //HELP TOOL
    public int dummy_value;
    public int nomor_soal, total_soal, no_obj_now, installed_comp, hint_used;
    public float persentase, minute, sec, timer;
    [HideInInspector] public int salah_posisi, salah_komponen;
    [HideInInspector] public float minimum_nilai_toleransi_x, maximum_nilai_toleransi_x;
    [HideInInspector] public float minimum_nilai_toleransi_y, maximum_nilai_toleransi_y;
    [HideInInspector] public bool isQuestion, isWrongPos, isCek, TryAnother, inUse;
    [HideInInspector] public int type;

    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1;

        total_soal = obj_soal.Length;
        pos_awal_soal = new Vector3[total_soal];
        pos_contoh = new Vector3[total_soal];
        pos_soal = new Vector3[total_soal];
        persentase_info.SetActive(true);
        for (int i = 0; i < total_soal; i++)
        {
            pos_awal_soal[i] = obj_soal[i].transform.position;
            pos_contoh[i] = obj_contoh[i].transform.position;
            pos_soal[i] = obj_soal[i].transform.position;
            obj_contoh[i].SetActive(false);
        }
        Persentase();
        obj_contoh_colider.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        //untuk melihat max dan min jarak antar soal dan contoh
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
                
                if (!isQuestion)
                {
                    BackToPosAwal();   
                    if(nomor_soal != no_obj_now)
                    {
                        type = 2;
                    }
                    else
                    {
                        type = 1;
                    }
                }
                else
                {
                    if (nomor_soal == 0)
                    {
                        obj_contoh_colider.enabled = true;
                        CorrectPositionAndQuestion();
                        text_drop_here.SetActive(false);
                        text_tooltip_rotate.SetActive(true);
                        type = 3;
                    }
                    else if (obj_soal[nomor_soal].transform.position.x > minimum_nilai_toleransi_x && obj_soal[nomor_soal].transform.position.x < maximum_nilai_toleransi_x && obj_soal[nomor_soal].transform.position.y > minimum_nilai_toleransi_y && obj_soal[nomor_soal].transform.position.y < maximum_nilai_toleransi_y)
                    {
                        CorrectPositionAndQuestion();
                        type = 3;
                    }
                    else
                    {
                        BackToPosAwal();
                        type = 1;
                    }
                }
                inUse = false;

            }
            AnswerCheck();
            Convert();
            text_name_comp.text = script_convert_number.word + " Components Name";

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

        Persentase();

        if (nomor_soal < total_soal - 1)
        {
            nomor_soal++;
        }
        else
        {
            final_result.SetActive(true);
            hint_info.SetActive(false);
            CompletedAssessment();
        }
        

    }
    public void UsingHint()
    {
        hint_used++;
        text_name_comp.text = obj_soal[nomor_soal].gameObject.name;
    }
    public void CompletedAssessment()
    {  
        text_total_comp.text = ":   " + total_soal.ToString();
        text_incorrect_comp.text = ":   " + salah_komponen.ToString();
        text_incorrect_pos.text = ":   " + salah_posisi.ToString();
        text_hint_used.text = ":   " + hint_used.ToString();
        text_name_comp.text = "Finish";
        persentase_info.SetActive(false);

    }

    public void Persentase()
    {
        persentase = (((float)installed_comp) / ((float)total_soal)) * 100;
        slider_persentase.value = persentase;
        text_persentase.text = persentase.ToString("F0") + "%";
    }
    public void BackToPosAwal()
    {
        for (int i = 0; i < obj_soal.Length; i++)
        {
            obj_soal[i].transform.position = pos_awal_soal[i];
        }
    }

 
    (float, float, float, float) GetMinMaxToleransi(float toleransi, Vector3 pos_soal_now)
    {
        return (pos_soal_now.x - toleransi, pos_soal_now.x + toleransi, pos_soal_now.y - toleransi, pos_soal_now.y + toleransi);
    }

    public void FalseTruePanelOnOff(bool panel_salah, bool panel_benar)
    {
        correct_panel.SetActive(panel_benar);
        false_panel.SetActive(panel_salah);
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
                FalseTruePanelOnOff(true, false);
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
                FalseTruePanelOnOff(true, false);

                type = 0;
                break;
            case 3:
                isWrongPos = false;
                TryAnother = false;
                text_hint.text = "Good Job";
                type = 0;
                FalseTruePanelOnOff(false, true);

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

    #region Fungsi untuk convert number ke word

    public void Convert()
    {
        script_convert_number.number = nomor_soal + 1;
        ConvertNumberToWord(script_convert_number.number);
    }

    string ConvertNumberToWord(int number)
    {
        if(number < 10)
        {
            GetTheUnits(number);
        }else if(number < 20)
        {
            GetTheUnitsTeens(number);
        }else if(number < 100)
        {
            GetTheUnitsTens(number);
        }

        return script_convert_number.word;
    }
    string GetTheUnits(int number)
    {
        script_convert_number.word = script_convert_number.ones[number];
        return script_convert_number.word;
    }

    string GetTheUnitsTeens(int number)
    {
        script_convert_number.word = script_convert_number.teens[number - 10];
        return script_convert_number.word;
    }

    string GetTheUnitsTens(int number)
    {

        script_convert_number.word = script_convert_number.tens[number /10] + ((number % 10 != 0) ? " " + GetTheUnits(number % 10 ) : "");

        return script_convert_number.word;

    }
    #endregion
}
