using UnityEngine;
using UnityEngine.Events;
using System.Linq;

public class InspectRotate : MonoBehaviour
{
    [Header("Rotate")]
    public float rotateSpeed = 10f;

    [Header("Inspection")]
    [Range(0.5f, 0.95f)]
    public float detectThreshold = 0.75f; // makin besar = makin harus tepat ngadep
    public float detectCooldown = 0.5f;   // delay biar ga spam detect

    [SerializeField] private float detectTimer;

    // 6 sisi
    // 0 depan, 1 belakang, 2 kiri, 3 kanan, 4 atas, 5 bawah
    public Transform[] inspectionTargets;
    //private bool[] inspected;
    private Vector3[] sideNormals;
    [SerializeField]private bool[] inspected;

    public UnityEvent<float> OnProgress;
    public UnityEvent OnCompleted;

    private bool dragging;
    public float progress_;
    bool isHole;

    void Awake()
    {
        OnProgress ??= new UnityEvent<float>();
        OnCompleted ??= new UnityEvent();
        ComponentInteraction comp = GetComponent<ComponentInteraction>();
        if (comp.parent_hole != null)
        {
            Transform parent = comp.parent_hole.transform;

            isHole = true;
            inspectionTargets = new Transform[parent.childCount];

            for (int i = 0; i < parent.childCount; i++)
            {
                inspectionTargets[i] = parent.GetChild(i);
            }

            inspected = new bool[inspectionTargets.Length];
        }
        else
        {
            isHole = false;

            inspected = new bool[6];

            sideNormals = new Vector3[6]
            {
        Vector3.forward,   // depan
        Vector3.back,      // belakang
        Vector3.left,      // kiri
        Vector3.right,     // kanan
        Vector3.up,        // atas
        Vector3.down       // bawah
            };
        }

    }
    void Start()
    {
       
    }
    void Update()
    {
        HandleRotate();
        if (isHole)
        {
            HandleHoleInspection();
        }
        else 
        {
            HandleInspection();
        }
    }

    void HandleRotate()
    {
        dragging = Input.GetMouseButton(0);
        if (!dragging) return;

        float mouseX = Input.GetAxis("Mouse X") * rotateSpeed;
        float mouseY = Input.GetAxis("Mouse Y") * rotateSpeed;

        transform.Rotate(Camera.main.transform.up, -mouseX, Space.World);
        transform.Rotate(Camera.main.transform.right, mouseY, Space.World);

    }
    void HandleHoleInspection()
    {
        detectTimer += Time.deltaTime;
        if (detectTimer < detectCooldown) return;

        Vector3 cameraForward = Camera.main.transform.forward;
        Vector3 cameraPos = Camera.main.transform.position;

        for (int i = 0; i < inspectionTargets.Length; i++)
        {
            if (inspected[i]) continue;

            Vector3 dirToTarget = (inspectionTargets[i].position - cameraPos).normalized;
            float dot = Vector3.Dot(cameraForward, dirToTarget);

            if (dot > detectThreshold)
            {
                float distance = Vector3.Distance(cameraPos, inspectionTargets[i].position);

                Ray ray = new Ray(cameraPos, dirToTarget);
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit, distance))
                {
                    if (hit.transform == inspectionTargets[i])
                    {
                        inspected[i] = true;
                        detectTimer = 0f;


                        UpdateProgress();
                        break;
                    }
                }
                Debug.DrawRay(cameraPos, dirToTarget * 5f, Color.blue);

            }
        }
    }
    void HandleInspection()
    {
        detectTimer += Time.deltaTime;
        if (detectTimer < detectCooldown) return;

        Vector3 dirToCamera = (Camera.main.transform.position - transform.position).normalized;

        for (int i = 0; i < sideNormals.Length; i++)
        {
            if (inspected[i]) continue;

            Vector3 worldNormal = transform.TransformDirection(sideNormals[i]);
            float dot = Vector3.Dot(worldNormal, dirToCamera);

            if (dot > detectThreshold)
            {
                inspected[i] = true;
                detectTimer = 0f;
                UpdateProgress();
                break; // ⬅️ penting: 1 sisi per detect
            }
        }
    }


    void UpdateProgress()
    {
        float progress;

        if (isHole)
        {
            progress = inspected.Count(x => x) / (float)inspectionTargets.Length;
        }
        else
        {
            progress = inspected.Count(x => x) / 6f;
        }

        progress_ = progress;
        OnProgress.Invoke(progress);

        if (progress >= 1f)
        {
            enabled = false;
            OnCompleted.Invoke();
        }
    }
    public void Lock()
    {
        enabled = false;
    }

    
}
