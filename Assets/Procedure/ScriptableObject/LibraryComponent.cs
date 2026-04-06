using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Library", menuName = "Library Component/Component")]
public class LibraryComponent : ScriptableObject
{
    public List<ComponentInfo> component;

   
}

[System.Serializable]
public class ComponentItem
{
    public string id_comp;
    public GameObject comp;
    public int order;
}
