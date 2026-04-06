using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Script_background_theory_image : MonoBehaviour
{
    public Sprite[] image_reference;
    public GameObject[] image_place;
    public GameObject prefab_img;
    public GameObject content_scroll;
    public GameObject group_image;
    public Scrollbar horizontal, vertical;
    public TMP_InputField persentase_inputfield;
    float height;
    float width;
    [HideInInspector] public float persentase_zoom;
    [HideInInspector] public float input_persentase_zoom;
    bool isHold;
    bool Zoom;
    bool test;
    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1;

        persentase_zoom = 1;
        persentase_inputfield.text = (persentase_zoom * 100).ToString();
        image_place = new GameObject[image_reference.Length];

        for (int i = 0; i < image_reference.Length; i++)
        {
            image_place[i] = Instantiate(prefab_img, content_scroll.transform.position, Quaternion.identity);
            image_place[i].transform.SetParent(group_image.transform);
            image_place[i].transform.localScale = new Vector3(1, 1, 1);
            image_place[i].GetComponent<Image>().sprite = image_reference[i];
        }

        vertical.value = 1;

    }
   

    public void OnPointerDown()
    {
        isHold = true;
    }
    public void OnPointerUp()
    {
        isHold = false;
    }
    public void ZoomIn()
    {
        Zoom = true;
    }

    public void ZoomOut()
    {
        Zoom = false;
    }
    private void Update()
    {


        if (isHold)
        {
            if (Zoom)
            {
                if (persentase_zoom < 4)
                {
                    persentase_zoom += 0.25f / 50f;
                    content_scroll.transform.localScale = new Vector3(persentase_zoom, persentase_zoom, persentase_zoom);
                }
                persentase_inputfield.text = (persentase_zoom * 100).ToString("F0");

            }
            else
            {
                if (persentase_zoom > 0.5)
                {
                    persentase_zoom -= 0.25f / 50f;
                    content_scroll.transform.localScale = new Vector3(persentase_zoom, persentase_zoom, persentase_zoom);
                }
                persentase_inputfield.text = (persentase_zoom * 100).ToString("F0");

            }
        }

    }

    public void ZoomFromInputField()
    {
        persentase_zoom = float.Parse(persentase_inputfield.text) / 100f;
        input_persentase_zoom = float.Parse(persentase_inputfield.text);
        if (input_persentase_zoom >= 400f)
        {
            persentase_zoom = 4f;
        }
        else if(input_persentase_zoom <= 50f)
        {
            persentase_zoom = 0.5f;

        }
        persentase_inputfield.text = (persentase_zoom * 100).ToString("F0");

        content_scroll.transform.localScale = new Vector3(persentase_zoom, persentase_zoom, persentase_zoom);

    }

}
