using UnityEditor;
using UnityEngine;

// this class hides elements in the Noise editor based on what type of post processing is selected [ShowIf("type", NoiseGenerator.PostProcessingType.Contrast)]
[CustomPropertyDrawer(typeof(ShowIfAttribute))]
public class ShowIfDrawer : PropertyDrawer
{
    // checks if it should be invisible or not
    public bool isInvisible(SerializedProperty property)
    {
        ShowIfAttribute showIf = (ShowIfAttribute)attribute;
        var condition = property.serializedObject.FindProperty(property.propertyPath.Substring(0, property.propertyPath.LastIndexOf('.')) + "." + showIf.Condition);
        return condition == null || condition.enumValueIndex != (int)showIf.Value;
    }

    // only shows field when enum is selected
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (!isInvisible(property)) EditorGUI.PropertyField(position, property, label, true);
    }

    // removes draw space for the item if it should be hidden
    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return isInvisible(property) ? 0 : EditorGUI.GetPropertyHeight(property, label, true);
    }
}
