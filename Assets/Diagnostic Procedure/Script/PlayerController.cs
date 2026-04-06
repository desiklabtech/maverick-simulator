using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Terresquall;

public class PlayerController : MonoBehaviour
{
    public float zoomSpeed = 10f;       // Kecepatan zoom
    public float minZoom = 20f;         // FOV minimum
    public float maxZoom = 60f;         // FOV maksimum
    public float speed = 4f;
    [Header("Mata/Camera")]
    public Camera cam;
    public float sensitivity = 40f;
    public float smooth_time = 0.05f;
    float xRot = 0f;
    float yRot = 0f;
    float xVel = 0f;
    float yVel = 0f;
    public bool isHold;
    public static bool input_on;
    public bool input_on_;
    public UserGuide_ objUserGuide;

    public GameObject[] panels_;

    //tambahan
    public static bool panelActive;
    public bool onLiftArea;
    public GameObject joystick;
    public GameObject img_kiri;
    public GameObject img_kanan;
    public GameObject workspaceUI;
    public GameObject notification_close;
    public TextMeshProUGUI text_mode;
    private CharacterController controller;
    Rigidbody rb;
    void Start()
    {
        controller = GetComponent<CharacterController>();
        rb = GetComponent<Rigidbody>();
        input_on = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        ChangeMode(false);// awal false karena bukan workshop mode
        panelActive = false;


    }
    //tambahan
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("AreaLift"))
        {
            onLiftArea = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("AreaLift"))
        {
            onLiftArea = false;
        }
    }

    public bool TheresActivePanel()
    {
        for (int i = 0; i < panels_.Length; i++)
        {
            if (panels_[i].activeInHierarchy)
            {
                return true;
            }
        }
        return false;
    }
    //tambahan

    void Update()
    {

        bool touchLeft = false;
        bool touchRight = false;

        if (Input.touchCount > 0)
        {
            foreach (Touch touch in Input.touches)
            {
                if (IsTouchOnLeftSide(touch))
                {
                    touchLeft = true;
                    break;
                }
                if (IsTouchOnRightSide(touch))
                {
                    touchRight = true;
                    break;

                }
            }
        }

        if (input_on)
        {
            if (panelActive)
            {
                isHold = true;
            }
            else
            {
                isHold = Input.GetKey(KeyCode.LeftAlt);
            }

            if (isHold)
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
            }

        }

        //if (isHold)
        //{
        //    Cursor.lockState = CursorLockMode.None;
        //    Cursor.visible = true;
        //}
        //else
        //{
        //    if (!CameraController.isCameraChanging)
        //    {
        //        Cursor.lockState = CursorLockMode.Locked;
        //        Cursor.visible = false;
        //    }
        //    else if (!CameraController.isCameraChanging)
        //    {
        //        Cursor.lockState = CursorLockMode.None;
        //        Cursor.visible = true;
        //    }
        //}


        // --------------------------------------
        if (Input.mousePresent)
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.001f)
            {
                cam.fieldOfView -= scroll * zoomSpeed;
                cam.fieldOfView = Mathf.Clamp(cam.fieldOfView, minZoom, maxZoom);
            }
        }
        float t = Mathf.InverseLerp(minZoom, maxZoom, cam.fieldOfView);
        sensitivity = Mathf.Lerp(60, 120, t);
        input_on_ = input_on;

        BodyMovement();
    }
    private void LateUpdate()
    {
        if (input_on)
        {
            if (isHold)
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                if (!CameraControllerDiagnostic.isCameraChanging)
                {
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                    EyeMovement();
                }
                else
                {
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                }
            }
        }


    }
    bool IsJoystickActive()
    {
        return Mathf.Abs(VirtualJoystick.GetAxisRaw("Horizontal")) > 0.01f ||
               Mathf.Abs(VirtualJoystick.GetAxisRaw("Vertical")) > 0.01f;
    }

    bool IsUsingTouch()
    {
        return Input.touchCount > 0;
    }
    bool IsTouchOnRightSide(Touch touch)
    {
        return touch.position.x > Screen.width * 0.5f;
    }
    bool IsTouchOnLeftSide(Touch touch)
    {
        return touch.position.x < Screen.width * 0.5f;
    }
    void EyeMovement()
    {
        if (!input_on) return;

        // =====================
        // TOUCH (mobile + touchscreen laptop)
        // =====================
        if (IsUsingTouch())
        {
            foreach (Touch touch in Input.touches)
            {
                if (touch.phase == TouchPhase.Moved && IsTouchOnRightSide(touch))
                {
                    Vector2 delta = touch.deltaPosition;
                    ApplyLook(delta.x, delta.y);
                }
            }
            return;
        }

        // =====================
        // MOUSE (PC)
        // =====================
        float mouseX = Input.GetAxisRaw("Mouse X");
        float mouseY = Input.GetAxisRaw("Mouse Y");

        ApplyLook(mouseX, mouseY);
    }
    bool UsingTouch()
    {
        return Input.touchCount > 0;
    }

    bool UsingMouse()
    {
        return Mathf.Abs(Input.GetAxisRaw("Mouse X")) > 0.01f ||
               Mathf.Abs(Input.GetAxisRaw("Mouse Y")) > 0.01f;
    }
    void ApplyLook(float x, float y)
    {
        x = Mathf.Clamp(x, -5f, 5f);
        y = Mathf.Clamp(y, -5f, 5f);

        x *= sensitivity * 0.02f;
        y *= sensitivity * 0.02f;

        if (UsingTouch())
        {
            // TOUCH (drag natural)
            xRot += y;
            yRot -= x;
        }
        else if (UsingMouse())
        {
            // MOUSE (FPS style)
            xRot -= y;
            yRot += x;
        }

        xRot = Mathf.Clamp(xRot, -80f, 80f);

        cam.transform.localRotation = Quaternion.Euler(xRot, 0f, 0f);
        transform.rotation = Quaternion.Euler(0f, yRot, 0f);
    }

    void BodyMovement()
    {
        if (!input_on) return;
        float h = Input.GetAxisRaw("Horizontal") + VirtualJoystick.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical") + VirtualJoystick.GetAxisRaw("Vertical");

        Vector3 move = transform.right * h + transform.forward * v;

       
       controller.Move(move.normalized * speed * Time.deltaTime);
    }

    public void ChangeMode(bool isWorkshop)
    {
        if (isWorkshop)
        {
            input_on = false;
            workspaceUI.SetActive(true);
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            text_mode.text = "Work Mode";
            QuestIndicator.isShow = false;
            RaycastInteractor.raycastMode = RaycastInteractor.RaycastMode.MousePosition;
            TodoListManager.Instance.LockingOn(isWorkshop);



        }
        else
        {
            if (ToolManager.Instance.CurrentTool == null)
            {
                input_on = true;
                workspaceUI.SetActive(false);

                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                text_mode.text = "Free Mode";
                QuestIndicator.isShow = true;

                RaycastInteractor.raycastMode = RaycastInteractor.RaycastMode.CenterScreen;

                cam.transform.localPosition = new Vector3(0, 1.62f, 0);
                Debug.Log("KENA CLICK");
                TodoListManager.Instance.LockingOn(isWorkshop);

            }
            else
            {
                StartCoroutine(RaycastInteractor.Instance.DelayNotification(notification_close, 2));
            }
            


        }

    }
}
