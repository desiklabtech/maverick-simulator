using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class LibraryTestingComp : MonoBehaviour
{
    [Header("Library Tools")]
    public GameObject[] tools;
    public GameObject[] menu_tools;
    public GameObject[] button_tools;
    [Header("Configuration")]
    public bool isDragging;
    public bool isFirst;
    public GameObject currentObject;
    public bool isHolding;
    public bool isSpawn;
    public bool isEnterTrash;
    public bool previsHolding;
    public bool jngan_gerak;
    public float distance = 4f;
    public float jarak_kamera;
    public string name_test;
    public GameObject prefab;
    public GameObject current_testing_tool;
    public Transform parent_item;
    [Header("Tools")]
    public Camera mainCamera;       // referensi canvas tempat tombol berada
    public StepExecutor executor;       // referensi canvas tempat tombol berada
    public GameObject button_trash;       // referensi canvas tempat tombol berada
    public Button button_connect;
    public Button button_disconnect;
    public Transform tangan_kiri;


    public int spawnableLayerMask;
    // Start is called before the first frame update
    void Start()
    {
        spawnableLayerMask = 1 << LayerMask.NameToLayer("component_spawn");

        executor = FindObjectOfType<StepExecutor>();
        mainCamera = Camera.main;
        //menu_tools = new GameObject[tools.Length];

        for (int i = 0; i < tools.Length; i++)
        {
            int index = i;
            //menu_tools[i] = Instantiate(prefab, parent_item);
            //menu_tools[i].transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = tools[index].name;
            EventTrigger trigger = menu_tools[i].gameObject.AddComponent<EventTrigger>();

            EventTrigger.Entry entry = new EventTrigger.Entry();
            entry.eventID = EventTriggerType.PointerDown;
            entry.callback.AddListener((data) => { ButtonSpawn(tools[index].name); });

            trigger.triggers.Add(entry);

            EventTrigger.Entry entry1 = new EventTrigger.Entry();
            entry1.eventID = EventTriggerType.Drag;
            entry1.callback.AddListener((data) => { ButtonSpawn(tools[index].name); });

            trigger.triggers.Add(entry1);
        }
        EventTrigger trigger_button = button_trash.AddComponent<EventTrigger>();
        // --- Pointer Enter ---
        EventTrigger.Entry entryEnter = new EventTrigger.Entry();
        entryEnter.eventID = EventTriggerType.PointerEnter;
        entryEnter.callback.AddListener((data) => { ButtonTrash(true); });
        trigger_button.triggers.Add(entryEnter);

        // --- Pointer Exit ---
        EventTrigger.Entry entryExit = new EventTrigger.Entry();
        entryExit.eventID = EventTriggerType.PointerExit;
        entryExit.callback.AddListener((data) => { ButtonTrash(false); });
        trigger_button.triggers.Add(entryExit);
    }

    // Update is called once per frame
    void Update()
    {
        //if (isSpawn && current_testing_tool == null)
        //{
        //    SpawnComponent();
        //    DragObject();
        //}

        ////if (EventSystem.current.IsPointerOverGameObject())
        ////{
        ////    if (isDragging)
        ////    {
        ////        // Jika sedang drag dan pindah ke UI, hentikan drag
        ////        StopDragging();
        ////    }
        ////    return;
        ////}

        //if (Input.GetMouseButtonDown(0))
        //{
        //    TryPickObject();
        //}

        //if (Input.GetMouseButtonUp(0))
        //{
        //    StopDragging();
        //}

        //if (isDragging && currentObject != null)
        //{
        //    DragObject();
        //}
      
        //if (!isDragging)
        //{
        //    if (isEnterTrash/* && previsHolding*/)
        //    {
        //        if (current_testing_tool != null)
        //        {
        //            Destroy(current_testing_tool);
        //        }
        //    }
        //}
        //previsHolding = isDragging;
    }
    void TryPickObject()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 100f, spawnableLayerMask))
        {
            Debug.Log("Terdeteksi komponen spawnable: " + hit.collider.name);
            currentObject = hit.collider.gameObject;
            isDragging = true;
        }
        else
        {
            Debug.Log("Tidak ada komponen spawnable di depan.");
        }
    }

    void DragObject()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, Vector3.zero);
        Vector3 newPos = ray.origin + ray.direction * jarak_kamera;

        if (plane.Raycast(ray, out float distance))
        {
            currentObject.transform.position = Vector3.Lerp(currentObject.transform.position, newPos, Time.deltaTime * 15f);
        }
    }

    void StopDragging()
    {
        isDragging = false;
        currentObject = null;
    }

    public void SpawnComponent()
    {
        Destroy(current_testing_tool);
        foreach (var item in tools)
        {
            if (item.name == name_test)
            {
                current_testing_tool = Instantiate(item, tangan_kiri.transform.position, item.transform.rotation);//mainCamera.transform.rotation);
                current_testing_tool.transform.SetParent(tangan_kiri.transform);
                current_testing_tool.transform.localPosition = Vector3.zero;
                //Debug.Log("!@#() WOI");
                //SetupToolButtons(current_testing_tool);
            }
        }
        currentObject = current_testing_tool;
        isSpawn = false;
    }
    private void SetupToolButtons(GameObject tool)
    {
        // hapus listener lama biar gak nambah-nambah
        button_connect.onClick.RemoveAllListeners();
        button_disconnect.onClick.RemoveAllListeners();

        // cek apakah tool punya komponen koneksi
        var connectable = tool.GetComponent<ITools>();
        if (connectable != null)
        {
            button_connect.onClick.AddListener(() => connectable.ConnectComp());
            button_disconnect.onClick.AddListener(() => connectable.DisconnectComp());
            Debug.Log($"🔌 Button Connect/Disconnect terhubung ke {tool.name}");
        }
        else
        {
            Debug.LogWarning($"⚠️ Tool {tool.name} tidak punya komponen IConnectable.");
        }
    }
    public void ButtonSpawn(string name)
    {
        name_test = name;
        isSpawn = true;
    }
    public void ButtonTrash(bool isEnter)
    {
        isEnterTrash = isEnter;
    }
}
