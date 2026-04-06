using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class RaycastInteractor : MonoBehaviour
{
    public static RaycastInteractor Instance;
    public enum RaycastMode
    {
        CenterScreen,
        MousePosition
    }

    public enum InteractionMode
    {
        None,
        Inspect,
        Testing,
        Clean
    }

    public PlayerController sc_player;
    [Header("Raycast Mode")]
    public static RaycastMode raycastMode = RaycastMode.MousePosition;
    public InteractionMode interaction_mode = InteractionMode.None;

    public Camera cam;
    public float rayDistance = 8f;
    public LayerMask interactLayer;
    public Animator anim;

    // public HoverOverlay current_outline;
    public Outline outline;
    [Header("Warning Panel Jacklift")]
    public AnimationControllerDiagnostic scAnimJacklift;
    public GameObject panelTooHigh;
    public GameObject panelTooLow;

    [Header("Prefab UI")]
    public RectTransform ui_comp_info;
    public TextMeshProUGUI text_comp_info;
    public Transform current_target;
    public Vector2 uiOffset = new Vector2(0, 1000f);
    public Canvas canvas;

    [Header("Interactor")]
    public StepExecutor sc_step_executor;
    public float holdDuration = 0.6f;

    private float holdTimer;
    public bool isHolding;
    public bool actionDone;
    public GameObject target_interaction;

    [Header("UI")]
    public Image img;
    public GameObject img_par;
    public GameObject panelCompleted;
    public Button btn_check;
    public Button btn_testing;

    public Ray ray;

    [Header("Rak")]
    public GameObject rak;
    ComponentType current_componentType;
    public GameObject toolstips;
    public TextMeshProUGUI text;
    public bool inputDown = false;
    public bool inputHold = false;
    public bool inputUp = false;
    [Space]
    [Header("Posisi Komponen")]
    public ComponentPositionLibrary scComp;
    public ComponentInteraction sc_componentinteraction;
    public UIItem sc_uiitem;
    public static bool ray_on;
    public ComponentInteraction heldComponent;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        raycastMode = RaycastMode.CenterScreen;
        ray_on = true;
    }
  
    void Update()
    {
        UpdateRay();
        HandleInput();
        if (!ray_on || EventSystem.current.IsPointerOverGameObject())
            return;

        HandleRaycast();
        if (Input.GetKeyDown(KeyCode.P))
        {
            Debug.Break();
        }
    }
    void HandleInput()
    {
        inputDown = false;
        inputHold = false;
        inputUp = false;

        // Mouse
        inputDown |= Input.GetMouseButtonDown(0);
        inputHold |= Input.GetMouseButton(0);
        inputUp |= Input.GetMouseButtonUp(0);

        // Touch
        if (Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);

            if (t.phase == TouchPhase.Began)
                inputDown = true;

            if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)
                inputHold = true;

            if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                inputUp = true;
        }
    }
    void UpdateRay()
    {
        if (raycastMode == RaycastMode.CenterScreen)
        {
            ray = new Ray(transform.position, transform.forward);
        }
        else // MousePosition
        {
            ray = cam.ScreenPointToRay(Input.mousePosition);
        }
        Debug.DrawRay(ray.origin, ray.direction * rayDistance, Color.red);

    }
    void HandleRaycast()
    {
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, rayDistance, interactLayer))
        {
            Transform target = hit.collider.transform;
            if (current_target != target)
            {
                SetNewTarget(hit);
            }
            
            UpdateUIPosition(target);

            if (inputDown)
            {
                HandleClick(hit);

            }

            if (inputDown && !isHolding )
            {
                StartHold();
            }

            if (inputHold && isHolding)
            {
                if (holdTimer > 0.1f) // sedikit delay
                {
                    if (hit.transform.GetComponent<LiftControl>() == null)
                        img_par.SetActive(true);
                }
                HandleHold(hit);

            }

            if (inputUp){
                HandleRelease(hit);

            }

        }
        else
        {
            Debug.Log("RESET HOLD");
            ClearTarget();
            ResetHold();
            img_par.SetActive(false);
        }
    }
    void UpdateUIPosition(Transform target)
    {
        Vector2 screenPos = cam.WorldToScreenPoint(target.position);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            ui_comp_info.parent as RectTransform,
            screenPos,
            null,
            out Vector2 localPos
        );

        ui_comp_info.anchoredPosition = localPos + uiOffset / canvas.scaleFactor;
    }
    void HandleClick(RaycastHit hit)
    {
        IInteractable interact = hit.collider.GetComponent<IInteractable>();
        AnimationControllerDiagnostic anim = hit.collider.GetComponent<AnimationControllerDiagnostic>();

        if (interact == null || anim == null)
            return;

        if (hit.transform.GetComponent<ComponentInteraction>() != null)
            return;

        PortalExitScene portal = hit.transform.GetComponent<PortalExitScene>();

        if (portal != null)
        {
            StartInteraction(anim, portal);
            return;
        }

        interact.Interact();
    }

    void HandleHold(RaycastHit hit)
    {
        
        // Lift control (special case)
        if (hit.transform.TryGetComponent<LiftControl>(out LiftControl lift) &&
            hit.transform.GetComponent<IInteractable>() != null)
        {
            lift.LiftControlling(true, lift.isUp);

            if (lift.gameObject.name == sc_step_executor.waitingKompName)
            {
                sc_step_executor.OnHold(lift.gameObject);
            }

            return;
        }

       
        holdTimer += Time.deltaTime;

        if (holdTimer >= holdDuration && !actionDone )
        {

            if (raycastMode == RaycastMode.MousePosition)
            {
                HandleMouseModeInteraction(hit);
            }
            else
            {
                HandleCenterModeInteraction(hit);
            }
            actionDone = true;

            ui_comp_info.gameObject.SetActive(false);
            img_par.SetActive(false);
        }
       
        Debug.Log("RaycastInteractor-269" + actionDone);

        img.fillAmount = holdTimer/holdDuration;
    }

    void HandleMouseModeInteraction(RaycastHit hit)
    {
        if (!hit.transform.TryGetComponent(out ComponentInteraction comp))
            return;

        if (comp.current_diagnosis == ComponentInteraction.Diagnosis.Broken)
        {
         
            if (!sc_step_executor.waitingKompStep.isInstall)//untuk ambil komponen rusak
            {
                comp.PickUp();
                sc_step_executor.waitingKompStep.OnHold(comp.gameObject,sc_step_executor); //OnHold(comp.gameObject)
            }
        }
        else if (comp.current_diagnosis == ComponentInteraction.Diagnosis.Testing)
        {
            comp.Interact();
        }
        else
        {
            sc_step_executor.OnHold(comp.gameObject);
        }
    }
    void HandleCenterModeInteraction(RaycastHit hit)
    {
        if (!hit.transform.TryGetComponent(out ComponentInteraction comp))
            return;

        if (hit.transform.gameObject.name != "Canister Area" &&
            hit.transform.gameObject.name != "Exhaust")
        {
            if (scAnimJacklift.norm_time == 0)
            {
                ChangingMode(hit.transform);
            }
            else
            {
                StartCoroutine(DelayNotification(panelTooHigh, 4));
            }
        }
        else
        {
            if (scAnimJacklift.norm_time >= 0.8f)
            {
                ChangingMode(hit.transform);
            }
            else
            {
                StartCoroutine(DelayNotification(panelTooLow, 4));
            }
        }
    }
    void HandleRelease(RaycastHit hit)
    {

        if (hit.collider.TryGetComponent(out ComponentInteraction comp) &&
             sc_uiitem != null)
        {
            if (sc_uiitem.data.inGoodCondition &&
                comp.data.itemName == sc_uiitem.data.itemName)
            {
                if (sc_step_executor.waitingKompStep.isInstall)
                {
                    comp.Drop();
                    sc_step_executor.waitingKompStep.OnHold(hit.transform.gameObject, sc_step_executor); //OnHold(comp.gameObject)
                    //sc_step_executor.OnHold(hit.transform.gameObject);
                    //sc_step_executor.NotifyInstructionProgress(
                    //InstructionData.InstructionTrigger.Installed);
                    Destroy(sc_uiitem.spawnedWorldObject);
                    Destroy(sc_uiitem.gameObject);
                }
            }
        }
        ResetHold();
        img_par.SetActive(false);
    }
    void SetNewTarget(RaycastHit hit)
    {
        ClearTarget();

        current_target = hit.transform;

        outline = current_target.GetComponent<Outline>();
        if (outline != null)
            outline.enabled = true;

        text_comp_info.text = current_target.name;
        ui_comp_info.gameObject.SetActive(true);

        ComponentType type = hit.collider.GetComponent<ComponentType>();

        if (type != null)
        {
            current_componentType = type;
            toolstips.SetActive(true);
            TooltipsCondition();
        }
    }
    public void StartInteraction(AnimationControllerDiagnostic anim_ctrl, PortalExitScene sc_ext)
    {
        StartCoroutine(WaitUntilFinished(anim_ctrl, sc_ext));
    }
    IEnumerator WaitUntilFinished(AnimationControllerDiagnostic anim_ctrl, PortalExitScene sc_ext)
    {
        if (sc_ext.sc_step.allTaskCompleted)
        {
            anim_ctrl.Interact();
            PlayerController.input_on = false;

            // Tunggu sampai anim selesai
            yield return new WaitUntil(() => anim_ctrl.alreadyFinished);
            CameraControllerDiagnostic.Instance.cameraChanging = true;
            CameraControllerDiagnostic.Instance.Interact();

            yield return new WaitUntil(() => CameraControllerDiagnostic.Instance.isCameraDone);

            sc_ext.Exit();
        }
        else
        {
            sc_ext.Exit();

        }

    }
  
    void StartHold()
    {
        isHolding = true;
        holdTimer = 0;
        actionDone = false;
    }

    void ResetHold()
    {
        isHolding = false;
        holdTimer = 0;
        actionDone = false;
    }
   
    public void TooltipsCondition()
    {
        if (current_componentType.type_ == ComponentType.TypeInteraction.Hold)
        {
            text.text = "Hold left mouse for interaction";
        }
        else if (current_componentType.type_ == ComponentType.TypeInteraction.Click)
        {
            text.text = "Click left mouse for interaction";
        }
    }
    void ClearTarget()
    {
        if (outline != null)
        {
            //current_outline.OnHoverExit();
            outline.enabled = false;

        }
        // 🔴 MATIKAN TOOLTIP
        if (current_componentType != null)
        {
            toolstips.SetActive(false);
            current_componentType = null;
        }

        //current_outline = null;
        current_target = null;
        ui_comp_info.gameObject.SetActive(false);
    }

    public void ChangingMode(Transform hit)
    {
        TodoListManager.Instance.current_LockOnIndexes.Clear();

        TodoListManager.Instance.current_LockOnIndexes =
            TodoListManager.Instance.CheckCompNameQuest(hit.gameObject.name);

        hit.GetComponent<ComponentInteraction>().ChangeModeWorkshop(cam.transform);
        raycastMode = RaycastMode.MousePosition;
        sc_player.ChangeMode(true);
    }
    public IEnumerator DelayNotification(GameObject panelToShow, float sec)
    {
        panelToShow.SetActive(true);
        yield return new WaitForSeconds(sec);
        panelToShow.SetActive(false);
    }

}
