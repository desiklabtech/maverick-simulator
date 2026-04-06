using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ComponentType : MonoBehaviour
{
    public enum TypeInteraction
    {
        Hold,
        Click
    }

    public TypeInteraction type_;
    void OnValidate()
    {
        gameObject.layer = LayerMask.NameToLayer("InteractiveObject");
    }

}
