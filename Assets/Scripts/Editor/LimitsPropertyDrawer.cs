using UnityEngine.UIElements;
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

[CustomPropertyDrawer(typeof(Limits))]
public class LimitsPropertyDrawer : PropertyDrawer
{
    public override VisualElement CreatePropertyGUI(SerializedProperty property)
    {
        SerializedObject serializedObject = property.serializedObject;
        string propertyPath = property.propertyPath;

        SerializedProperty min = property.FindPropertyRelative("min");
        SerializedProperty max = property.FindPropertyRelative("max");

        Vector2Field field = new Vector2Field(property.displayName)
        {
            value = new Vector2(min.floatValue, max.floatValue)
        };

        field.AddToClassList(BaseField<Vector2>.alignedFieldUssClassName);

        List<FloatField> floatFields = field.Query<FloatField>().ToList();

        if (floatFields.Count >= 2)
        {
            floatFields[0].label = "Min";
            floatFields[1].label = "Max";
        }

        foreach (FloatField subField in floatFields)
        {
            subField.labelElement.style.minWidth = 30;
            subField.labelElement.style.marginRight = 2;
        }

        field.RegisterValueChangedCallback(evt =>
        {
            SerializedProperty currentProperty = serializedObject.FindProperty(propertyPath);

            if (currentProperty == null)
                return;

            currentProperty
                .FindPropertyRelative("min")
                .floatValue = evt.newValue.x;

            currentProperty
                .FindPropertyRelative("max")
                .floatValue = evt.newValue.y;

            serializedObject.ApplyModifiedProperties();
        });

        return field;
    }
}