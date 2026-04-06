using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class ComponentInteraction : BaseToolBehaviour, IInteractable
{
 
    public enum InstallState
    {
        Installed,
        Removed
    }

    public enum StateComponent
    {
        Change,
        Testing,
        Check,
        Inspect
    }

    public enum Diagnosis
    {
        Unknown,
        Dirty,
        Testing,
        Good,
        Broken
    }
    [Header("Diagnosa")]
    public Diagnosis current_diagnosis;
    public Diagnosis real_diagnosis;
    [Header("State")]
    public InstallState state;
    public StateComponent condition;
    [Header("Komponen")]
    public GameObject ghost_comp;
    public GameObject good_comp;
    public GameObject bad_comp;
    public GameObject particle;
    public AnimationControllerDiagnostic anim;
    public bool isDoneAnimation;
    public bool isGood;
    [SerializeField] string componentId;
    public bool thisActive;
    public ProcedureStep step;
    BaseToolBehaviour tool => ToolManager.Instance?.CurrentTool;

    public Transform cam_workspace_pos;

    public string interaction_name => throw new NotImplementedException();

    public string interaction_id => throw new NotImplementedException();

    public GameObject parent_hole;
    public ComponentInfo data;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (string.IsNullOrEmpty(componentId))
            componentId = System.Guid.NewGuid().ToString();
    }
#endif

    public void PickUp()
    {
        InventoryManager.Instance.AddItem(data);
        if (InventoryManager.Instance.indexTab != 0)
        {
            InventoryManager.Instance.ButtonTab(0);
        }
        if (condition == StateComponent.Change)
        {

            if (anim != null)
            {
                ghost_comp.SetActive(true);
                bad_comp.SetActive(false);
                state = InstallState.Installed;
                StartCoroutine(ChangeAfterAnimation());

            }
            else
            {
                // fallback kalau gak ada animasi
                ghost_comp.SetActive(true);
                bad_comp.SetActive(false);
                state = InstallState.Installed;
            }
        }
    }

    public void Drop()
    {
        if (condition == StateComponent.Change)
        {

            ghost_comp.SetActive(false);
            good_comp.SetActive(true);

        }
    }
    // Start is called before the first frame update
    void Start()
    {
        if (type_comp == Type.Tools)
        {
            if (step != null)
            {
                isGood = step.isCompletedStep;
            }
            else
            {
                isGood = true;
            }
        }
        if (InteractionManager.Instance.HasInteracted(componentId))
        {
            if (bad_comp != null)
            {
                bad_comp.SetActive(false);

            }
            if (ghost_comp != null)
            {
                ghost_comp.SetActive(false);
            }
            if (good_comp != null)
            {
                good_comp.SetActive(true);
            }
            return;
        }
    }
  
    public void Interact()
    {
        if (thisActive)
        {
            if (condition == StateComponent.Testing)
            {
               
                if (tool != null)
                {
                    if (particle != null)
                    {
                        if (!isGood)
                        {
                            particle.SetActive(true);
                        }
                    }
                    if (anim != null)
                    {
                        anim.open = false;
                    }
                    ToolManager.Instance.SetComponent(this);
                    tool.ConnectComp(this);
                }
                else
                {
                    StartCoroutine(
                        RaycastInteractor.Instance.DelayNotification(
                            ToolManager.Instance.notification, 2));
                }

                
            }

            if (InteractionManager.Instance.HasInteracted(componentId))
            {
                return;
            }

            InteractionManager.Instance.SetInteracted(componentId);
        }
    }
 
    private IEnumerator ChangeAfterAnimation()
    {
        // Trigger animasi
        anim.anim.enabled = true; // atau anim.open = true / trigger animator
        anim.open = false; // atau anim.open = true / trigger animator
        anim.alreadyFinished = false; // atau anim.open = true / trigger animator

        // ⏳ Tunggu animasi selesai
        yield return new WaitUntil(() => anim.ConsumeFinished());
        //Debug.Log("#998 INI KEBACA GAK NJ");
        // ✅ Baru eksekusi logic

        ghost_comp.SetActive(true);
        state = InstallState.Installed;

    }
    public void ChangeModeWorkshop(Transform cam_player)
    {
        cam_player.transform.position = cam_workspace_pos.transform.position;
        cam_player.transform.rotation = cam_workspace_pos.transform.rotation;
    }

    public bool IsValueValid()
    {
        return isGood;
    }
    //===================//

    public override void Activate()
    {
        throw new System.NotImplementedException();
    }

    public override void Deactivate()
    {
        throw new System.NotImplementedException();
    }

    public override void CheckInteraction()
    {
        throw new System.NotImplementedException();
    }

    public override void ConnectComp(ComponentInteraction comp)
    {
        throw new System.NotImplementedException();
    }

    public override void DisconnectComp()
    {
        throw new System.NotImplementedException();
    }

    public void DropItem()
    {
        throw new System.NotImplementedException();
    }

    public void Execute(Action onComplete)
    {
        throw new NotImplementedException();
    }

    public void CheckId(string id_)
    {
        throw new NotImplementedException();
    }

    public override void PickUp(GameObject tangan_kiri)
    {
        throw new NotImplementedException();
    }

    public override void Drop(GameObject tangan_kiri)
    {
        throw new NotImplementedException();
    }
}



