using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ProcedureHandler : MonoBehaviour
{
    public bool isProcedureCompleted;
    public bool isCollapse;
    public Animator animComplete;
    public Button btnDropdown;
    public TextMeshProUGUI txtProcedure;
    public Button btnNavigate;
    public GameObject _checklist;
    public GameObject singleInstructions;
    [HideInInspector] public TextMeshProUGUI singleTMP;
    public GameObject multipleInstructions;

    public RectTransform parent;

    [Header("Content Scroll")]
    public GameObject content;
    private void Awake()
    {
        singleTMP = singleInstructions.GetComponent<TextMeshProUGUI>();
        parent = transform.parent.GetComponent<RectTransform>();
        isCollapse = true;
    }
    public void ShowHideTodo()
    {
       

        if (isCollapse)
        {
            btnDropdown.transform.localRotation = Quaternion.Euler(0f, 0f, 0);
            singleInstructions.SetActive(false);
            multipleInstructions.SetActive(true);
            RectTransform rect_Multi = multipleInstructions.GetComponent<RectTransform>();
            RectTransform rect_content = content.GetComponent<RectTransform>();

            LayoutRebuilder.ForceRebuildLayoutImmediate(rect_content);

            rect_Multi.sizeDelta = new Vector2(rect_Multi.sizeDelta.x, rect_content.rect.height);

            isCollapse = false;
        }
        else
        {
            btnDropdown.transform.localRotation = Quaternion.Euler(0f, 0f, 90);
            singleInstructions.SetActive(true);
            multipleInstructions.SetActive(false);

            isCollapse = true;
        }
        StartCoroutine(FixLayout(parent));

    }

    IEnumerator UpdateHeight()
    {
        yield return null; // tunggu 1 frame

        RectTransform rect_Multi = multipleInstructions.GetComponent<RectTransform>();
        RectTransform rect_content = content.GetComponent<RectTransform>();

        rect_Multi.sizeDelta = new Vector2(rect_Multi.sizeDelta.x, rect_content.rect.height);
    }

    IEnumerator FixLayout(RectTransform parent)
    {
        yield return null; // tunggu 1 frame
        LayoutRebuilder.ForceRebuildLayoutImmediate(parent);
    }
}
