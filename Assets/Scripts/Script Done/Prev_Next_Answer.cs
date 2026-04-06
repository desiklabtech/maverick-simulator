using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class Prev_Next_Answer : MonoBehaviour
{
    public Ref_Assessment_IMAGE Script_Ref_Assessment_IMAGE;
    public bool Use_Image_Question, Use_Image_Answer;
    public TextMeshProUGUI txt_Question;
    public Image img_question;
    public ToggleGroup ToggleGroup_;
    public GameObject[] ABCD_;
    public Toggle[] Toggle_ABCD;
    public TextMeshProUGUI[] txt_ABCD;
    public Image[] Img_ABCD;
    public int Multiple_Choice_Length;
    public int Choose_;
    public bool Show_NextPrev;
    public GameObject button_next, button_prev;
    public int ABCD_Show;
    //[HideInInspector] public int Jumlah_ABCD;
    public int Jumlah_ABCD;
    // Start is called before the first frame update


    bool cek;
    int baca;
    void Start()
    {

        setting_toggle();

        ABCD_Show = 0;
        for (int i = 0; i < ABCD_.Length; i++)
        {
            ABCD_[i].SetActive(false);
        }
        Clear_toggle();
        Set_Show_Toggle();
        ABCD_[0].SetActive(true);
        Set_Active_Button_Next_Prev();

        Debug.Log(Script_Ref_Assessment_IMAGE._question_Condition[Script_Ref_Assessment_IMAGE.Question_number] + " ke");
    }
    private void Update()
    {

    }
    public void setting_toggle()
    {
        Toggle_ABCD = new Toggle[ABCD_.Length];
        for (int i = 0; i < ABCD_.Length; i++)
        {
            Toggle_ABCD[i] = ABCD_[i].GetComponent<Toggle>();
            string nama_toggle = ABCD_[i].name;

            Toggle_ABCD[i].onValueChanged.AddListener(delegate { SetOffToggle(); });
            Toggle_ABCD[i].onValueChanged.AddListener(delegate { Set_Jawaban(nama_toggle); });
        }
    }
    public void SetOffToggle()
    {
        for (int i = 0; i < Toggle_ABCD.Length; i++)
        {
            if (Toggle_ABCD[i])
            {
                ToggleGroup_.allowSwitchOff = false;
            }
        }
    }
    public void Set_Jawaban(string toggle_name)
    {
        string[] str_temp = toggle_name.Split('|');
        int nilai_index = (int.Parse(str_temp[1])) - 1;
        Script_Ref_Assessment_IMAGE.Jawaban_Yg_DiPilih = nilai_index;
    }

    public void Prev_Next_Choose_Answer(bool _Next_) //next dan prev button
    {
        if (_Next_)
        {
            ABCD_Show++;
        }
        else
        {
            ABCD_Show--;
        }

        Set_Show_Toggle();
        Set_Active_Button_Next_Prev();
        Clear_toggle1();
    }

    public void Clear_toggle()
    {
        ToggleGroup_.SetAllTogglesOff();
        ToggleGroup_.allowSwitchOff = true;
        for (int i = 0; i < Toggle_ABCD.Length; i++)
        {
            Toggle_ABCD[i].isOn = false;
        }

    }
    public void Clear_toggle1()
    {
        for (int i = 0; i < Toggle_ABCD.Length; i++)
        {
            Toggle_ABCD[i].isOn = false;
        }
    }

    public void Clear_Total_Toggle()
    {
        for (int i = 0; i < ABCD_.Length; i++)
        {
            ABCD_[i].SetActive(false);
        }
    }
    public void Set_Show_Toggle()
    {
        if (Script_Ref_Assessment_IMAGE.Jawaban_Yg_DiPilih != -1)
        {
            Toggle_ABCD[Script_Ref_Assessment_IMAGE.Jawaban_Yg_DiPilih].isOn = true;
        }

        Clear_Total_Toggle();


        if (Choose_ == 0)
        {
            for (int i = 0; i < ABCD_.Length; i++)
            {
                if (i < Multiple_Choice_Length)
                {
                    ABCD_[i].SetActive(true);
                }
            }
        }
        else if (Choose_ == 2)
        {
            switch (Jumlah_ABCD)
            {
                case 2:
                    for (int i = 0; i < ABCD_.Length; i++)
                    {
                        if (ABCD_Show == 0)
                        {
                            if (i <= 1)
                            {
                                ABCD_[i].SetActive(true);
                            }
                            else
                            {
                                ABCD_[i].SetActive(false);
                            }
                        }
                    }
                    break;
                case 3:
                    for (int i = 0; i < ABCD_.Length; i++)
                    {
                        if (ABCD_Show == 0)
                        {
                            if (i <= 1)
                            {
                                ABCD_[i].SetActive(true);
                            }
                            else
                            {
                                ABCD_[i].SetActive(false);
                            }
                        }
                        else
                        {
                            if (i <= 1)
                            {
                                ABCD_[i].SetActive(false);
                            }
                            else
                            {
                                ABCD_[2].SetActive(true);
                                ABCD_[3].SetActive(false);
                            }
                        }
                    }
                    break;
                case 4:
                    for (int i = 0; i < ABCD_.Length; i++)
                    {
                        if (ABCD_Show == 0)
                        {
                            if (i <= 1)
                            {
                                ABCD_[i].SetActive(true);
                            }
                            else
                            {
                                ABCD_[i].SetActive(false);
                            }
                        }
                        else
                        {
                            if (i <= 1)
                            {
                                ABCD_[i].SetActive(false);
                            }
                            else
                            {
                                ABCD_[i].SetActive(true);
                            }
                        }
                    }
                    break;
            }

        }
        else
        {
            for (int i = 0; i < ABCD_.Length; i++)
            {
                if (i == ABCD_Show)
                {
                    ABCD_[i].SetActive(true);
                }
                else
                {
                    ABCD_[i].SetActive(false);
                }
            }
        }



    }

    public void Set_Active_Button_Next_Prev()
    {
        if (ABCD_Show == 0)
        {
            if (Choose_ == 2 && Jumlah_ABCD == 2)
            {
                button_next.SetActive(false);
                button_prev.SetActive(false);
            }
            else
            {
                button_next.SetActive(true);
                button_prev.SetActive(false);
            }
        }
        else if (ABCD_Show == Choose_ - 1 || (Choose_ == 4 && ABCD_Show == Jumlah_ABCD - 1))
        {
            button_next.SetActive(false);
            button_prev.SetActive(true);
        }
        else
        {
            button_next.SetActive(true);
            button_prev.SetActive(true);
        }
    }
}
