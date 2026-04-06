using System.Collections;
using System.Collections.Generic;
using System.Runtime.Versioning;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Authorized : MonoBehaviour
{
    public GameObject cannotOpen;
    public GameObject loading;
    bool getPass = false;
    private string secretParam = "@Ennovation@2020";

    private void Awake()
    {
        cannotOpen.SetActive(false);
        loading.SetActive(true);
    }

    private void Start()
    {
        getPass = GetParam(secretParam);

        if (!getPass)
        {
            cannotOpen.SetActive(true);
            loading.SetActive(false);
        }
        else
            SceneManager.LoadScene("Main Menu");
    }

    bool GetParam(string paramName)
    {
        string[] param = System.Environment.GetCommandLineArgs();
        bool isTrue = false;

        for (int i = 0; i < param.Length; i++)
        {
            if(param[i] == secretParam)
            {
                isTrue = true;
            }
        }

        return isTrue;
    }

    public void Exit()
    {
        Application.Quit();
    }
}
