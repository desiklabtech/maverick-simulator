using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Script_Assembly_Disassembly1 : MonoBehaviour
{

    public Animator anim_assdis;
    [HideInInspector] public bool isExplode;
    [HideInInspector] public float normalize_anim, speed;
    // Start is called before the first frame update
    void Start()
    {
        isExplode = false;
        normalize_anim = 0;
        Time.timeScale = 1;

    }

    // Update is called once per frame
    void Update()
    {
        if (isExplode)
        {
            normalize_anim += Time.deltaTime * speed;
            if (normalize_anim > 1)
            {
                normalize_anim = 1;
            }
        }
        else
        {
            normalize_anim -= Time.deltaTime * speed;
            if (normalize_anim < 0)
            {
                normalize_anim = 0;
            }
        }
        anim_assdis.Play("1", 0, normalize_anim);

    }
    public void ExplodeAnimation()
    {
        isExplode = true;

    }

    public void CombineAnimation()
    {
        isExplode = false;
    }
}
