using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Auto_Hide_Button_Exit : MonoBehaviour
{
    public GameObject exit_btn;
    // Start is called before the first frame update
    void Start()
    {
#if UNITY_STANDALONE
        exit_btn.SetActive(true);
#endif
#if UNITY_WEBGL
        exit_btn.SetActive(false);

#endif
#if UNITY_ANDROID
        exit_btn.SetActive(true);

#endif
#if UNITY_IOS
        exit_btn.SetActive(true);

#endif
    }

    // Update is called once per frame
    void Update()
    {

    }
}
