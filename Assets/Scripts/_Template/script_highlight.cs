using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class script_highlight : MonoBehaviour
{
    Image img;
    float increasing_alpha;
    bool isBlink;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        var img_color = GetComponent<Image>();
        OnOffBlink();
        if (isBlink)
        {
            increasing_alpha += Time.deltaTime * 2;
        }
        else
        {
            increasing_alpha -= Time.deltaTime * 2;
        }

        img_color.color = new Color(img_color.color.r, img_color.color.g, img_color.color.b, increasing_alpha);
    }

    public void OnOffBlink()
    {
        if (increasing_alpha >= 1)
        {
            isBlink = false;
        }
        else if (increasing_alpha <= 0.2f)
        {
            isBlink = true;
        }
    }
}
