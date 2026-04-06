using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Canvas_Overlay_AutoFit : MonoBehaviour
{
    public Camera kamera_Canvas_UI;
    LetterBoxer script_letterboxer;
    CanvasScaler kanvas;
    Vector2 Prev_Ratio_, Ratio_;

    // Start is called before the first frame update
    void Start()
    {
        kanvas = GetComponent<CanvasScaler>();
        script_letterboxer = kamera_Canvas_UI.GetComponent<LetterBoxer>();
        Prev_Ratio_ = new Vector2(-99, -99);
    }

    // Update is called once per frame
    void Update()
    {
        Ratio_ = script_letterboxer.Ratio_;
        if (Prev_Ratio_ == Ratio_)
        {
            return;
        }
        else
        {
            if (Ratio_.x == 1)
            {
                kanvas.referenceResolution = new Vector2(1920, (1 / Ratio_.y) * 1080);
            }
            else
            {
                kanvas.referenceResolution = new Vector2((1 / Ratio_.x) * 1920, 1080);
            }
            Prev_Ratio_ = Ratio_;
        }
    }
}
