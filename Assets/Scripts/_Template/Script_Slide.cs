using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Script_Slide : MonoBehaviour
{
    public RectTransform ui_units;
    bool isOpen;
    public float value_open;
    public float value_close;
    float displacement_value;
    float difference;
    // Start is called before the first frame update
    void Start()
    {
        isOpen = true;
        difference = 300f;
        displacement_value = value_close;
    }

    // Update is called once per frame
    void Update()
    {
        if (isOpen)
        {
            displacement_value += Time.deltaTime * difference;
            if(displacement_value > value_close)
            {
                displacement_value = value_close;
            }
        }
        else
        {
            displacement_value -= Time.deltaTime * difference;
            if (displacement_value < value_open)
            {
                displacement_value = value_open;
            }
        }
        ui_units.anchoredPosition = new Vector2(ui_units.anchoredPosition.x, displacement_value);
    }

    public void ChangeOnOff()
    {
        if (isOpen) isOpen = false;
        else isOpen = true;
    }
}
