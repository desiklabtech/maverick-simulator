using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(LetterBoxer))]
public class LetterBoxerEditor : Editor
{
    SerializedProperty matteColorProp;
    SerializedProperty referenceModeProp;
    SerializedProperty xProp;
    SerializedProperty yProp;
    SerializedProperty widthProp;
    SerializedProperty heightProp;
    SerializedProperty onAwakeProp;
    SerializedProperty onUpdateProp;

    SerializedProperty Use_Rect_Cam_;
    SerializedProperty Rect_Ori_;
    void OnEnable()
    {
        matteColorProp = serializedObject.FindProperty("matteColor");
        referenceModeProp = serializedObject.FindProperty("referenceMode");
        xProp = serializedObject.FindProperty("x_");
        yProp = serializedObject.FindProperty("y_");
        widthProp = serializedObject.FindProperty("width");
        heightProp = serializedObject.FindProperty("height");
        onAwakeProp = serializedObject.FindProperty("onAwake");
        onUpdateProp = serializedObject.FindProperty("onUpdate");

        Use_Rect_Cam_ = serializedObject.FindProperty("Use_Rect_Cam");
        Rect_Ori_ = serializedObject.FindProperty("Rect_Ori");
    }

    override public void OnInspectorGUI()
    {
        serializedObject.Update();
        EditorGUILayout.PropertyField(matteColorProp, new GUIContent("Matte Color", "The color to use for the matte bars"));
        EditorGUILayout.PropertyField(referenceModeProp, new GUIContent("Reference Mode", "Toggles whether you want to use an aspect ratio or a resolution to calculate the letterboxing"));

        LetterBoxer.ReferenceMode currentReferenceMode = (LetterBoxer.ReferenceMode)referenceModeProp.enumValueIndex;

        if (currentReferenceMode == LetterBoxer.ReferenceMode.DesignedAspectRatio)
        {
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(xProp, new GUIContent("x_", "The X portion of the aspect ratio"));
            EditorGUILayout.PropertyField(yProp, new GUIContent("y_", "The Y portion of the aspect ratio"));
            EditorGUI.indentLevel--;
        }
        else
        {
            EditorGUI.indentLevel++;
            EditorGUILayout.PropertyField(widthProp, new GUIContent("Width", "The width in pixels"));
            EditorGUILayout.PropertyField(heightProp, new GUIContent("Height", "The height in pixels"));
            EditorGUI.indentLevel--;
        }

        EditorGUILayout.PrefixLabel("Calculate");
        EditorGUI.indentLevel++;
        EditorGUILayout.PropertyField(onAwakeProp, new GUIContent("On Awake", "Calculate the letterboxing during OnAwake()"));
        EditorGUILayout.PropertyField(onUpdateProp, new GUIContent("On Update", "Calculate the letterboxing during OnUpdate()"));
        EditorGUI.indentLevel--;

        EditorGUILayout.PropertyField(Use_Rect_Cam_, new GUIContent("Use_Rect_Cam", ""));
        EditorGUILayout.PropertyField(Rect_Ori_, new GUIContent("Rect_Ori", ""));

        serializedObject.ApplyModifiedProperties();
    }
}

