using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Script_Menu_Assembly_Assessment : MonoBehaviour
{
    public Script_Assembly_Assessment2 script_assessment;
    public GameObject combine_btn, assembly_btn;
    public BoxCollider combine_colider, assembly_colider;
    public TextMeshProUGUI combine_text, assembly_text;
    Color dark_blue = new Color(0.1607843f, 0.2352941f, 0.3058824f);
    Color white = new Color(1, 1, 1);
    Color black = new Color(0, 0, 0);

    public static bool isCombine, isAssembly;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void CombineButton()
    {
        assembly_btn.SetActive(false);
        combine_btn.SetActive(true);
        combine_btn.GetComponent<Image>().color = dark_blue;
        combine_text.color = white;
        combine_btn.transform.GetChild(0).gameObject.SetActive(true);
        assembly_btn.transform.GetChild(0).gameObject.SetActive(false);
        combine_btn.GetComponent<Button>().interactable = true;
        assembly_btn.GetComponent<Button>().interactable = false;
        isCombine = true;
        combine_colider.enabled = true;
        for (int i = 0; i < script_assessment.nomor_soal; i++)
        {
            script_assessment.obj_contoh[i].SetActive(false);
        }
        for (int i = script_assessment.nomor_soal; i < script_assessment.total_soal; i++)
        {
            script_assessment.obj_soal[i].SetActive(true);
        }


        assembly_btn.GetComponent<Image>().color = white;
        assembly_text.color = black;
        isAssembly = false;
        assembly_colider.enabled = false;

    }
    
    public void AssemblyButton()
    {
        assembly_btn.SetActive(true);
        combine_btn.SetActive(false);
        combine_btn.GetComponent<Image>().color = white;
        combine_text.color = black;
        combine_btn.transform.GetChild(0).gameObject.SetActive(false);
        assembly_btn.transform.GetChild(0).gameObject.SetActive(true);
        combine_btn.GetComponent<Button>().interactable = false;
        assembly_btn.GetComponent<Button>().interactable = true;
        isCombine = false;
        combine_colider.enabled = false;
        for (int i = 0; i < script_assessment.nomor_soal; i++)
        {
            script_assessment.obj_contoh[i].SetActive(true);
        }
        if (script_assessment.nomor_soal_combine >= 0)
        {
            for (int i = 0; i < script_assessment.obj_need_combine[script_assessment.nomor_soal_combine].isCombined.Length; i++)

            {
                if (script_assessment.obj_need_combine[script_assessment.nomor_soal_combine].isCombined[i] && script_assessment.needCombine)
                {
                    script_assessment.obj_soal[script_assessment.nomor_soal].SetActive(false);
                }
            }
        }
        

        assembly_btn.GetComponent<Image>().color = dark_blue;
        assembly_text.color = white;
        isAssembly = true;
        assembly_colider.enabled = true;
    }
}
