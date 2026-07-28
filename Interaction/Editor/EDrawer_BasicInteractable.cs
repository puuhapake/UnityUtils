using UnityEngine;
using UnityEditor;


/// <summary>
/// 
/// </summary>
[CustomEditor(typeof(BasicInteractable))]
public class EDrawer_BasicInteractable : Editor
{
    private SerializedProperty p_canInteract;
    private SerializedProperty p_action;
    private SerializedProperty p_prompt;
    private SerializedProperty p_overrideRange;
    private SerializedProperty p_range;
    private SerializedProperty p_isContinuous;
    private SerializedProperty p_onInteract;

    private void OnEnable()
    {
        p_canInteract = serializedObject.FindProperty("canInteract");
        p_action = serializedObject.FindProperty("action");
        p_prompt = serializedObject.FindProperty("prompt");
        p_overrideRange = serializedObject.FindProperty("overrideRange");
        p_range = serializedObject.FindProperty("range");
        p_isContinuous = serializedObject.FindProperty("isContinuous");
        p_onInteract = serializedObject.FindProperty("onInteract");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(p_canInteract);
        EditorGUILayout.PropertyField(p_action);
        EditorGUILayout.PropertyField(p_prompt);

        Rect range = EditorGUILayout.GetControlRect();
        GUIContent label = new("Range", "Override default interaction distance.");
        Rect controlRect = EditorGUI.PrefixLabel(range, label);

        float toggleWidth = EditorGUIUtility.singleLineHeight;
        Rect toggleRect = new(controlRect.x, controlRect.y, toggleWidth, controlRect.height);
        Rect floatRect = new Rect(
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

        EditorGUILayout.PropertyField(p_isContinuous);
        EditorGUILayout.PropertyField(p_onInteract);

        serializedObject.ApplyModifiedProperties();
    }
}
