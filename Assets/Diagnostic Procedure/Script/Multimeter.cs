using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Multimeter : BaseToolBehaviour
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

    public override void Drop(GameObject tangan_kiri)
    {
        throw new System.NotImplementedException();
    }

    public override void PickUp(GameObject tangan_kiri)
    {
        throw new System.NotImplementedException();
    }
    public GameObject target_location;
    public TextMeshPro text_multimeter;

    public float realValue = 15.6f;   // nilai asli
    public float noiseAmount = 0.05f; // seberapa goyang
    public float updateSpeed = 20f;   // kecepatan refresh

    float shownValue;
    public bool isUpdate;
    public bool isConnecting;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isUpdate)
        {
            float noise = Random.Range(-noiseAmount, noiseAmount);

            // smooth biar gak terlalu kasar
            shownValue = Mathf.Lerp(shownValue, realValue + noise, Time.deltaTime * updateSpeed);

            text_multimeter.text = shownValue.ToString("F2");
        }
        else
        {
            text_multimeter.text = 0.ToString("F2");
        }

    }

    public override void ConnectComp(ComponentInteraction comp_interact)
    {
        if (isConnecting) return;

        StartCoroutine(ConnectThenDisconnect(comp_interact));
    }

    IEnumerator ConnectThenDisconnect(ComponentInteraction comp_interact)
    {
        isConnecting = true;

        isUpdate = true;

        // 1️⃣ Jalankan anim connect
        comp_interact.anim.open = false;

        // 2️⃣ Tunggu anim selesai
        float timer = 0f;

        yield return new WaitUntil(() =>
        {
            timer += Time.deltaTime;
            return comp_interact.anim.ConsumeFinished() || timer > 3f;
        });
        //yield return new WaitUntil(() => comp_interact.anim.ConsumeFinished());
        // bikin noise kecil random

        //yield return new WaitForSeconds(5f);
        // 3️⃣ Jalankan anim disconnect
        comp_interact.anim.open = true;

        // 4️⃣ Tunggu anim disconnect selesai
        yield return new WaitUntil(() => comp_interact.anim.ConsumeFinished());
        Debug.Log("INI KEBACA GAK YA #@@");
        // 5️⃣ Lanjut logic kamu
        FinishTest(comp_interact);

        if (alreadyTested)
        {
            isUpdate = false;

            executor.NotifyToolUsed(this, comp_interact);
            Debug.Log("#INI GMNA");
        }

        executor.NotifyInstructionProgress(InstructionData.InstructionTrigger.IsToolFinished);
        isConnecting = false;
    }

    public override void DisconnectComp()
    {
        throw new System.NotImplementedException();
    }
}
