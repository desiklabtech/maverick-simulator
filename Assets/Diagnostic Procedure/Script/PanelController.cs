using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PanelController : MonoBehaviour
{
    public RectTransform objPanel;
    public bool isShow;
    public float xHide;
    public float xShow;
    public float moveSpeed;
    public float displacement_value;

    private bool biggerHideValue;
    public bool XY;

    // Start is called before the first frame update
    void Start()
    {
        objPanel = GetComponent<RectTransform>();
        moveSpeed = 1000;

        biggerHideValue = (xHide > xShow);
    }

    // Update is called once per frame
    void Update()
    {
        if (biggerHideValue)
        {
            if (!isShow)
            {
                displacement_value += Time.deltaTime * moveSpeed;
                if (displacement_value > xHide)
                {
                    displacement_value = xHide;
                }
            }
            else
            {
                displacement_value -= Time.deltaTime * moveSpeed;
                if (displacement_value < xShow)
                {
                    displacement_value = xShow;
                }
            }
        }
        else
        {
            if (!isShow)
            {
                displacement_value -= Time.deltaTime * moveSpeed;
                if (displacement_value < xHide)
                {
                    displacement_value = xHide;
                }
            }
            else
            {
                displacement_value += Time.deltaTime * moveSpeed;
                if (displacement_value > xShow)
                {
                    displacement_value = xShow;
                }
            }
        }
        if(XY)
            objPanel.anchoredPosition = new Vector2(displacement_value, objPanel.anchoredPosition.y);
        else
            objPanel.anchoredPosition = new Vector2(objPanel.anchoredPosition.x, displacement_value);
    }

    public void ConditionSwitcher()
    {
        if (isShow)
        {
            isShow = false;
        }
        else
        {
            objPanel.transform.SetSiblingIndex(transform.parent.childCount - 1);
            isShow = true;
        }

    }

    public void HidePanel()
    {
        isShow = false;
    }

    public void HideOtherPanel()
    {
        if (isShow) isShow = false;
    }
}
