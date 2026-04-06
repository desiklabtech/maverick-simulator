using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class LoadLevelScene
{
    public static string loadScene = "";
    string ldScene;

    public LoadLevelScene(string loadScenes)
    {

        if (string.IsNullOrEmpty(loadScenes))
            throw new ArgumentNullException("cannot be null or empty !");

        this.ldScene = loadScenes;

    }

    public string Loaded
    {
        get { return ldScene; }
        set { ldScene = value; }
    }
}

public class Change_Scene : MonoBehaviour
{
    public void Go_To_Scene(string Scene_Name)
    {
#if UNITY_STANDALONE
        Application.LoadLevel("Loading");
        LoadLevelScene.loadScene = Scene_Name;
#endif
#if UNITY_WEBGL
        Application.LoadLevel("Loading");
        LoadLevelScene.loadScene = Scene_Name;

#endif
#if UNITY_ANDROID
        LoadLevelScene.loadScene = Scene_Name;
        Application.LoadLevel("Loading");
#endif
#if UNITY_IOS
        LoadLevelScene.loadScene = Scene_Name;
        Application.LoadLevel("Loading");
#endif
    }

    public void BackToScene(string Scene_Name)
    {
        Application.LoadLevel(Scene_Name);
    }
    public void Exit_Application()
    {
        Application.Quit();
    }

    public void ResetScene(string scene_name)
    {
        Application.LoadLevel(scene_name);
    }
}
