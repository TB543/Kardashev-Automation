using UnityEditor;
using UnityEngine;

// this class unpacks settings in the editor (takes nested attributes out to parent)
[CustomPropertyDrawer(typeof(UnpackAttribute))]
public class NoiseCoordTransformSettingsDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        // gets first and last nested element
        EditorGUI.BeginProperty(position, label, property);
        SerializedProperty child = property.Copy();
        SerializedProperty end = child.GetEndProperty();
        child.NextVisible(true);

        // draws all child elements, skipping this one
        while (!SerializedProperty.EqualContents(child, end))
        {
            float height = EditorGUI.GetPropertyHeight(child, true);
            position.height = height;
            EditorGUI.PropertyField(position, child, true);
            position.y += height + EditorGUIUtility.standardVerticalSpacing;
            if (!child.NextVisible(false))
                break;
        }
        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        // gets first and last nested element
        float height = 0;
        SerializedProperty child = property.Copy();
        SerializedProperty end = child.GetEndProperty();
        child.NextVisible(true);

        // gets the height of all children excluding this one
        while (!SerializedProperty.EqualContents(child, end))
        {
            height += EditorGUI.GetPropertyHeight(child, true);
            height += EditorGUIUtility.standardVerticalSpacing;
            if (!child.NextVisible(false))
                break;
        }
        return height;
    }
}