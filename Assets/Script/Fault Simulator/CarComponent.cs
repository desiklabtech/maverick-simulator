using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CarComponentModel
{
    public string componentName;

    public GameObject componentPrefab;
    public Vector3 position;
    public Vector3 rotation = Vector3.zero;
    public Vector3 scale = Vector3.one;
}
