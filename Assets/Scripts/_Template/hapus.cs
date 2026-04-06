using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class hapus : MonoBehaviour
{
    public TextMeshProUGUI text;
    public Image img_progress;
    public float num;
    public float max_num;
    public float min_num;
    public float test;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        test = ((1 - 0) * (num - min_num) / (max_num - min_num)) + 0;
        img_progress.fillAmount = ((1 - 0) * (num - min_num) / (max_num - min_num)) + 0;
        text.text = num.ToString("F0");
    }
}
