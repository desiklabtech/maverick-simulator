using System;
using UnityEngine;
using TMPro;
using UnityEngine.Events;

public class Clean : MonoBehaviour
{
    [SerializeField] private Camera _camera;

    [SerializeField] private Texture2D _dirtMaskBase;
    [SerializeField] private Texture2D _brush;


    [SerializeField] private Texture2D _templateDirtMask;
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField, Range(0, 1)]
    private float cleanPercent;
    [SerializeField] private bool isFinished = false;
    [SerializeField, Range(0, 1)]
    private float finishThreshold = 0.7f;

    [SerializeField] private Renderer _renderer;
    [SerializeField] private Material _runtimeMaterial;
    public Vector3 rot_def;
    public UnityEvent<float> OnProgress;
    public UnityEvent OnCompleted;
    private void Start()
    {
        _camera = Camera.main;
        rot_def = transform.localEulerAngles;
        OnProgress ??= new UnityEvent<float>();
        OnCompleted ??= new UnityEvent();
        finishThreshold = 0.1f;

        _renderer = GetComponent<Renderer>();

        _runtimeMaterial = _renderer.material;

        CreateTexture();
        Debug.Log("Object: " + name +
          " | Mask ID: " + _templateDirtMask.GetInstanceID());
    }

    private void Update()
    {
        Debug.Log("INI DI DIAGNOSTIC");
        if (Input.GetMouseButton(0))
        {
            if (Physics.Raycast(_camera.ScreenPointToRay(Input.mousePosition), out RaycastHit hit))
            {
                if (hit.collider.gameObject != gameObject)
                    return;
                Debug.Log("CA");
                Vector2 textureCoord = hit.textureCoord;

                int pixelX = (int)(textureCoord.x * _templateDirtMask.width);
                int pixelY = (int)(textureCoord.y * _templateDirtMask.height);
                for (int x = 0; x < _brush.width; x++)
                {
                    for (int y = 0; y < _brush.height; y++)
                    {
                        int px = pixelX + x;
                        int py = pixelY + y;

                        // Cegah out of bounds
                        if (px < 0 || py < 0 ||
                            px >= _templateDirtMask.width ||
                            py >= _templateDirtMask.height)
                            continue;

                        Color brushPixel = _brush.GetPixel(x, y);
                        Color maskPixel = _templateDirtMask.GetPixel(px, py);

                        float strength = brushPixel.g * 50f; // kecepatan bersih
                        float newValue = maskPixel.g - strength;
                        newValue = Mathf.Clamp01(newValue);

                        _templateDirtMask.SetPixel(
                            px,
                            py,
                            new Color(0, newValue, 0)
                        );
                    }
                }

                //for (int x = 0; x < _brush.width; x++)
                //{
                //    for (int y = 0; y < _brush.height; y++)
                //    {
                //        Color pixelDirt = _brush.GetPixel(x, y);
                //        Color pixelDirtMask = _templateDirtMask.GetPixel(pixelX + x, pixelY + y);

                //        _templateDirtMask.SetPixel(pixelX + x,
                //            pixelY + y,
                //            new Color(0, pixelDirtMask.g * pixelDirt.g, 0));
                //    }
                //}

                _templateDirtMask.Apply();
                CalculateCleanPercentage();
            }
        }
    }
    private void CalculateCleanPercentage()
    {
        if (isFinished) return;

        Color[] pixels = _templateDirtMask.GetPixels();
        int cleanPixelCount = 0;

        foreach (Color c in pixels)
        {
            if (c.g <= 0.2f)
                cleanPixelCount++;
        }

        if (text != null)
        {
            text.text = "Total: " + cleanPercent.ToString("F0") + " %";
        }

        cleanPercent = (float)cleanPixelCount / pixels.Length;
        Debug.Log($"Clean: {cleanPercent:0.0}%");
        OnProgress.Invoke(cleanPercent);
        if (cleanPercent >= finishThreshold)
        {
            transform.localEulerAngles = rot_def;
            OnProgress.Invoke(1);
            FinishCleaning();
            OnCompleted.Invoke();
        }
    }

    private void FinishCleaning()
    {
        isFinished = true;

        Color[] pixels = _templateDirtMask.GetPixels();

        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = new Color(0, 0, 0); // hijau = 0 → bersih total
        }

        _templateDirtMask.SetPixels(pixels);
        _templateDirtMask.Apply();

        Debug.Log("✨ CLEANING FINISHED ✨");

        // OPTIONAL
        // Disable script
        // enabled = false;

        // Trigger event / anim / next step
        // OnCleanCompleted?.Invoke();
    }



    private void CreateTexture()
    {
        _templateDirtMask = new Texture2D(_dirtMaskBase.width, _dirtMaskBase.height);

        Color[] pixels = new Color[_dirtMaskBase.width * _dirtMaskBase.height];

        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.white; // AWALNYA PUTIH
        }

        _templateDirtMask.SetPixels(pixels);
        _templateDirtMask.Apply();

        _runtimeMaterial.SetTexture("_MaskTexture", _templateDirtMask);
    }

}
