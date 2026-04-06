using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    public static InteractionManager Instance;

    private HashSet<string> interactedIds = new HashSet<string>();
    [SerializeField] private List<string> debugIds = new List<string>();
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool HasInteracted(string id)
    {
        return interactedIds.Contains(id);
    }

   
    public void SetInteracted(string id)
    {
        interactedIds.Add(id);

#if UNITY_EDITOR
        if (!debugIds.Contains(id))
            debugIds.Add(id);
#endif
    }
}
