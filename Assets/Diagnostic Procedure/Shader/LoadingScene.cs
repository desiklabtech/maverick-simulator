
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoadingScene : MonoBehaviour
{
    public static string targetScene;

    void Start()
    {
        StartCoroutine(LoadAsync());
    }

    IEnumerator LoadAsync()
    {
        yield return new WaitForSeconds(1f); // biar loading keliatan

        AsyncOperation op = SceneManager.LoadSceneAsync(targetScene);

        while (!op.isDone)
        {
            yield return null;
        }
    }
}
