using UnityEditor;
using UnityEngine;


/// <summary>
/// 
/// </summary>
[CustomEditor(typeof(Focusable))]
public class Editor_Focusable : Editor
{
    private SerializedProperty p_overrideRange;
    private SerializedProperty p_range;
    private SerializedProperty p_onFocusEnter;
    private SerializedProperty p_onFocusExit;

    private void OnEnable()
    {
        p_overrideRange = serializedObject.FindProperty("overrideRange");
        p_range = serializedObject.FindProperty("range");
        p_onFocusEnter = serializedObject.FindProperty("onFocusEnter");
        p_onFocusExit = serializedObject.FindProperty("onFocusExit");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        Rect rangeRect = EditorGUILayout.GetControlRect();
        GUIContent label = new("Range", "Override range");
        Rect controlRect = EditorGUI.PrefixLabel(rangeRect, label);

        float toggleWidth = EditorGUIUtility.singleLineHeight;
        Rect toggleRect = new(controlRect.x, controlRect.y, toggleWidth, controlRect.height);
        Rect floatRect = new(
            controlRect.x + toggleWidth + 2, 
            controlRect.y, 
            controlRect.width - toggleWidth - 2, 
            controlRect.height
        );

        EditorGUI.PropertyField(toggleRect, p_overrideRange, GUIContent.none);

        bool wasEnabled = GUI.enabled;
        GUI.enabled = p_overrideRange.boolValue;
        EditorGUI.PropertyField(floatRect, p_range, GUIContent.none);
        GUI.enabled = wasEnabled;

        EditorGUILayout.PropertyField(p_onFocusEnter);
        EditorGUILayout.PropertyField(p_onFocusExit);

        serializedObject.ApplyModifiedProperties();
    }
}
