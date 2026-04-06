using UnityEngine;
using UnityEngine.UI;

public class WaterFillController : MonoBehaviour
{
    [Range(0, 1)] public float fill = 0.5f;
    Renderer rend;
    public Slider slid_;
    void Start()
    {
        rend = GetComponent<Renderer>();
    }

    void Update()
    {
        rend.material.SetFloat("_fill", slid_.value);

    }
}
