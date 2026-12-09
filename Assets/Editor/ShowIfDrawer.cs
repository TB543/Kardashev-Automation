using UnityEditor;
using UnityEngine;

// this class hides elements in the NoiseGenerator.PostProcessing editor based on what type of post processing is selected [ShowIf("type", NoiseGenerator.PostProcessingType.Contrast)]
[CustomPropertyDrawer(typeof(ShowIfAttribute))]
public class ShowIfDrawer : PropertyDrawer
{
    // only shows field when enum is selected
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        var showIf = (ShowIfAttribute)attribute;
        var condition = property.serializedObject.FindProperty(property.propertyPath.Substring(0, property.propertyPath.LastIndexOf('.')) + "." + showIf.condition);
        if (condition == null || condition.enumValueIndex != (int)showIf.value)
            return;
        EditorGUI.PropertyField(position, property, label, true);
    }

    // removes draw space for the item if it should be hidden
    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        var showIf = (ShowIfAttribute)attribute;
        var condition = property.serializedObject.FindProperty(property.propertyPath.Substring(0, property.propertyPath.LastIndexOf('.')) + "." + showIf.condition);
        if (condition == null || condition.enumValueIndex != (int)showIf.value)
            return 0;
        return EditorGUI.GetPropertyHeight(property, label, true);
    }
}