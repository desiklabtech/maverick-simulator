using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ContentFitter : MonoBehaviour
{
    public enum pilih { HorizontalLayoutGroup, VerticalLayoutGroup }
    public pilih choose;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (choose == pilih.HorizontalLayoutGroup)
        {
            gameObject.GetComponent<HorizontalLayoutGroup>().childControlHeight = false;
            gameObject.GetComponent<HorizontalLayoutGroup>().childControlHeight = true;
        }
        else if (choose == pilih.VerticalLayoutGroup)
        {
            gameObject.GetComponent<VerticalLayoutGroup>().childControlHeight = false;
            gameObject.GetComponent<VerticalLayoutGroup>().childControlHeight = true;
        }
            

    }
}
