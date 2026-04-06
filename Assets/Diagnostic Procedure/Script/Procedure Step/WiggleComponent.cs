using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(menuName = "Procedure/Steps/Wiggle Component Step")]
public class WiggleComponent : ProcedureStep
{
    public string draggableObjectName;   // Nama objek yang bisa di-drag
    public string dropTargetName;        // Nama target tempat dijatuhkan
    public GameObject panel_;
    public GameObject panel_spawn;
    public override void OnStartMainStep(StepExecutor executor)
    {
    }

    public override void OnHold(GameObject objName, StepExecutor executor)
    {

        SpawnPanel(executor);
    }
    private void SpawnPanel(StepExecutor executor)
    {
        if (panel_ == null)
        {
            return;
        }
        if (panel_spawn != null) return;
        Canvas canvas = GameObject.FindObjectOfType<Canvas>();
        panel_spawn = GameObject.Instantiate(panel_, canvas.transform);
        panel_spawn.transform.GetChild(4).GetComponent<Button>().onClick.AddListener(() => CompletedPanel(executor));
        PlayerController.panelActive = true;
    }

    public void CompletedPanel(StepExecutor executor)
    {
        panel_spawn.SetActive(false);
        Debug.Log("#INI KOK GAK KEBACA CODE 444");
        executor.CompletedQuest(this);
        PlayerController.panelActive = false;
    }


}
