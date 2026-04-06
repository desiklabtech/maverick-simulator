using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;
    public GameObject uiItemPrefab;
    public Transform inventoryCompParent;
    public Transform inventoryToolParent;

    [Space]
    public int indexTab;
    public Button[] btnTab;//button comp and tool
    [Space]
    [HideInInspector] public List<UIItem> itemCompsInventoryList;
    public Transform inventoryParent;
    [Header("Asset Tools")]
    public LibraryComponent asset_tools;

    private void Awake()
    {
        Instance = this;
        ButtonTab(0);
        
    }
    private void Start()
    {
        //spawn komp sesuai diagnostic
        for (int i = 0; i < GetComponent<StepExecutor>().diagnostics.component_good.Length; i++)
        {
            AddItem(GetComponent<StepExecutor>().diagnostics.component_good[i]);
        }
        //spawn tool 
        for (int i = 0; i < asset_tools.component.Count; i++)
        {
            AddItem(asset_tools.component[i]);
        }
    }
    public void AddItem(ComponentInfo data)
    {
        Transform targetParent;
        if (data._category == Category.Component)
        {
            targetParent = inventoryCompParent;
        }
        else
        {
            targetParent = inventoryToolParent;
        }

        GameObject uiItem = Instantiate(uiItemPrefab, targetParent);
        uiItem.GetComponent<UIItem>().Setup(data);
        uiItem.transform.localScale = Vector3.zero;
        StartCoroutine(PopAnimation(uiItem.transform));
    }
  
    IEnumerator PopAnimation(Transform target)
    {
        float time = 0f;
        float duration = 0.25f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            // ease out back
            float scale = Mathf.Lerp(0f, 1.1f, t);
            target.localScale = Vector3.one * scale;

            yield return null;
        }

        target.localScale = Vector3.one;
    }
    public void SortChildren()
    {
        List<Transform> children = new List<Transform>();
        foreach (Transform child in inventoryCompParent)
        {
            children.Add(child);
        }

        children.Sort((a, b) =>
        {
            UIItem statusA = a.GetComponent<UIItem>();
            UIItem statusB = b.GetComponent<UIItem>();

            bool aRusak = !statusA.data.inGoodCondition;
            bool bRusak = !statusB.data.inGoodCondition;

            if (aRusak && !bRusak) return 1;
            if (!aRusak && bRusak) return -1;

            return 0;
        });

        for (int i = 0; i < children.Count; i++)
        {
            children[i].SetSiblingIndex(i);
        }
    }

    public void RecalculateItemList()
    {
        itemCompsInventoryList.Clear();
        for (int i = 0; i < inventoryCompParent.childCount; i++)
        {
            itemCompsInventoryList.Add(inventoryCompParent.GetChild(i).GetComponent<UIItem>());
        }

        SortChildren();
    }
    public void ButtonTab(int index)
    {
        indexTab = index;

        for (int i = 0; i < btnTab.Length; i++)
        {
            btnTab[i].interactable = (i != indexTab);

            inventoryCompParent.transform.parent.transform.parent.gameObject.SetActive(i != indexTab);
            inventoryToolParent.transform.parent.transform.parent.gameObject.SetActive(i == indexTab);
        }
    }
}
