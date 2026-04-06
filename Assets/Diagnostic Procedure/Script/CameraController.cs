using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
public class CameraPositions
{
    public int dummy; //biar inspector gak pakai string pertama
    public string ComponentName;
    public Transform pointPosition;
}
public class CameraControllerDiagnostic : MonoBehaviour, IInteractable
{
    public static CameraControllerDiagnostic Instance;
   
    public bool cameraChanging;
    public static bool isCameraChanging;
    public int idPosition;
    public GameObject mainCamera;
    public float moveSpeed_;
    public float rotationSpeed_;


    [Header("Template Posisi Kamera Sesuai Komponen")]
    public CameraPositions[] templatePosition;

    public float moveSmooth = 0.2f; // makin kecil makin halus
    private Vector3 velocity = Vector3.zero;

    [SerializeField] private float duration = 2f;

    [SerializeField] private float timer;
    [SerializeField] public bool isCameraDone;
    // simpan posisi & rotasi awal sebelum pindah
    [SerializeField] private Vector3 startPos;
    [SerializeField] private Quaternion startRot;

    public RaycastInteractor raycast;
    public GameObject back_button;
    public bool isWalk;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        isCameraChanging = false;
        idPosition = 0;


        startPos = mainCamera.transform.position;
        startRot = mainCamera.transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {
       
        if (!isWalk)
        {
            Debug.Log(isCameraChanging + " ATAS A");

            if (timer < duration && cameraChanging)
            {
                isCameraChanging = true;

                timer += Time.deltaTime;
                float t = Mathf.Clamp01(timer / duration);

                // posisi
                mainCamera.transform.position = Vector3.Lerp(startPos, templatePosition[idPosition].pointPosition.position, t);
                // rotasi
                mainCamera.transform.rotation = Quaternion.Slerp(startRot, templatePosition[idPosition].pointPosition.rotation, t);
            }
        }
        else
        {

            if (timer < duration && cameraChanging)
            {
                isCameraChanging = true;

                timer += Time.deltaTime;
                float t = Mathf.Clamp01(timer / duration);

                // posisi
                mainCamera.transform.position = Vector3.Lerp(templatePosition[idPosition].pointPosition.position, startPos, t);
                // rotasi
                mainCamera.transform.rotation = Quaternion.Slerp(templatePosition[idPosition].pointPosition.rotation, startRot, t);
            }
        }


        if (timer > duration)
        {
            isCameraDone = true;
            cameraChanging = false;
        }
    }

    public void Interact()
    {
       // PlayerController.input_on = false;
        //isWalk = false;
        startPos = mainCamera.transform.position;
        startRot = mainCamera.transform.rotation;
        //timer = 0;
      


    }
    public void ChangeCameraPosition(int num_)
    {
        startPos = mainCamera.transform.position;
        startRot = mainCamera.transform.rotation;

        cameraChanging = true;
        idPosition = num_;
        timer = 0;

    }
    public void DropItem()
    {
        throw new System.NotImplementedException();
    }

   
}
