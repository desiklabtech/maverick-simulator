using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Script_Connect_Rotate : MonoBehaviour
{
    public GameObject[] obj;
    public static bool isRotating;
    public Component_Location_Assessment sc;
    // Start is called before the first frame update
    void Start()
    {

    }
    private void OnMouseDown()
    {
        isRotating = true;
        if(sc != null)
        {
            sc.hint_rotate.SetActive(false);

        }

    }
    private void OnMouseUp()
    {
        isRotating = false;
        if(sc != null)
        {
            sc.hint_rotate.SetActive(true);

        }
    }
    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < obj.Length; i++)
        {
            obj[i].transform.localEulerAngles = gameObject.transform.localEulerAngles;

        }

    }
}
