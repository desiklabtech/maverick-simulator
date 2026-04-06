using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class PortalExitScene : MonoBehaviour
{
    public Change_Scene sc_change;
    public StepExecutor sc_step;
    public string nama_scene;
    public GameObject notif;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Exit()
    {
        if (sc_step.allTaskCompleted)
        {
            sc_change.Go_To_Scene(nama_scene);
            sc_step.SaveData_();

          
        }
        else
        {
            StartCoroutine(CallNotif());
        }


    }
    IEnumerator CallNotif()
    {

        notif.SetActive(true);
        yield return new WaitForSeconds(2f);
        notif.SetActive(false);

    }


}
