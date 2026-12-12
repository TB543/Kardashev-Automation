using UnityEditor;
using UnityEngine;

// this class shows the sum of values in an array with the property [ShowSum(<struct field to sum>, <label name>)]
[CustomPropertyDrawer(typeof(ShowSumAttribute))]
public class ShowSumDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        ShowSumAttribute showSum = (ShowSumAttribute)attribute;
        EditorGUI.BeginProperty(position, label, property);

        // Calculate sum
        float sum = 0f;
        for (int i = 0; i < property.arraySize; i++)
        {
            SerializedProperty element = property.GetArrayElementAtIndex(i);
            SerializedProperty field = element.FindPropertyRelative(showSum.Value);
            sum += field.floatValue;
        }

        // Draw
        Rect sumRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
        EditorGUI.LabelField(sumRect, showSum.Label, sum.ToString("F2"));
        Rect arrayRect = new Rect(position.x, sumRect.yMax + 2, position.width, EditorGUI.GetPropertyHeight(property, label, true));
        EditorGUI.PropertyField(arrayRect, property, new GUIContent(property.displayName), true);
        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return EditorGUI.GetPropertyHeight(property, label, true) + EditorGUIUtility.singleLineHeight + 2;
    }
}
