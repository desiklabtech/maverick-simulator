using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

[System.Serializable]
public struct ListObjOff2
{
    public int[] list_comp;
}

public class Component_Location_Assessment2 : MonoBehaviour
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
    public Image fill_question_remaining;
    public TextMeshProUGUI text_question_remaining;
    [HideInInspector] public int sisa_question;


    public float fill_tujuan;
    public float fill_progress;

    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1;


        answered_quest = new bool[question_obj.Length];
        answered_quest_correct = new bool[question_obj.Length];
        total_quest = question_obj.Length;
        total_quest_remaining = total_quest;
        Debug.Log(total_quest);
        for (int i = 0; i < question_obj.Length; i++)
        {
            answered_quest_str += "1";
            answered_quest_correct_str += "1";
        }

        isComplete = false;

        //set nilai jika user klik button back dan soal masih berjalan
        minute = PlayerPrefs.GetFloat("PP_minute_CLA" + Application.productName, 0);
        sec = PlayerPrefs.GetFloat("PP_sec_CLA" + Application.productName, 0);
        hint_count = PlayerPrefs.GetInt("PP_hint_CLA" + Application.productName, 0);
        num_quest = PlayerPrefs.GetInt("PP_num_quest" + Application.productName, 0);
        timer = PlayerPrefs.GetFloat("PP_Timer_CLA" + Application.productName, 0);
        total_quest_remaining = PlayerPrefs.GetInt("PP_total_quest_remaining" + Application.productName, total_quest_remaining);

        answered_quest_correct_str = PlayerPrefs.GetString("PP_answered_quest_correct_str" + Application.productName, answered_quest_correct_str);
        answered_quest_str = PlayerPrefs.GetString("PP_answered_quest_str" + Application.productName, answered_quest_str);

        question.text = "Please click or press the " + question_obj[num_quest].name;

        for (int i = 0; i < question_obj.Length; i++)
        {
            answered_quest[i] = answered_quest_str[i] == '1';
            answered_quest_correct[i] = answered_quest_correct_str[i] == '1';
        }

        SetObjOff();
        QuestionAndHintDesc();
        TotalCorrectAnswer();

        Result();
        AnimationFillQuestionRemaining();

        fill_tujuan = (1f - 0f) * ((float)total_quest_remaining - 3f) / (0f - 3f);
        if (fill_progress < fill_tujuan)
        {
            fill_progress += Time.deltaTime / 1f;

            if (fill_progress > fill_tujuan)
            {
                fill_progress = fill_tujuan;
                fill_question_remaining.fillAmount = fill_progress;
            }
            fill_question_remaining.fillAmount = fill_progress;

        }
    }

    // Update is called once per frame
    void Update()
    {
        if (total_quest_remaining != 0)
        {
            timer += Time.deltaTime;
            PlayerPrefs.SetFloat("PP_Timer_CLA" + Application.productName, timer);
            UsedTimeCalc(timer);


            fill_tujuan = (1f - 0f) * ((float)total_quest_remaining - 3f) / (0f - 3f);
            if (fill_progress < fill_tujuan)
            {
                fill_progress += Time.deltaTime / 1f;

                if (fill_progress > fill_tujuan)
                {
                    fill_progress = fill_tujuan;
                    fill_question_remaining.fillAmount = fill_progress;
                }
                fill_question_remaining.fillAmount = fill_progress;

            }

        }
        else
        {

            fill_tujuan = (1f - 0f) * ((float)total_quest_remaining - 3f) / (0f - 3f);
            if (fill_progress < fill_tujuan)
            {
                fill_progress += Time.deltaTime / 1f;

                if (fill_progress > fill_tujuan)
                {
                    fill_progress = fill_tujuan;
                    fill_question_remaining.fillAmount = fill_progress;

                }
                fill_question_remaining.fillAmount = fill_progress;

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
        HideAllObj(isTrue);
        EnableCollider(false);
        answered_quest[num_quest] = isTrue;
        if (isTrue)
        {
            total_quest_remaining--;
            PlayerPrefs.SetInt("PP_total_quest_remaining" + Application.productName, total_quest_remaining);
        }
        else
        {
            answered_quest_correct[num_quest] = false;
        }
        ConvertBoolToString();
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
        AnimationFillQuestionRemaining();

    }
    public void TryAgainQuestion()
    {
        HideUI();
        EnableCollider(true);
        QuestionAndHintDesc();
        SetObjOff();
    }

    public void HintQuestion()
    {
        hint_count++;
        PlayerPrefs.SetInt("PP_hint_CLA" + Application.productName, hint_count);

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
        comp_trans.transform.GetChild(num_quest).gameObject.SetActive(false);
    }


    public void SetObjOff()
    {
        if(num_quest != total_quest)
        {
            if (obj_off[num_quest].list_comp.Length > 0)
            {
                for (int i = 0; i < obj_off[num_quest].list_comp.Length; i++)
                {
                    comp_material.transform.GetChild(obj_off[num_quest].list_comp[i]).gameObject.SetActive(false);
                }
            }
        }      
    }

    public void EnableCollider(bool isEnable)
    {
        for (int i = 0; i < question_obj.Length; i++)
        {
            question_obj[i].GetComponent<BoxCollider>().enabled = isEnable;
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
            num_quest = total_quest;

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
                }
            }
        }
        PlayerPrefs.SetInt("PP_num_quest" + Application.productName, num_quest);
    }

    public void AnimationFillQuestionRemaining()
    {
        text_question_remaining.text = total_quest_remaining.ToString();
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
        PlayerPrefs.SetFloat("PP_minute_CLA" + Application.productName, minute);
        PlayerPrefs.SetFloat("PP_sec_CLA" + Application.productName, sec);

    }
    public void ResetPlayerPrefs()
    {
        num_quest = 0;
        timer = 0;
        PlayerPrefs.SetInt("PP_total_quest_remaining" + Application.productName, total_quest);
        PlayerPrefs.SetInt("PP_num_quest" + Application.productName, num_quest);
        PlayerPrefs.SetFloat("PP_Timer_CLA" + Application.productName, timer);
        PlayerPrefs.SetFloat("PP_hint_CLA" + Application.productName, 0);
        string answered_quest_str_temp = "";
        string answered_quest_correct_str_temp = "";
        for (int i = 0; i < question_obj.Length; i++)
        {
            answered_quest_str_temp += "1";
            answered_quest_correct_str_temp += "1";
        }
        PlayerPrefs.SetString("PP_answered_quest_correct_str" + Application.productName, answered_quest_correct_str_temp);
        PlayerPrefs.SetString("PP_answered_quest_str" + Application.productName, answered_quest_str_temp);
    }

}