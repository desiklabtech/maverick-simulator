using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AssemblyDisassembly : MonoBehaviour
{
    [Header("Counts")]
    public int QuestNow;
    public int totalquest;
    public float normalized_;
    [Header("Animator")]
    public Animator anim49;
    bool selesai, normstats;
    bool playAnimation;
    // Use this for initialization
    void Start()
    {
        selesai = true;
        playAnimation = true;
        Time.timeScale = 1;

    }
    // Update is called once per frame
    void Update()
    {
        if (normstats) normalized_ = anim49.GetCurrentAnimatorStateInfo(0).normalizedTime;
        if (normalized_ <= 0) normalized_ = 0; if (normalized_ >= 1) normalized_ = 1;

        #region for Continue Assembly & disassembly
        if (anim49.GetBool("isTrue") && anim49.GetCurrentAnimatorStateInfo(0).IsName(QuestNow.ToString())
            && anim49.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.95f)
        {


            QuestNow++;
            if (QuestNow >= totalquest)
            {
                QuestNow = totalquest;
            }
        }
        else if (anim49.GetBool("isReverse") && !anim49.GetCurrentAnimatorStateInfo(0).IsName(QuestNow.ToString())
            && anim49.GetCurrentAnimatorStateInfo(0).normalizedTime <= 0.05f && normalized_ != 0)
        {
            play49(-1, 1);
            QuestNow--;
            if (QuestNow <= 0)
            {
                QuestNow = 0;
            }

        }

        #endregion
    }
    public void disStep()
    {
        if (playAnimation)
        {
            normstats = true;
            offbool();
            if (normalized_ == 1) normalized_ = 0;
            if (anim49.GetCurrentAnimatorStateInfo(0).IsName(QuestNow.ToString())) normalized_ = 0;
            anim49.SetBool("isReverse", false);
            anim49.SetBool("isTrue", false);
            QuestNow++;
            play49(1, normalized_);
            if (QuestNow >= totalquest)
            {
                QuestNow = totalquest;
            }
        }

    }
    public void assStep()
    {
        if (playAnimation)
        {

            if (normalized_ == 0) normalized_ = 1;
            if (!anim49.GetCurrentAnimatorStateInfo(0).IsName(QuestNow.ToString())) normalized_ = 1;
            anim49.SetBool("isReverse", false);
            anim49.SetBool("isTrue", false);
            play49(-1, normalized_);
            QuestNow--;
            if (QuestNow <= 0)
            {
                QuestNow = 0;
            }
        }

    }
    public void disCont()
    {
        if (playAnimation)
        {
            normstats = true;
            offbool();
            if (normalized_ == 1) normalized_ = 0;
            if (anim49.GetCurrentAnimatorStateInfo(0).IsName(QuestNow.ToString())) normalized_ = 0;
            anim49.SetBool("isReverse", false);
            anim49.SetBool("isTrue", true);
            QuestNow++;
            play49(1, normalized_);
            if (QuestNow >= totalquest)
            {
                QuestNow = totalquest;
            }
        }

    }
    public void assCont()
    {
        if (playAnimation)
        {
            normstats = true;
            offbool();
            if (normalized_ == 0) normalized_ = 1;
            if (!anim49.GetCurrentAnimatorStateInfo(0).IsName(QuestNow.ToString())) normalized_ = 1;
            anim49.SetBool("isTrue", false);
            anim49.SetBool("isReverse", true);
            play49(-1, normalized_);
            QuestNow--;
            if (QuestNow <= 0)
            {
                QuestNow = 0;
            }
        }

    }
    public void disEnd()
    {
        if (playAnimation)
        {
            normstats = true;
            offbool();

            anim49.SetBool("isReverse", false);
            anim49.SetBool("isTrue", false);
            for (int i = 0; i < totalquest + 1; i++)
            {
                anim49.SetFloat("isSpeed", 1);
                anim49.Play(i.ToString(), 0, 1);
            }
            QuestNow = totalquest;
        }

    }
    public void assEnd()
    {
        if (playAnimation)
        {
            selesai = true;
            anim49.SetBool("isReverse", false);
            anim49.SetBool("isTrue", false);
            for (int i = totalquest; i > 0; i--)
            {
                anim49.SetFloat("isSpeed", -1);
                anim49.Play(i.ToString(), 0, 0);
            }
            QuestNow = 0;
        }
    }
    void offbool()
    {
        selesai = false;
    }
    void play49(float speed, float normalized)
    {
        anim49.SetFloat("isSpeed", speed);
        anim49.Play(QuestNow.ToString(), 0, normalized);
    }

    public void PlayAndPauseFunction(bool isPlay)
    {
        if (isPlay)
        {
            Time.timeScale = 1;
            playAnimation = true;
        }
        else
        {
            Time.timeScale = 0;
            playAnimation = false;
        }
    }
}
