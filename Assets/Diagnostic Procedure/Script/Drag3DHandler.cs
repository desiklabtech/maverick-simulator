using UnityEngine;

public class Drag3DHandler : MonoBehaviour
{
    [SerializeField]public bool isDragging;
    private Plane dragPlane;
    public UIItem sourceItem;
    public LayerMask componentLayer;
    private void Start()
    {
    }
    void Update()
    {
        
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, Mathf.Infinity, componentLayer))
            {
                Debug.Log("KOMPONEN "+ hit.transform+" CEK");
                if (hit.transform == transform)
                {
                    isDragging = true;

                    // Plane sejajar kamera
                    dragPlane = new Plane(Camera.main.transform.forward, transform.position);
                }
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }

        if (isDragging)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            float distance;

            if (dragPlane.Raycast(ray, out distance))
            {
                transform.position = ray.GetPoint(distance);

                // supaya selalu menghadap kamera
                transform.rotation = Camera.main.transform.rotation * Quaternion.Euler(0, 180, 0);

                CheckInventoryReturn();
                Debug.Log("INI FIX NYALA TERUS");

            }
        }
    }

    void CheckInventoryReturn()
    {
        if (sourceItem == null) return;

        bool isOverInventory = RectTransformUtility.RectangleContainsScreenPoint(
            sourceItem.inventoryPanel,
            Input.mousePosition,
            null
        );

        if (isOverInventory)
        {
            sourceItem.ReturnToUI();//Input.mousePosition
            Destroy(gameObject);

            if (sourceItem.data._category == Category.Tools)
            {
                if (InventoryManager.Instance.indexTab != 1)
                {
                    InventoryManager.Instance.ButtonTab(1);
                }
            }

            if (sourceItem.data._category == Category.Component)
            {
                if (InventoryManager.Instance.indexTab != 0)
                {
                    InventoryManager.Instance.ButtonTab(0);
                }

                InventoryManager.Instance.SortChildren();
            }
        }
    }
}