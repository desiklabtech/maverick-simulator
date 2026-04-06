using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class EVAPSmokeTest : BaseToolBehaviour
{
    public Camera mainCamera;
    public float moveSpeed = 10f;
    public LayerMask groundLayer;

    private bool isHolding = false;

    public bool isHoldingSprayer = false;
    public bool doneSpray = false;
    public bool isConnect = false;
    public float distance;
    public Transform nozzlePoint; // posisi corong semprotan
    public bool isAnimating = false;
    public bool jangan_gerak = true;
    public LayerMask targetLayer;
    //public GameObject target_location;
    public GameObject target_comp;
    public GameObject def_parent;
    public GameObject trgt_parent;
    // Simpan posisi & rotasi awal nozzle
    Vector3 def_pos;
    Quaternion def_rot;

    Vector3 defnozzleStartPos;
    Quaternion defnozzleStartRot;

    private void Start()
    {
        mainCamera = Camera.main;
        def_pos = transform.position;
        def_rot = transform.rotation;
        //defnozzleStartRot = nozzlePoint.rotation;
        //defnozzleStartPos = nozzlePoint.position;
        //target_location = GameObject.Find("Area Smoke Test");
        target_comp = GameObject.Find("point smog");
    }
    void Update()
    {
        //target_location.transform.GetChild(0).gameObject.SetActive(isConnect);
    }
    public override void ConnectComp(ComponentInteraction comp)
    {
        StartCoroutine(Connect(target_comp.transform));
        //nozzlePoint.transform.SetParent(target_comp.transform);

        isConnect = true;

    }
    IEnumerator Connect(Transform pipe)
    {
        isAnimating = true;

        // Ambil posisi target (PAKAI WORLD SPACE)
        Vector3 targetPos = pipe.position;
        Quaternion targetRot = pipe.rotation;
        Debug.Log("KONEKSI "+pipe.gameObject.name);
        defnozzleStartPos = nozzlePoint.position;
        //defnozzleStartRot = nozzlePoint.rotation;
        float duration = 1.5f;
        float t = 0f;

        // Gerakkan nozzle menuju pipa (ke world space)
        while (t < duration)
        {
            t += Time.deltaTime;
            float progress = t / duration;

            nozzlePoint.position = Vector3.Lerp(nozzlePoint.position, targetPos, progress);
            //nozzlePoint.rotation = Quaternion.Slerp(nozzlePoint.rotation, targetRot, progress);

            yield return null;
        }

        DisconnectComp();
        //isAnimating = false;
    }
    public override void DisconnectComp()
    {
        StartCoroutine(Disconnect(target_comp.transform));
        //nozzlePoint.transform.SetParent(def_parent.transform);
        isConnect = false;
    }

    IEnumerator Disconnect(Transform pipe)
    {
        yield return new WaitForSeconds(5f);
        isAnimating = true;
        // Simpan posisi & rotasi awal nozzle DALAM LOCAL SPACE
        float t = 0f;

        // Kembalikan nozzle ke posisi semula RELATIF terhadap alat
        float duration = 1.5f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float progress = t / duration;

            nozzlePoint.localPosition = Vector3.Lerp(nozzlePoint.localPosition, defnozzleStartPos, progress);
            //nozzlePoint.localRotation = Quaternion.Slerp(nozzlePoint.localRotation, defnozzleStartRot, progress);

            yield return null;
        }
        comp_interact.anim.open = true;
        comp_interact.particle.SetActive(false);

        FinishTest(comp_interact);
        if (alreadyTested)
        {
            executor.NotifyToolUsed(this, target_location.GetComponent<ComponentInteraction>());
        }
        executor.NotifyInstructionProgress(InstructionData.InstructionTrigger.IsToolFinished);
        isAnimating = false;
    }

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

    public override void PickUp(GameObject tangan_kiri)//gamake
    {
        transform.SetParent(tangan_kiri.transform);
        transform.position = tangan_kiri.transform.position;
        inHand = true;
    }

    public override void Drop(GameObject rak)//gamake
    {
        

        transform.SetParent(rak.transform);
        transform.position = def_pos;
        transform.localRotation = def_rot;
        inHand = false;
        alreadyTested = false;
    }
}
