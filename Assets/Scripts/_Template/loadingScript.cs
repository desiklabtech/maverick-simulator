using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;
public class loadingScript : MonoBehaviour {

	public float loadingTime;
	//public Image loadingBar;
	public Slider loadingBar;
	public TextMeshProUGUI percent;
	public LoadLevelScene sc;
	public AsyncOperation asop;

//	public string levelToLoad;

	private float loadProgress = 0;

	void Start () {
		loadingBar.value = 0;

		StartCoroutine(DisplayLoadingScreen(LoadLevelScene.loadScene));
    }

    public void StartLoad()
	{
		StartCoroutine(DisplayLoadingScreen(LoadLevelScene.loadScene));
	}

	IEnumerator DisplayLoadingScreen(string level)
	{

        percent.text = loadProgress + "%";
		AsyncOperation async = Application.LoadLevelAsync(level);
        async.allowSceneActivation = false;

        while (!async.isDone) 
		{
	        
            loadProgress = async.progress * 112;
			loadingBar.value +=  (async.progress * 5) * Time.deltaTime ;
			
            percent.text = (loadingBar.value * 100).ToString("f0") + "%";

            if(loadingBar.value >= 1f)
            {
                async.allowSceneActivation = true;

            }
            //Debug.Log(loadProgress);
            yield return null;
		}
     
    }
  

}
