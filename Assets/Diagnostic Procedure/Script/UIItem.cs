using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class UIItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    RaycastInteractor sc_ray;
    public ComponentInfo data;

    public Image icon;
    public TMP_Text nameText;
    public TMP_Text descText;

    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;

    private Vector3 startPosition;
    private Transform startParent;
    public GameObject spawnedWorldObject;
    private bool isWorldMode = false;
    private Plane dragPlane;
    public RectTransform inventoryPanel;
    private float switchCooldown = 0f;
    void Awake()
    {
        inventoryPanel = GameObject.Find("Inventory Panel").GetComponent<RectTransform>();
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        canvasGroup = gameObject.AddComponent<CanvasGroup>();
        sc_ray = FindAnyObjectByType<RaycastInteractor>();
    }

    public void Setup(ComponentInfo itemData)
    {
        data = itemData;
        icon.sprite = data.icon;
        nameText.text = data.itemName;
        descText.text = data.description;
    }

    // 🔹 Saat mulai drag
    public void OnBeginDrag(PointerEventData eventData)
    {
        startPosition = rectTransform.position;
        startParent = transform.parent;
        sc_ray.sc_uiitem = this;
        canvasGroup.blocksRaycasts = false; // supaya bisa detect drop zone
        transform.SetParent(canvas.transform); // supaya muncul paling atas
    }

    // 🔹 Saat drag berjalan
    public void OnDrag(PointerEventData eventData)
    {
        bool isOverInventory = RectTransformUtility.RectangleContainsScreenPoint(
       inventoryPanel,
       eventData.position,
       canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera
   );
        if (switchCooldown > 0f)
            switchCooldown -= Time.deltaTime;
        // 🔁 TRANSISI DULU
        if (!isOverInventory && !isWorldMode && switchCooldown <= 0f)
        {
            SwitchToWorldMode();
            switchCooldown = 0.05f;
        }
        else if (isOverInventory && isWorldMode && switchCooldown <= 0f)
        {
            SwitchToUIMode();
            switchCooldown = 0.05f;
        }

        // 🔷 MODE 3D
        if (isWorldMode && spawnedWorldObject != null)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            float distance;

            if (dragPlane.Raycast(ray, out distance))
            {
                spawnedWorldObject.transform.position = ray.GetPoint(distance);
            }
        }
        // 🔷 MODE UI
        else
        {
            rectTransform.position = eventData.position;
        }
    }

    // 🔹 Saat dilepas
    public void OnEndDrag(PointerEventData eventData)
    {

        if (isWorldMode)
        {
            canvasGroup.blocksRaycasts = false;

            if (ToolManager.Instance.CurrentTool != null)
            {
                if (ToolManager.Instance.CurrentTool.gameObject != spawnedWorldObject)
                {
                    SwitchToUIMode();
                    transform.SetParent(startParent);
                    rectTransform.position = startPosition;
                }
            }
        }
        else
        {
            canvasGroup.blocksRaycasts = true;

            transform.SetParent(startParent);
            rectTransform.position = startPosition;
        }
        InventoryManager.Instance.SortChildren();
    }
 

    void SwitchToWorldMode()
    {
        isWorldMode = true;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        float distanceFromCamera = 0.5f;
        Vector3 spawnPos = Camera.main.transform.position +
                           Camera.main.transform.forward * distanceFromCamera;

        spawnedWorldObject = Instantiate(
     data.worldPrefab,
     spawnPos,
     Camera.main.transform.rotation * Quaternion.Euler(0, 180, 0)
 );
        if (ToolManager.Instance.CurrentTool == null)
        {
            BaseToolBehaviour current_tool = spawnedWorldObject.GetComponent<BaseToolBehaviour>();
            ToolManager.Instance.SetTool(current_tool);
        }
        StepExecutor.Instance.RegisterSpawnedTool(spawnedWorldObject);
        if (data._category == Category.Tools)
        {
            spawnedWorldObject.transform.localScale = Vector3.one * 0.2f;
        }

        if (spawnedWorldObject.GetComponent<Drag3DHandler>() != null)
        {
            Drag3DHandler drag = spawnedWorldObject.GetComponent<Drag3DHandler>();
            drag.sourceItem = this;
            drag.isDragging = true;//buat sc drag nya langsung true kalau jadi world mode
        }
       


        dragPlane = new Plane(
            Camera.main.transform.forward * -1f,
            spawnedWorldObject.transform.position
        );

        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
    }
    void SwitchToUIMode()
    {
        isWorldMode = false;

        if (spawnedWorldObject != null)
        {
            Destroy(spawnedWorldObject);
        }

        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
    }

    public void ReturnToUI()//Vector2 mousePos
    {
        SwitchToUIMode();
        transform.SetParent(startParent);
        rectTransform.position = startPosition;
    }
}
