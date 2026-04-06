using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class Script_Rotate_Drag_OBJ : MonoBehaviour
{
    [Range(1, 10)]
    public float rootSpeed = 5;
    public enum MyEnum49 { Horizontal, Vertical, both }
    public MyEnum49 pilih;
    [Header("status RotateDrag")]
    public bool rotON;

    //touch screen rotasi
    private float width;
    private float height;
    Vector2 began_touch;
    private Vector3 rotasi_;
    int sensitifi_touch;
    void Awake()
    {
        sensitifi_touch = 10;//semakin kecil semakin sensitif
        width = (float)Screen.width / 2.0f;
        height = (float)Screen.height / 2.0f;
        //rotasi_ = new Vector3(0.0f, 0.0f, 0.0f);
    }

    void Update()
    {
        if (Input.GetMouseButton(1))
        {
            Debug.Log("CACACA");
            // selama klik kanan ditahan
            if (rotON)
            {
                if (pilih == MyEnum49.Horizontal)
                {
                    methodeNya(1);
                }
                else if (pilih == MyEnum49.Vertical)
                {
                    methodeNya(2);
                }
                else if (pilih == MyEnum49.both) { methodeNya(1); methodeNya(2); }
            }
        }



    }
    void methodeNya(int isHelp)
    {
        float rotX = Input.GetAxis("Mouse X") * rootSpeed /** Mathf.Deg2Rad*/; //buat kiri kanan
        float rotY = -Input.GetAxis("Mouse Y") * rootSpeed /** Mathf.Deg2Rad*/; //buat atas bawah

        if (Input.touchCount == 1)
        {
            rotX = Input.touches[0].deltaPosition.x * rootSpeed * (Mathf.Deg2Rad / sensitifi_touch);
            rotY = -Input.touches[0].deltaPosition.y * rootSpeed * (Mathf.Deg2Rad / sensitifi_touch);
        }


        if (isHelp == 1)
        {
            transform.Rotate(Vector3.up, -rotX, Space.World);
        }
        else if (isHelp == 2)
        {
            transform.Rotate(Vector3.left, -rotY, Space.World);
        }
    }
}
