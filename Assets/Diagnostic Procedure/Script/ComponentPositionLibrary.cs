using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct ComponentsLibrary
{
    public string[] objNames;
    [Header("Position on Toolbox")]
    public Vector3 defPos;
    public Vector3 defRoteuler;
    [HideInInspector] public Quaternion defRot;

    [Header("Position on Hand")]
    public Vector3 defPosHand;
    //public Quaternion defRotHand;
}

public class ComponentPositionLibrary : MonoBehaviour
{
    public static Vector3 currentCompPosition;
    public static Quaternion currentCompRotation;
    public static Vector3 currentCompPositionHand;


    public ComponentsLibrary[] compsDefault;

    public void ComponentIdentifier(string compName)
    {
        for (int i = 0; i < compsDefault.Length; i++)
        {
            string[] names = compsDefault[i].objNames;

            for (int j = 0; j < names.Length; j++)
            {
                if (names[j] == compName.Replace("(Clone)", "").Trim())
                {
                    compsDefault[i].defRot = Quaternion.Euler(compsDefault[i].defRoteuler);

                    currentCompPosition = compsDefault[i].defPos;
                    currentCompRotation = compsDefault[i].defRot;

                    currentCompPositionHand = compsDefault[i].defPosHand;
                }
            }
        }
    }
}
