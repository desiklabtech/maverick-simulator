using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System;

[System.Serializable]
public struct ListObjOff
{
    public int[] list_comp;
}

public class Component_Location_Assessment : MonoBehaviour
{
    [Header("Please Fill object and The Description")]
    public GameObject[] question_obj;
    public List<string> hint_description = new List<string>();
    public ListObjOff[] obj_off;
    public GameObject comp_material;
    public GameObject comp_trans;
    public GameObject comp_material_other;
    public GameObject comp_trans_other;
    [Header("Please Don't Change")]
    public TextMeshProUGUI question;
    public TextMeshProUGUI total_question, time, total_correct, hint_used;
    public GameObject correct_tips;
    public GameObject incorrect_tips;
    public GameObject btn_hint, btn_try, btn_next;
    public GameObject panel_result;
    public GameObject rotate_panel;
    public GameObject hint_rotate;
    public Sprite[] image_number;
    public Image[] angka_depan;
    public Image[] angka_belakang;
    public Transform content_angka_depan;
    public Transform content_angka_belakang;
    public float timer, countdown_timer;
    public int hint_count;
    public float minute, sec;
    [HideInInspector] public static int num_quest;
    public int correct;
    [HideInInspector] public bool isLoop, isComplete, isCountdown, isMoveFront, isMoveBack;
    public static int total_quest_remaining, total_quest;

    [HideInInspector] public bool[] answered_quest;
    [HideInInspector] public bool[] answered_quest_correct;
    public string answered_quest_correct_str;
    public string answered_quest_str;

    [HideInInspector] public int sisa_question;
    [HideInInspector] public string[] QR_, prev_QR;
    Vector3 pos_awal, pos_akhir;

    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1;

        pos_awal = content_angka_depan.transform.localPosition;
        pos_akhir = content_angka_belakang.transform.localPosition;

        content_angka_depan.transform.localPosition = pos_akhir;
        content_angka_belakang.transform.localPosition = pos_akhir;

        answered_quest = new bool[question_obj.Length];
        answered_quest_correct = new bool[question_obj.Length];
        total_quest = question_obj.Length;
        total_quest_remaining = total_quest;
        for (int i = 0; i < question_obj.Length; i++)
        {
            answered_quest_str += "1";
            answered_quest_correct_str += "1";
        }

        isComplete = false;

        QR_ = new string[2];
        prev_QR = new string[2];
        //set nilai jika user klik button back dan soal masih berjalan
        minute = PlayerPrefs.GetFloat("PP_minute_CLA" + Application.productName + SceneManager.GetActiveScene().buildIndex, 0);
        Debug.Log(minute);
        sec = PlayerPrefs.GetFloat("PP_sec_CLA" + Application.productName + SceneManager.GetActiveScene().buildIndex, 0);
        hint_count = PlayerPrefs.GetInt("PP_hint_CLA" + Application.productName + SceneManager.GetActiveScene().buildIndex, 0);
        num_quest = PlayerPrefs.GetInt("PP_num_quest" + Application.productName + SceneManager.GetActiveScene().buildIndex, 0);
        timer = PlayerPrefs.GetFloat("PP_Timer_CLA" + Application.productName + SceneManager.GetActiveScene().buildIndex, 0);
        total_quest_remaining = PlayerPrefs.GetInt("PP_total_quest_remaining" + Application.productName + SceneManager.GetActiveScene().buildIndex, total_quest_remaining);
        QR_[0] = PlayerPrefs.GetString("PP_QR_[0]" + Application.productName + SceneManager.GetActiveScene().buildIndex, QR_[0]);
        QR_[1] = PlayerPrefs.GetString("PP_QR_[1]" + Application.productName + SceneManager.GetActiveScene().buildIndex, QR_[1]);
        answered_quest_correct_str = PlayerPrefs.GetString("PP_answered_quest_correct_str" + Application.productName + SceneManager.GetActiveScene().buildIndex, answered_quest_correct_str);
        answered_quest_str = PlayerPrefs.GetString("PP_answered_quest_str" + Application.productName + SceneManager.GetActiveScene().buildIndex, answered_quest_str);

        question.text = "Please click or press the " + question_obj[num_quest].name;
        if (rotate_panel != null)
        {
            rotate_panel.SetActive(true);

        }
        for (int i = 0; i < question_obj.Length; i++)
        {
            answered_quest[i] = answered_quest_str[i] == '1';
            answered_quest_correct[i] = answered_quest_correct_str[i] == '1';
        }
        int sisa_question_temp = total_quest_remaining;
        if (sisa_question_temp < 10)
        {
            prev_QR[0] = "1";
            if (int.Parse(sisa_question_temp.ToString()) == 9)
            {
                prev_QR[1] = (int.Parse(sisa_question_temp.ToString()) - 1).ToString();
            }
            else
            {
                prev_QR[1] = (int.Parse(sisa_question_temp.ToString()) + 1).ToString();
            }
        }
        else
        {
            if (int.Parse(sisa_question_temp.ToString().Substring(0, 1)) == 9)
            {
                prev_QR[0] = (int.Parse(sisa_question_temp.ToString().Substring(0, 1)) - 1).ToString();
            }
            else
            {
                prev_QR[0] = (int.Parse(sisa_question_temp.ToString().Substring(0, 1)) + 1).ToString();
            }


            if (int.Parse(sisa_question_temp.ToString().Substring(1)) == 9)
            {
                prev_QR[1] = (int.Parse(sisa_question_temp.ToString().Substring(1)) - 1).ToString();
            }
            else
            {
                prev_QR[1] = (int.Parse(sisa_question_temp.ToString().Substring(1)) + 1).ToString();
            }
        }
        CountdownAnimation();
        SetObjOff();
        SetObjTransOff();
        QuestionAndHintDesc();
        TotalCorrectAnswer();
        Result();

    }

    // Update is called once per frame
    void Update()
    {
        if (total_quest_remaining != 0)
        {
            timer += Time.deltaTime;
            PlayerPrefs.SetFloat("PP_Timer_CLA" + Application.productName + SceneManager.GetActiveScene().buildIndex, timer);
            UsedTimeCalc(timer);
        }
        if (isCountdown)
        {
            if (countdown_timer < 1)
            {
                countdown_timer += Time.deltaTime;
            }
            else
            {
                countdown_timer = 1;
                isCountdown = false;
            }
            if (isMoveFront)
            {
                content_angka_depan.localPosition = new Vector3(pos_awal.x, pos_awal.y + (countdown_timer * 117), pos_awal.z);
            }
            if (isMoveBack)
            {
                content_angka_belakang.localPosition = new Vector3(pos_awal.x, pos_awal.y + (countdown_timer * 117), pos_awal.z);
            }

            if (content_angka_depan.localPosition.y == pos_awal.y + 117)
            {
                prev_QR[0] = QR_[0];
                isMoveFront = false;
            }

            if (content_angka_belakang.localPosition.y == pos_awal.y + 117)
            {
                prev_QR[1] = QR_[1];
                isMoveBack = false;
            }
        }

    }

    #region convert bool to string
    public void ConvertBoolToString()
    {
        answered_quest_correct_str = BoolArrayToBinaryString(answered_quest_correct);
        answered_quest_str = BoolArrayToBinaryString(answered_quest);

        PlayerPrefs.SetString("PP_answered_quest_correct_str" + Application.productName, answered_quest_correct_str);
        PlayerPrefs.SetString("PP_answered_quest_str" + Application.productName, answered_quest_str);
    }

    string BoolArrayToBinaryString(bool[] boolArray)
    {
        string binaryString = "";

        foreach (bool value in boolArray)
        {
            binaryString += value ? "1" : "0";
        }

        return binaryString;
    }
    #endregion

    public void CheckAnswer(bool isTrue)
    {
        btn_next.SetActive(true);
        btn_hint.SetActive(!isTrue);
        btn_try.SetActive(!isTrue);
        correct_tips.SetActive(isTrue);
        incorrect_tips.SetActive(!isTrue);
        EnableCollider(false);
        answered_quest[num_quest] = isTrue;
        if (isTrue)
        {
            HideAllObj(isTrue);
            total_quest_remaining--;
            PlayerPrefs.SetInt("PP_total_quest_remaining" + Application.productName + SceneManager.GetActiveScene().buildIndex, total_quest_remaining);
        }
        else
        {
            answered_quest_correct[num_quest] = false;
        }
        ConvertBoolToString();
        CountdownAnimation();
    }

    public void NextQuestion()
    {
        HideAllObj(false);
        EnableCollider(true);
        HideUI();
        CheckQuestionRemaining();
        TotalCorrectAnswer();
        QuestionAndHintDesc();
        Result();
        SetObjOff();
        SetObjTransOff();
    }
    public void TryAgainQuestion()
    {
        HideUI();
        EnableCollider(true);
        QuestionAndHintDesc();
        SetObjOff();
        SetObjTransOff();
    }

    public void HintQuestion()
    {
        hint_count++;
        PlayerPrefs.SetInt("PP_hint_CLA" + Application.productName + SceneManager.GetActiveScene().buildIndex, hint_count);

        HideUI();
        btn_next.SetActive(true);
        btn_try.SetActive(true);
        question.text = hint_description[num_quest];
    }

    public void HideAllObj(bool isShow)
    {
        comp_material_other.gameObject.SetActive(!isShow);
        comp_trans_other.gameObject.SetActive(true);

        for (int i = 0; i < question_obj.Length; i++)
        {
            comp_material.transform.GetChild(i).gameObject.SetActive(!isShow);
            comp_trans.transform.GetChild(i).gameObject.SetActive(true);
        }
        comp_material.transform.GetChild(num_quest).gameObject.SetActive(true);
        comp_trans.transform.GetChild(num_quest).gameObject.SetActive(!isShow);
    }

    public void SetObjTransOff()
    {

        for (int i = 0; i < question_obj.Length; i++)//3
        {
            comp_trans.transform.GetChild(i).gameObject.SetActive(false);

            for (int j = 0; j < obj_off[num_quest].list_comp.Length; j++)//2
            {       
                if (i == obj_off[num_quest].list_comp[j])
                {
                    comp_trans.transform.GetChild(i).gameObject.SetActive(true);
                }            
            }
            comp_trans_other.gameObject.SetActive(false);
        }

        if (obj_off[num_quest].list_comp.Length == 0)
        {
            for (int i = 0; i < question_obj.Length; i++)
            {
                comp_trans.transform.GetChild(i).gameObject.SetActive(false);
            }
        }
    }


    public void SetObjOff()
    {
        if (obj_off[num_quest].list_comp.Length > 0)
        {
            for (int i = 0; i < obj_off[num_quest].list_comp.Length; i++)
            {
                comp_material.transform.GetChild(obj_off[num_quest].list_comp[i]).gameObject.SetActive(false);
            }
        }
    }

    public void EnableCollider(bool isEnable)
    {
        BoxCollider[] box_cols = comp_material.GetComponentsInChildren<BoxCollider>();
        for (int i = 0; i < box_cols.Length; i++)
        {
            box_cols[i].enabled = isEnable;
        }
    }

    public void HideUI()
    {
        btn_next.SetActive(false);
        btn_hint.SetActive(false);
        btn_try.SetActive(false);
        correct_tips.SetActive(false);
        incorrect_tips.SetActive(false);
    }

    public void Result()
    {
        if (total_quest_remaining == 0)
        {
            if (rotate_panel != null)
            {
                rotate_panel.SetActive(false);
                hint_rotate.SetActive(false);
            }
            comp_material.SetActive(false);
            comp_trans.SetActive(false);
            panel_result.SetActive(true);

            total_question.text = ":   " + question_obj.Length.ToString();
            total_correct.text = ":   " + correct.ToString();
            hint_used.text = ":   " + hint_count.ToString();

            if (timer >= 60)
            {
                if (minute > 2)
                {
                    if (sec > 2)
                    {
                        time.text = ":   " + minute.ToString("F0") + " Minutes " + sec.ToString("F0") + " Seconds";
                    }
                    else
                    {
                        time.text = ":   " + minute.ToString("F0") + " Minutes " + sec.ToString("F0") + " Second";
                    }
                }
                else
                {
                    if (sec > 2)
                    {
                        time.text = ":   " + minute.ToString("F0") + " Minute " + sec.ToString("F0") + " Seconds";
                    }
                    else
                    {
                        time.text = ":   " + minute.ToString("F0") + " Minute " + sec.ToString("F0") + " Second";
                    }
                }
            }
            else
            {
                if (timer > 1) time.text = ":   " + sec.ToString("F0") + " Seconds ";
                else time.text = ":   " + sec.ToString("F0") + " Second ";
            }
        }
    }
    public void TotalCorrectAnswer()
    {
        if (total_quest_remaining == 0)
        {
            for (int i = 0; i < answered_quest_correct.Length; i++)
            {
                if (answered_quest_correct[i])
                {
                    correct++;
                }
            }
        }
    }
    public void QuestionAndHintDesc()
    {
        if (total_quest_remaining == 0)
        {
            question.text = "You've answered all the Questions";
        }
        else
        {
            question.text = "Please click or press the " + question_obj[num_quest].name;
        }
    }
    public void CheckQuestionRemaining()
    {
        num_quest++;
        if (num_quest > question_obj.Length - 1)
        {
            num_quest = 0;
            isLoop = true;
        }

        if (isLoop)
        {
            for (int i = 0; i < answered_quest.Length; i++)
            {
                if (answered_quest[num_quest] && total_quest_remaining != 0)
                {
                    num_quest++;
                    if (num_quest > question_obj.Length - 1)
                    {
                        num_quest = 0;
                    }
                }
            }
        }
        PlayerPrefs.SetInt("PP_num_quest" + Application.productName + SceneManager.GetActiveScene().buildIndex, num_quest);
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
        PlayerPrefs.SetFloat("PP_minute_CLA" + Application.productName + SceneManager.GetActiveScene().buildIndex, minute);
        PlayerPrefs.SetFloat("PP_sec_CLA" + Application.productName + SceneManager.GetActiveScene().buildIndex, sec);

    }
    public void ResetPlayerPrefs()
    {
        num_quest = 0;
        timer = 0;
        PlayerPrefs.SetInt("PP_total_quest_remaining" + Application.productName + SceneManager.GetActiveScene().buildIndex, total_quest);
        PlayerPrefs.SetInt("PP_num_quest" + Application.productName + SceneManager.GetActiveScene().buildIndex, num_quest);
        PlayerPrefs.SetFloat("PP_Timer_CLA" + Application.productName + SceneManager.GetActiveScene().buildIndex, timer);
        PlayerPrefs.SetFloat("PP_hint_CLA" + Application.productName + SceneManager.GetActiveScene().buildIndex, 0);
        string answered_quest_str_temp = "";
        string answered_quest_correct_str_temp = "";
        for (int i = 0; i < question_obj.Length; i++)
        {
            answered_quest_str_temp += "1";
            answered_quest_correct_str_temp += "1";
        }
        PlayerPrefs.SetString("PP_answered_quest_correct_str" + Application.productName + SceneManager.GetActiveScene().buildIndex, answered_quest_correct_str_temp);
        PlayerPrefs.SetString("PP_answered_quest_str" + Application.productName + SceneManager.GetActiveScene().buildIndex, answered_quest_str_temp);
    }
    public void CountdownAnimation()
    {

        countdown_timer = 0;

        if (total_quest_remaining < 10)
        {
            QR_[0] = "0";
            QR_[1] = total_quest_remaining.ToString();
        }
        else
        {
            QR_[0] = total_quest_remaining.ToString().Substring(0, 1);
            QR_[1] = total_quest_remaining.ToString().Substring(1);
        }
        PlayerPrefs.SetString("PP_QR_[0]" + Application.productName + SceneManager.GetActiveScene().buildIndex, QR_[0]);
        PlayerPrefs.SetString("PP_QR_[1]" + Application.productName + SceneManager.GetActiveScene().buildIndex, QR_[1]);

        if (QR_[0] != prev_QR[0])
        {
            isMoveFront = true;
            angka_depan[1].sprite = image_number[int.Parse(QR_[0])];
            angka_depan[0].sprite = image_number[int.Parse(prev_QR[0])];
        }

        if (QR_[1] != prev_QR[1])
        {
            isMoveBack = true;
            angka_belakang[1].sprite = image_number[int.Parse(QR_[1])];
            angka_belakang[0].sprite = image_number[int.Parse(prev_QR[1])];
        }

        if ((QR_[0] != prev_QR[0]) ||
             (QR_[1] != prev_QR[1]))
        {
            isCountdown = true;
        }
    }
}