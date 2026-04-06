using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoolantTester : BaseToolBehaviour
{
    public override void Activate()
    {
        throw new System.NotImplementedException();
    }

    public override void CheckInteraction()
    {
        throw new System.NotImplementedException();
    }
    public override void Deactivate()
    {
        throw new System.NotImplementedException();
    }

    public override void DisconnectComp()
    {
        throw new System.NotImplementedException();
    }

    public Transform needle;               // jarum indikator
    //public Transform nozzlePoint;          // ujung alat
    public string targetName = "Radiator"; // nama objek tujuan di scene
    public float moveSpeed = 10f;
    public float detectionDistance = 0.3f;
    public float needleTargetAngle = -45f; // arah jarum ke nilai hasil
    public float fillMaxHeight = 0.3550971f;
    public Renderer rend;

    [SerializeField] private bool isHolding = false;
    [SerializeField] private bool prevIsHolding = false;
    [SerializeField] private bool isHoldingSprayer = false;
    [SerializeField] private bool isAnimating;
    [SerializeField] private bool hasConnected;
    private Vector3 fillStartPos;
    private Quaternion needleStartRot;
    private Transform mainCam;
    public LayerMask targetLayer;
    public float fill;
    public float jarak_kamera;
    public GameObject cam_view;
    public Vector3 def_pos;
    public Quaternion def_rot;
    public Vector3 hand_pos = new Vector3(0.572f, 0.256f, -0.803f);
    public Vector3 hand_rot = new Vector3(5.459f, 43.529f, -0.225f);

    public Vector3 pos_pick;
    public Quaternion rot_pick;
    public GameObject parent;

    Drag3DHandler drag;



    void Start()
    {
        //cam_view.SetActive(false);
        drag = GetComponent<Drag3DHandler>();
      
        mainCam = Camera.main.transform;
        needleStartRot = needle.localRotation;
    }

    void Update()
    {
        if (drag.isDragging)
        {
            def_pos = transform.position;
            def_rot = transform.rotation;
        }
    }

    public override void ConnectComp(ComponentInteraction comp)
    {
        StartCoroutine(AnimatePipe(executor.waitingKomptarget.transform));
       
    }
    IEnumerator AnimatePipe(Transform goal_comp)
    {
        isAnimating = true;
        //Debug.Log("WAH INI HARUS DICEK");
        Vector3 originalPos = def_pos;
        Quaternion originalRot = def_rot;

        float duration = 1.5f;
        float t = 0f;

        // Gerakkan pipa menuju corong semprotan
        while (t < duration)
        {
            t += Time.deltaTime * 0.5f;
            float progress = t / duration;

            // SELALU ambil posisi nozzlePoint saat ini, bukan yang disimpan di awal
            Vector3 targetPos = goal_comp.position;
            Quaternion targetRot = goal_comp.rotation;

            transform.position = Vector3.Lerp(originalPos, targetPos, progress);
            transform.rotation = Quaternion.Slerp(originalRot, targetRot, progress);

            yield return null;
        }

        CheckConnection(executor.waitingKomptarget);

     
    }
    IEnumerator AnimatePipeBack(Transform goal_comp)
    {
        isAnimating = true;

        Vector3 originalPos = pos_pick;
        Quaternion originalRot = rot_pick;
        float duration = 1.5f;
        float t = 0f;
        // Saat proses semprot, biar pipa terus mengikuti corong
        float sprayTime = 1.0f;
        float sprayT = 0f;
        while (sprayT < sprayTime)
        {
            sprayT += Time.deltaTime * 0.5f;

            // Pipa tetap mengikuti nozzle
            transform.position = goal_comp.position;
            transform.rotation = goal_comp.rotation;


            yield return null;
        }

        // Kembalikan ke posisi semula
        t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime * 0.5f;
            float progress = t / duration;

            // Masih bisa gerak, jadi gunakan original target yang sama
            transform.localPosition = Vector3.Lerp(transform.localPosition, def_pos, progress);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, def_rot, progress);

            yield return null;
        }
        isAnimating = false;
        //doneSpray = true;
    }


    void CheckConnection(GameObject obj)
    {
        StartCoroutine(ConnectAndMeasure(obj));
        hasConnected = true;
    }

    IEnumerator ConnectAndMeasure(GameObject target)
    {
        //Debug.Log("🧪 Connected to coolant target!");
        yield return StartCoroutine(FillWater());
        yield return StartCoroutine(AnimatePipeBack(executor.waitingKomptarget.transform));
        yield return StartCoroutine(MoveNeedle());
        yield return new WaitForSeconds(0.5f);

        //currentStep.OnNotifyToolInteraction(toolName, target, executor);
        executor.NotifyInstructionProgress(InstructionData.InstructionTrigger.IsToolFinished);
        //cam_view.SetActive(true);
        FinishTest(target.GetComponent<ComponentInteraction>());
        if (alreadyTested)
        {
            executor.NotifyToolUsed(this, target.GetComponent<ComponentInteraction>());
        }

    }

    IEnumerator FillWater()
    {
        float duration = 8f;
        float elapsed = 0f;
        Material mat = rend.material;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / duration; // NORMALISASI 0–1
            fill = Mathf.Lerp(0f, 1f, t);
            //Debug.Log("ELAPSED " + elapsed +" WAKTU "+t);

            mat.SetFloat("_fill", fill);
            yield return null;
        }

        mat.SetFloat("_fill", 1f);


    }


    IEnumerator MoveNeedle()
    {
        Quaternion startRot = needle.localRotation;
        Quaternion endRot = Quaternion.Euler(0f, -90f, needleTargetAngle);

        float duration = 2.5f; // waktu animasi
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration; // NORMALISASI 0–1

            needle.localRotation = Quaternion.Slerp(startRot, endRot, t);
            yield return null;
        }

        needle.localRotation = endRot; // kunci posisi akhir
    }

    public override void PickUp(GameObject tangan_kiri)
    {
        transform.SetParent(tangan_kiri.transform);
        transform.localPosition = hand_pos;
        transform.localEulerAngles = hand_rot;

        pos_pick = transform.localPosition;
        rot_pick = transform.localRotation;
        cam_view.SetActive(true);


        parent = transform.parent.gameObject;
        GetComponent<BoxCollider>().enabled = false;
        inHand = true;
    }

    public override void Drop(GameObject rak)
    {
        transform.SetParent(rak.transform);
        transform.position = def_pos;
        transform.localRotation = def_rot;
        GetComponent<BoxCollider>().enabled = true;
        if (alreadyTested)
        {
            executor.OnStepCompleted(currentStep);

        }
        alreadyTested = false;
        cam_view.SetActive(false);

        inHand = false;
    }
}
