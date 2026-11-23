using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(ShowIfAttribute))]
public class ShowIfDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        var attr = (ShowIfAttribute)attribute;
        if (ShouldShow(property, attr))
        {
            EditorGUI.PropertyField(position, property, label, true);
        }
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        var attr = (ShowIfAttribute)attribute;
        if (ShouldShow(property, attr))
        {
            return EditorGUI.GetPropertyHeight(property, label, true);
        }

        return -EditorGUIUtility.standardVerticalSpacing;
    }

    private bool ShouldShow(SerializedProperty property, ShowIfAttribute attr)
    {
        SerializedProperty conditionProp = property.serializedObject.FindProperty(attr.ConditionFieldName);
        if (conditionProp == null) return true;

        return conditionProp.propertyType switch
        {
            SerializedPropertyType.Boolean => conditionProp.boolValue == attr.ExpectedBoolValue,
            SerializedPropertyType.Enum => conditionProp.enumValueIndex == attr.ExpectedIntValue,
            SerializedPropertyType.Integer => conditionProp.intValue == attr.ExpectedIntValue,
            _ => true
        };
    }
}