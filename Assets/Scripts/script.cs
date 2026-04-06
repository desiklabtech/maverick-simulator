using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;
using UnityEngine.Networking;

public class script : MonoBehaviour
{
    public string nama_scene;
    public TextMeshProUGUI Txt_Keterangan;
    DateTime Waktu_now,expired_;
    bool First_time_open;
    string[] path_;
    float waiting_time_show_txt;

    // Start is called before the first frame update
    void Start()
    {
        waiting_time_show_txt = 0;
        Waktu_now = DateTime.Now;
        Txt_Keterangan.gameObject.SetActive(false);
    }
    void set_Time(string _Alamat)
    {
        StartCoroutine(getRequest(_Alamat + "/data.php"));
        
        First_time_open = PlayerPrefs.GetInt("NamaBolean") == 0;
        if (First_time_open)
        {

        }
        else
        {
            string str_temp2 = PlayerPrefs.GetString("date_time_Exp");
            expired_ = DateTime.Parse(str_temp2);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
        Waktu_now = DateTime.Now;

        if (Waktu_now < expired_)
        {
            Application.LoadLevel(nama_scene);
        }
        else
        {
            if (waiting_time_show_txt < 3)
            {
                waiting_time_show_txt += Time.deltaTime;
                Txt_Keterangan.gameObject.SetActive(false);
            }
            else
            {
                waiting_time_show_txt = 3;
                Txt_Keterangan.gameObject.SetActive(true);
            }
        }
    }

    IEnumerator getRequest(string uri)
    {
        string data_ = "";
        UnityWebRequest uwr = UnityWebRequest.Get(uri);
        yield return uwr.SendWebRequest();

        if (uwr.isNetworkError)
        {
            Debug.Log("Error While Sending: " + uwr.error);
        }
        else
        {
            data_ = uwr.downloadHandler.text;
            Debug.Log("Received: " + uwr.downloadHandler.text);
        }

        path_ = data_.Split('"');

        expired_ = DateTime.Parse(path_[5]);
        PlayerPrefs.SetString("date_time_Exp", expired_.ToString());
        First_time_open = false;
        PlayerPrefs.SetInt("NamaBolean", First_time_open ? 1 : 0);
    }
}
