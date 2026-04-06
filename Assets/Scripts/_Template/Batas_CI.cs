using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Batas_CI : MonoBehaviour {
    public static bool disable_zoom;

    public void OnMouseEnter()
    {
        disable_zoom = true;
    }
    public void OnMouseExit()
    {
        disable_zoom = false;
    }
}
