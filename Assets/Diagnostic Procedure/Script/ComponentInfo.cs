using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum Category
{
    Tools, Component
}
[CreateAssetMenu(menuName = "Inventory/Component")]
public class ComponentInfo : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public GameObject worldPrefab;
    public string description;
    public bool inGoodCondition;
    public Category _category;
}
