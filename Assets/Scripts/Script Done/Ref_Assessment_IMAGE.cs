using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]public class Sprite_Group
{
    public Sprite[] Image_Sprite_Group;
}
public class Ref_Assessment_IMAGE : MonoBehaviour
{
    public int[] Type_Question_;
    public string[] Question_;
    public Sprite[] Img_Question_;
    public string[] Multiple_Choice_;
    public Sprite_Group[] Multiple_Choice_Image;
    public int[] Answer_;

    [Header("Don't Setting")]
    public bool All_Question_Finish;
    public int Question_number;
    public int Jawaban_Yg_DiPilih;
    [HideInInspector] public int Correct, Question_Sudah_Benar;
    [HideInInspector] public float Timer;
    public GameObject Panel_Correct, Panel_Incorrect, Panel_Empty_Answer, Panel_Result, Panel_Penghalang;
    public GameObject But_Submit, But_Retry, But_Next_Question;
    public Prev_Next_Answer[] Script_Question;

    public int[] _question_Condition; //-1=belum pernah muncul , 0=jawaban masih salah, 1=jawaban benar 
    
    public TextMeshProUGUI[] Txt_ResultValue;
    //Question Remaining
    int Sisa_Question;
    public Sprite[] img_number;
    public Image img_depan_awal, img_depan_akhir, img_belakang_awal, img_belakang_akhir;
    public Transform konten_QR_depan, konten_QR_belakang;
    string[] QR_, prev_QR;
    Vector3 pos_awal, pos_akhir;
    float Timer_quest_remaining;
    int menit, detik;
    bool gerak_depan, gerak_belakang, gerak_jalan;

    // Start is called before the first frame update
    void Awake()
    {
        Time.timeScale = 1;//untuk memastikan timescale 1
        //untuk membuat playerpref _question_Condition
        _question_Condition = new int[Type_Question_.Length];
        string str_quest_cond = "";
        for (int i = 0; i < _question_Condition.Length; i++)
        {
            if (i == _question_Condition.Length - 1)
            {
                str_quest_cond += "-1";
            }
            else
            {
                str_quest_cond += "-1|";
            }
        }
        string str_PP_question_Condition = PlayerPrefs.GetString("PP_Quest_Cond_" + Application.productName, str_quest_cond);

        //untuk mengisi _question_Condition sesuai playerpref
        string[] str_PP_question_Condition_array = str_PP_question_Condition.Split('|');
        for (int i = 0; i < _question_Condition.Length; i++)
        {
            _question_Condition[i] = int.Parse(str_PP_question_Condition_array[i]);
        }

        Question_number = PlayerPrefs.GetInt("PP_Quest_Num_" + Application.productName, 0);
        Timer = PlayerPrefs.GetFloat("PP_Quest_Remain_" + Application.productName, 0);
        Correct= PlayerPrefs.GetInt("PP_Correct_" + Application.productName, 0);

        _Check_Result_or_show_question(); //mengecek yg muncul panel result atau soal

        //setting Question Remaining
        pos_awal = konten_QR_depan.transform.localPosition;
        pos_akhir = konten_QR_belakang.transform.localPosition;
        konten_QR_depan.transform.localPosition = pos_akhir;
        konten_QR_belakang.transform.localPosition = pos_akhir;
        QR_ = new string[2];
        prev_QR = new string[2];
        int sisa_question_temp = Type_Question_.Length;
        if (sisa_question_temp < 10)
        {
            prev_QR[0] = "1";
            prev_QR[1] = (int.Parse(sisa_question_temp.ToString()) + 1).ToString();
        }
        else
        {
            prev_QR[0] = (int.Parse(sisa_question_temp.ToString().Substring(0, 1)) + 1).ToString();
            prev_QR[1] = (int.Parse(sisa_question_temp.ToString().Substring(1)) + 1).ToString();
        }


        Question_Sudah_Benar=PlayerPrefs.GetInt("PP_Quest_benar_" + Application.productName, 0);
        Sisa_Question = Type_Question_.Length - Question_Sudah_Benar;

        SetQuestionRemaining();
    }

    // Update is called once per frame
    void Update()
    {

        if (!Panel_Result.activeSelf) // bila Result Tidak muncul timer berjalan trus
        {
            Timer += Time.deltaTime;
            PlayerPrefs.SetFloat("PP_Quest_Remain_" + Application.productName, Timer);
        }

        if (gerak_jalan) //settingan jalan Question Remaining
        {
            if (Timer_quest_remaining < 1)
            {
                Timer_quest_remaining += Time.deltaTime;
            }
            else
            {
                Timer_quest_remaining = 1;
                gerak_jalan = false;
            }

            if (gerak_depan)
            {
                konten_QR_depan.localPosition = new Vector3(pos_awal.x, pos_awal.y + (Timer_quest_remaining * 101), pos_awal.z);
            }

            if (gerak_belakang)
            {
                konten_QR_belakang.localPosition = new Vector3(pos_awal.x, pos_awal.y + (Timer_quest_remaining * 101), pos_awal.z);
            }

            if (konten_QR_depan.localPosition.y == pos_awal.y + 101)
            {
                prev_QR[0] = QR_[0];
                gerak_depan = false;
            }

            if (konten_QR_belakang.localPosition.y == pos_awal.y + 101)
            {
                prev_QR[1] = QR_[1];
                gerak_belakang = false;
            }
        }
    }

    public void show_question()
    {
        Panel_Penghalang.SetActive(false); //menghilangkan panel penghalang

        for (int i = 0; i < Script_Question.Length; i++) // untuk menampilkan type question
        {
            if (i == Type_Question_[Question_number])
            {
                Script_Question[i].gameObject.SetActive(true);
            }
            else
            {
                Script_Question[i].gameObject.SetActive(false);
            }
        }

        Script_Question[Type_Question_[Question_number]].txt_Question.text = Question_[Question_number];  // untuk menampilkan text question

        if (Script_Question[Type_Question_[Question_number]].Use_Image_Question)   // untuk menampilkan image question
        {
            Script_Question[Type_Question_[Question_number]].img_question.sprite = Img_Question_[Question_number];
        }
        
        show_Multiple_Choice_(); 

    }

    public void show_Multiple_Choice_()
    {
        Jawaban_Yg_DiPilih = -1; //mereset pilihan jawaban user

        //Set text length
        string[] txt_ABCD_Value = Multiple_Choice_[Question_number].Split('|'); 

        //Set Image length
        Sprite[] img_ABCD_Value = Multiple_Choice_Image[Question_number].Image_Sprite_Group;

        //Set Toggle Length
        if (txt_ABCD_Value.Length >= img_ABCD_Value.Length)
        {
            Script_Question[Type_Question_[Question_number]].Jumlah_ABCD = txt_ABCD_Value.Length;
        }
        else if (img_ABCD_Value.Length > txt_ABCD_Value.Length)
        {
            Script_Question[Type_Question_[Question_number]].Jumlah_ABCD = img_ABCD_Value.Length;
        }

        //Set txt Value
        for (int i = 0; i < txt_ABCD_Value.Length; i++)
        {
            Script_Question[Type_Question_[Question_number]].txt_ABCD[i].text = txt_ABCD_Value[i];
        }

        //Set img Value
        for (int i = 0; i < img_ABCD_Value.Length; i++)
        {
            Script_Question[Type_Question_[Question_number]].Img_ABCD[i].sprite = img_ABCD_Value[i];
        }

        //Refresh Toggle
        Script_Question[Type_Question_[Question_number]].Clear_toggle();
        Script_Question[Type_Question_[Question_number]].Multiple_Choice_Length = txt_ABCD_Value.Length;
        Script_Question[Type_Question_[Question_number]].Set_Show_Toggle();
        Script_Question[Type_Question_[Question_number]].Set_Active_Button_Next_Prev();
    }

    public void _Btn_Submit()
    {
        Panel_Empty_Answer.SetActive(false);
        Panel_Correct.SetActive(false);
        Panel_Incorrect.SetActive(false);

        if (Jawaban_Yg_DiPilih == -1) //bila answer empty
        {
            Panel_Empty_Answer.SetActive(true);
        }
        else if (Jawaban_Yg_DiPilih == Answer_[Question_number]) //bila answer correct
        {
            Panel_Correct.SetActive(true);
            But_Submit.SetActive(false);
            But_Next_Question.SetActive(true);

            if (_question_Condition[Question_number] == -1)
            {
                Correct++;
            }

            _question_Condition[Question_number] = 1;
            Panel_Penghalang.SetActive(true); //menampilkan panel penghalang untuk menghalangi user mengklik jawaban ulang
        }
        else if (Jawaban_Yg_DiPilih != Answer_[Question_number]) //bila answer Inccorrect
        {
            Panel_Incorrect.SetActive(true);
            But_Submit.SetActive(false);
            But_Retry.SetActive(true);
            But_Next_Question.SetActive(true);

            _question_Condition[Question_number] = 0;
            Panel_Penghalang.SetActive(true); //menampilkan panel penghalang untuk menghalangi user mengklik jawaban ulang
        }

       

        //untuk mengisi playerpref _question_Condition 
        string str_quest_cond = "";
        for (int i = 0; i < _question_Condition.Length; i++)
        {
            if (i == _question_Condition.Length - 1)
            {
                str_quest_cond += _question_Condition[i].ToString();
            }
            else
            {
                str_quest_cond += _question_Condition[i].ToString() + "|";
            }
        }
        PlayerPrefs.SetInt("PP_Correct_" + Application.productName, Correct);
        PlayerPrefs.SetString("PP_Quest_Cond_" + Application.productName, str_quest_cond);
        PlayerPrefs.SetInt("PP_Quest_Num_" + Application.productName, Question_number);

        //untuk mengecek Question_Sudah_Benar
        int question_correct_count = 0;
        for (int i = 0; i < Type_Question_.Length; i++)
        {
            if (_question_Condition[i] == 1)
            {
                question_correct_count++;
            }
        }
        Question_Sudah_Benar = question_correct_count;
        PlayerPrefs.SetInt("PP_Quest_benar_" + Application.productName, Question_Sudah_Benar);

        Sisa_Question = Type_Question_.Length - Question_Sudah_Benar;
        SetQuestionRemaining();
    }
    public void _Btn_Next_Question()
    {
        //reset jawaban
        Jawaban_Yg_DiPilih = -1;

        //refresh toggle
        Script_Question[Type_Question_[Question_number]].Clear_toggle();
        Script_Question[Type_Question_[Question_number]].ABCD_Show = 0;

        //reset question
        for (int i = 0; i < Script_Question.Length; i++)
        {
            Script_Question[i].gameObject.SetActive(false);
        }

        //reset all panel
        Panel_Empty_Answer.SetActive(false);
        Panel_Correct.SetActive(false);
        Panel_Incorrect.SetActive(false);

        //untuk mengecek Question_Sudah_Benar
        int question_correct_count = 0;
        for (int i = 0; i < Type_Question_.Length; i++)
        {
            if(_question_Condition[i] == 1)
            {
                question_correct_count++;
            }
        }
        Question_Sudah_Benar = question_correct_count;
        PlayerPrefs.SetInt("PP_Quest_benar_" + Application.productName, Question_Sudah_Benar);


        if (All_Question_Finish)                                          //question Harus benar semua
        {
            if (question_correct_count == Type_Question_.Length) //Soal Siap
            {
                But_Submit.SetActive(false);
                But_Retry.SetActive(false);
                But_Next_Question.SetActive(false);
                Panel_Result.SetActive(true);

                Txt_ResultValue[0].text = Type_Question_.Length.ToString();
                Txt_ResultValue[2].text = Correct.ToString();

                menit = (int)Timer / 60;
                detik = (int)(Timer - (menit * 60));
                if (menit == 0)
                {
                    if (detik < 2)
                    {
                        Txt_ResultValue[1].text = detik + " Second";
                    }
                    else
                    {
                        Txt_ResultValue[1].text = detik + " Seconds";
                    }
                }
                else if (menit == 1)
                {
                    if (detik < 2)
                    {
                        Txt_ResultValue[1].text = menit + " Minute " + detik + " Second";
                    }
                    else
                    {
                        Txt_ResultValue[1].text = menit + " Minute " + detik + " Seconds";
                    }
                }
                else
                {
                    if (detik < 2)
                    {
                        Txt_ResultValue[1].text = menit + " Minutes " + detik + " Second";
                    }
                    else
                    {
                        Txt_ResultValue[1].text = menit + " Minutes " + detik + " Seconds";
                    }
                }
            }
            else
            {
                But_Submit.SetActive(true);
                But_Retry.SetActive(false);
                But_Next_Question.SetActive(false);

                if (_question_Condition[Type_Question_.Length - 1] == -1) //Jika question belum siap
                {
                    Question_number++;
                }
                else                                                     //Jika question sudah siap dan mengulang apabila ada soal yg belum benar
                {
                    int choose_loop = 0;  // var bantuan untuk mengecek ulang soal d belakang question number

                    if (choose_loop == 0) // untuk mencari nomor yg salah di atas nomor question number
                    {
                        int Question_number_temp = Question_number;
                        for (int i = Type_Question_.Length-1; i > Question_number; i--)
                        {
                            if(_question_Condition[i] == 0)
                            {
                                Question_number_temp = i;
                            }
                        }
                        if (Question_number_temp == Question_number)
                        {
                            choose_loop = 1;
                        }
                        else
                        {
                            Question_number = Question_number_temp;
                        }
                    }

                    if (choose_loop==1)  // untuk mencari nomor yg salah mulai dari soal pertama
                    {
                        for (int i = Type_Question_.Length - 1; i >= 0; i--)
                        {
                            if (_question_Condition[i] == 0)
                            {
                                Question_number = i;
                            }
                        }
                    }
                }
                show_question();                
            }
        }
        else                                                                //question tidak Harus benar semua
        {
            if (Question_number == Type_Question_.Length-1) //Soal Siap
            {
                //menghilangkan semua panel dan menampilkan panel result
                But_Submit.SetActive(false);
                But_Retry.SetActive(false);
                But_Next_Question.SetActive(false);
                Panel_Result.SetActive(true);
                
                Txt_ResultValue[0].text = Type_Question_.Length.ToString(); //question 
                Txt_ResultValue[2].text = Correct.ToString(); //correct

                //timer
                menit = (int)Timer / 60;
                detik = (int)(Timer - (menit * 60));
                if (menit == 0)
                {
                    if (detik < 2)
                    {
                        Txt_ResultValue[1].text = detik + " Second";
                    }
                    else
                    {
                        Txt_ResultValue[1].text = detik + " Seconds";
                    }
                }
                else if (menit == 1)
                {
                    if (detik < 2)
                    {
                        Txt_ResultValue[1].text = menit + " Minute " + detik + " Second";
                    }
                    else
                    {
                        Txt_ResultValue[1].text = menit + " Minute " + detik + " Seconds";
                    }
                }
                else
                {
                    if (detik < 2)
                    {
                        Txt_ResultValue[1].text = menit + " Minutes " + detik + " Second";
                    }
                    else
                    {
                        Txt_ResultValue[1].text = menit + " Minutes " + detik + " Seconds";
                    }
                };
            }
            else 
            {
                //melanjutkan question selanjutnya
                But_Submit.SetActive(true);
                But_Retry.SetActive(false);
                But_Next_Question.SetActive(false);
                Question_number++;
                show_question();
                Sisa_Question = Type_Question_.Length - Question_number;
            }
        }

        //mengisi palyerpref question condition
        string str_quest_cond = "";
        for (int i = 0; i < _question_Condition.Length; i++)
        {
            if (i == _question_Condition.Length - 1)
            {
                str_quest_cond += _question_Condition[i].ToString();
            }
            else
            {
                str_quest_cond += _question_Condition[i].ToString() + "|";
            }
        }
        PlayerPrefs.SetString("PP_Quest_Cond_" + Application.productName, str_quest_cond);

        //mengisi palyerpref question number
        PlayerPrefs.SetInt("PP_Quest_Num_" + Application.productName, Question_number);
    }

    public void _Btn_Retry_Question()
    {
        //reset jawaban
        Jawaban_Yg_DiPilih = -1;

        //refresh toggle
        Script_Question[Type_Question_[Question_number]].Clear_toggle();
        Script_Question[Type_Question_[Question_number]].ABCD_Show = 0;

        //reset question
        for (int i = 0; i < Script_Question.Length; i++)
        {
            Script_Question[i].gameObject.SetActive(false);
        }

        //reset all panel
        Panel_Empty_Answer.SetActive(false);
        Panel_Correct.SetActive(false);
        Panel_Incorrect.SetActive(false);

        //untuk mengecek Question_Sudah_Benar
        int question_correct_count = 0;
        for (int i = 0; i < Type_Question_.Length; i++)
        {
            if (_question_Condition[i] == 1)
            {
                question_correct_count++;
            }
        }
        Question_Sudah_Benar = question_correct_count;
        PlayerPrefs.SetInt("PP_Quest_benar_" + Application.productName, Question_Sudah_Benar);

        But_Submit.SetActive(true);
        But_Retry.SetActive(false);
        But_Next_Question.SetActive(false);

        show_question();

        //mengisi palyerpref question condition
        string str_quest_cond = "";
        for (int i = 0; i < _question_Condition.Length; i++)
        {
            if (i == _question_Condition.Length - 1)
            {
                str_quest_cond += _question_Condition[i].ToString();
            }
            else
            {
                str_quest_cond += _question_Condition[i].ToString() + "|";
            }
        }
        PlayerPrefs.SetString("PP_Quest_Cond_" + Application.productName, str_quest_cond);

        //mengisi palyerpref question number
        PlayerPrefs.SetInt("PP_Quest_Num_" + Application.productName, Question_number);
    }


    public void SetQuestionRemaining()
    {
        Timer_quest_remaining = 0; //timer pergantian quest remaining

        if (Sisa_Question < 10)
        {
            QR_[0] = "0";
            QR_[1] = Sisa_Question.ToString();
        }
        else
        {
            QR_[0] = Sisa_Question.ToString().Substring(0, 1);
            QR_[1] = Sisa_Question.ToString().Substring(1);
        }

        if (QR_[0] != prev_QR[0])
        {
            gerak_depan = true;
            img_depan_akhir.sprite = img_number[int.Parse(QR_[0])];
            img_depan_awal.sprite = img_number[int.Parse(prev_QR[0])];
        }

        if (QR_[1] != prev_QR[1])
        {
            gerak_belakang = true;
            img_belakang_akhir.sprite = img_number[int.Parse(QR_[1])];
            img_belakang_awal.sprite = img_number[int.Parse(prev_QR[1])];
        }

        if ((QR_[0] != prev_QR[0]) ||
            (QR_[1] != prev_QR[1]))
        {
            gerak_jalan = true;
        }
    }

    void _Check_Result_or_show_question()
    {
        //reset jawaban yg di pilih
        Jawaban_Yg_DiPilih = -1;

        //refresh toggle
        Script_Question[Type_Question_[Question_number]].Clear_toggle();
        Script_Question[Type_Question_[Question_number]].ABCD_Show = 0;


        //menghilangkan soal
        for (int i = 0; i < Script_Question.Length; i++)
        {
            Script_Question[i].gameObject.SetActive(false);
        }

        //menghilangkan panel
        Panel_Empty_Answer.SetActive(false);
        Panel_Correct.SetActive(false);
        Panel_Incorrect.SetActive(false);

        //mengisi playerpref question condition
        int question_correct_count = 0;
        for (int i = 0; i < Type_Question_.Length; i++)
        {
            if (_question_Condition[i] == 1)
            {
                question_correct_count++;
            }
        }
        Question_Sudah_Benar = question_correct_count;
        PlayerPrefs.SetInt("PP_Quest_benar_" + Application.productName, Question_Sudah_Benar);

        if (All_Question_Finish)                                          //question Harus benar semua
        {
            if (question_correct_count == Type_Question_.Length) //Soal Siap
            {
                But_Submit.SetActive(false);
                But_Retry.SetActive(false);
                But_Next_Question.SetActive(false);
                Panel_Result.SetActive(true);

                Txt_ResultValue[0].text = Type_Question_.Length.ToString();
                Txt_ResultValue[2].text = Correct.ToString();

                menit = (int)Timer / 60;
                detik = (int)(Timer - (menit * 60));
                if (menit == 0)
                {
                    if (detik < 2)
                    {
                        Txt_ResultValue[1].text = detik + " Second";
                    }
                    else
                    {
                        Txt_ResultValue[1].text = detik + " Seconds";
                    }
                }
                else if (menit == 1)
                {
                    if (detik < 2)
                    {
                        Txt_ResultValue[1].text = menit + " Minute " + detik + " Second";
                    }
                    else
                    {
                        Txt_ResultValue[1].text = menit + " Minute " + detik + " Seconds";
                    }
                }
                else
                {
                    if (detik < 2)
                    {
                        Txt_ResultValue[1].text = menit + " Minutes " + detik + " Second";
                    }
                    else
                    {
                        Txt_ResultValue[1].text = menit + " Minutes " + detik + " Seconds";
                    }
                }
            }
            else
            {

                But_Submit.SetActive(true);
                But_Retry.SetActive(false);
                But_Next_Question.SetActive(false);
                show_question();
            }
        }
        else                                                                //question tidak Harus benar semua
        {
            if (Question_number == Type_Question_.Length - 1) //Soal Siap
            {
                But_Submit.SetActive(false);
                But_Retry.SetActive(false);
                But_Next_Question.SetActive(false);
                Panel_Result.SetActive(true);

                Txt_ResultValue[0].text = Type_Question_.Length.ToString();
                Txt_ResultValue[2].text = question_correct_count.ToString();

                menit = (int)Timer / 60;
                detik = (int)(Timer - (menit * 60));
                if (menit == 0)
                {
                    if (detik < 2)
                    {
                        Txt_ResultValue[1].text = detik + " Second";
                    }
                    else
                    {
                        Txt_ResultValue[1].text = detik + " Seconds";
                    }
                }
                else if (menit == 1)
                {
                    if (detik < 2)
                    {
                        Txt_ResultValue[1].text = menit + " Minute " + detik + " Second";
                    }
                    else
                    {
                        Txt_ResultValue[1].text = menit + " Minute " + detik + " Seconds";
                    }
                }
                else
                {
                    if (detik < 2)
                    {
                        Txt_ResultValue[1].text = menit + " Minutes " + detik + " Second";
                    }
                    else
                    {
                        Txt_ResultValue[1].text = menit + " Minutes " + detik + " Seconds";
                    }
                };
            }
            else
            {
                But_Submit.SetActive(true);
                But_Retry.SetActive(false);
                But_Next_Question.SetActive(false);
                Question_number++;
                show_question();
                Sisa_Question = Type_Question_.Length - Question_number;
            }
        }

        //mengisi Playerpref question condition
        string str_quest_cond = "";
        for (int i = 0; i < _question_Condition.Length; i++)
        {
            if (i == _question_Condition.Length - 1)
            {
                str_quest_cond += _question_Condition[i].ToString();
            }
            else
            {
                str_quest_cond += _question_Condition[i].ToString() + "|";
            }
        }
        PlayerPrefs.SetString("PP_Quest_Cond_" + Application.productName, str_quest_cond);

        //mengisi palyerpref question number
        PlayerPrefs.SetInt("PP_Quest_Num_" + Application.productName, Question_number);
    }
    
    public void _reset_Scene()
    {
        //mereset playerpref
        string str_quest_cond = "";
        for (int i = 0; i < _question_Condition.Length; i++)
        {
            if (i == _question_Condition.Length - 1)
            {
                str_quest_cond += "-1";
            }
            else
            {
                str_quest_cond += "-1|";
            }
        }
        PlayerPrefs.SetString("PP_Quest_Cond_" + Application.productName, str_quest_cond);

        Question_number = 0;
        PlayerPrefs.SetInt("PP_Quest_Num_" + Application.productName, Question_number);

        Question_Sudah_Benar = 0;
        PlayerPrefs.SetInt("PP_Quest_benar_" + Application.productName, Question_Sudah_Benar);

        Correct = 0;
        PlayerPrefs.SetInt("PP_Correct_" + Application.productName, Correct);

        Timer = 0;
        PlayerPrefs.SetFloat("PP_Quest_Remain_" + Application.productName, Timer);


        //Application.LoadLevel("Reference Assessment 1");
    }
}
