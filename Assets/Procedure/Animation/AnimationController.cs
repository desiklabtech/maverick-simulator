using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationControllerDiagnostic : MonoBehaviour, IInteractable
{
    public Animator anim;
    public bool open;//maksudnya apakah nomrlaizenya 0 atau 1
    public float norm_time;
    public float speed;
    public bool isFinished = false;
    public bool alreadyFinished = false;

    //tambahan'
    public bool onHold;

    public void DropItem()
    {
        throw new System.NotImplementedException();
    }

    public void Interact()
    {
        //anim.enabled = true;

        open = !open;
        alreadyFinished = false;


    }

    // Start is called before the first frame update
    void Start()
    {
        if (anim == null)
        {
            anim = GetComponent<Animator>();
        }
        if (speed == 0)
        {
            speed = 1;
        }
        open = true;
        //norm_time = 1;
    }

    // Update is called once per frame
    void Update()
    {
        isFinished = false;

        if (!onHold)
        {
            if (!open)
            {
                if (norm_time < 1)
                {
                    norm_time += Time.deltaTime * speed;
                    alreadyFinished = false;
                }
                else
                {
                    norm_time = 1f;
                    FinishOnce();
                }
            }
            else
            {
                if (norm_time > 0)
                {
                    norm_time -= Time.deltaTime * speed;
                    alreadyFinished = false;

                }
                else
                {
                    norm_time = 0f;
                    FinishOnce();
                }
            }
        }
        anim.Play(0, 0, norm_time);


    }
    public void Lifting(bool isUp)
    {
        if (isUp)
        {
            open = false;
        }
        else
        {
            open = true;

        }

        alreadyFinished = false;
    }
    void FinishOnce()
    {
        if (alreadyFinished) return;

        isFinished = true;   // 🔥 true 1 frame
        alreadyFinished = true;
    }
    // 🔒 OPTIONAL (lebih aman buat coroutine)
    public bool ConsumeFinished()
    {
        if (!isFinished) return false;

        isFinished = false;
        return true;
    }
}

