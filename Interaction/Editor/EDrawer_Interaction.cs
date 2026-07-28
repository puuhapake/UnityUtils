using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(Interaction))]
public class EDrawer_Interaction : PropertyDrawer
{
    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        if (!property.isExpanded)
        {
            return EditorGUIUtility.singleLineHeight;
        }

        float height = EditorGUIUtility.singleLineHeight;
        height += EditorGUIUtility.standardVerticalSpacing;

        height += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
        height += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
        height += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
        height += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
        height += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;

        SerializedProperty eventsProp = property.FindPropertyRelative("events");
        height += EditorGUI.GetPropertyHeight(eventsProp, true);
        height += EditorGUIUtility.standardVerticalSpacing;

        height += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;

        return height;
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        string path = property.propertyPath;
        int index = -1;

        try
        {
            int start = path.LastIndexOf('[') + 1;
            int end = path.LastIndexOf(']');
            if (start > 0 && end > start)
            {
                index = int.Parse(path[start..end]);
            }
        }
        catch { }

        SerializedProperty actionProp = property.FindPropertyRelative("action");
        string actionName = "Unassigned";

        if (actionProp.objectReferenceValue != null)
        {
            var actionRef = actionProp.objectReferenceValue as UnityEngine.InputSystem.InputActionReference;
            if (actionRef != null && actionRef.action != null)
            {
                actionName = actionRef.action.name;
            }
        }

        string displayName = $"{actionName}";

        Rect foldoutRect = new(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
        property.isExpanded = EditorGUI.Foldout(foldoutRect, property.isExpanded, new GUIContent(displayName), true);

        if (property.isExpanded)
        {
            EditorGUI.indentLevel++;
            float y = position.y + EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
            float x = position.x;
            float width = position.width;

            EditorGUI.PropertyField(new Rect(x, y, width, EditorGUIUtility.singleLineHeight), actionProp);
            y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;

            SerializedProperty overrideProp = property.FindPropertyRelative("overrideRange");
            SerializedProperty rangeProp = property.FindPropertyRelative("range");

            Rect rangeRect = new(x, y, width, EditorGUIUtility.singleLineHeight);
            GUIContent rangeLabel = new("Range", "Override the default interaction distance.");
            Rect controlRect = EditorGUI.PrefixLabel(rangeRect, rangeLabel);

            float toggleWidth = EditorGUIUtility.singleLineHeight;
            Rect toggleRect = new(controlRect.x, controlRect.y, toggleWidth, controlRect.height);
            Rect floatRect = new(controlRect.x + toggleWidth + 2, controlRect.y,
                                      controlRect.width - toggleWidth - 2, controlRect.height);

            EditorGUI.PropertyField(toggleRect, overrideProp, GUIContent.none);
            bool wasEnabled = GUI.enabled;
            GUI.enabled = overrideProp.boolValue;
            EditorGUI.PropertyField(floatRect, rangeProp, GUIContent.none);
            GUI.enabled = wasEnabled;

            y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;

            SerializedProperty promptProp = property.FindPropertyRelative("prompt");
            EditorGUI.PropertyField(new Rect(x, y, width, EditorGUIUtility.singleLineHeight), promptProp);
            y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;

            SerializedProperty continuousProp = property.FindPropertyRelative("isContinuous");
            EditorGUI.PropertyField(new Rect(x, y, width, EditorGUIUtility.singleLineHeight), continuousProp);
            y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;

            SerializedProperty canInteractProp = property.FindPropertyRelative("canInteract");
            EditorGUI.PropertyField(new Rect(x, y, width, EditorGUIUtility.singleLineHeight), canInteractProp);
            y += EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;

            SerializedProperty eventsProp = property.FindPropertyRelative("events");
            float eventsHeight = EditorGUI.GetPropertyHeight(eventsProp, true);
            Rect eventsRect = new(x, y, width, eventsHeight);
            EditorGUI.PropertyField(eventsRect, eventsProp, true);
            y += eventsHeight + EditorGUIUtility.standardVerticalSpacing;

      
            EditorGUI.indentLevel--;
        }

        EditorGUI.EndProperty();
    }
}