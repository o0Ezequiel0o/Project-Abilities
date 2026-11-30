using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Zeke.Stats
{
    [CustomPropertyDrawer(typeof(Stat))]
    public class StatPropertyDrawer : PropertyDrawer
    {
        private const float ExpandedBottomSpacing = 3f;

        private static readonly Color HeaderBackgroundColor = new Color(0.2f, 0.2f, 0.2f, 1f);
        private static readonly Color ContentBackgroundColor = new Color(0.25f, 0.25f, 0.25f, 1f);
        private static readonly Color BoxBorderColor = new Color(0.10f, 0.10f, 0.10f, 0.9f);

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            Foldout foldout = new Foldout
            {
                text = property.displayName,
                value = property.isExpanded
            };

            // 1. Full-width box on the Foldout header row
            Toggle headerToggle = foldout.Q<Toggle>();
            if (headerToggle != null)
            {
                headerToggle.style.width = Length.Percent(100);
                headerToggle.style.marginLeft = 0;
                headerToggle.style.marginRight = 0;
                headerToggle.style.paddingLeft = 4;
                headerToggle.style.paddingRight = 6;
                headerToggle.style.paddingTop = 2;
                headerToggle.style.paddingBottom = 2;
                headerToggle.style.backgroundColor = HeaderBackgroundColor;
                SetBorder(headerToggle.style, BoxBorderColor, 1f, 3f);
            }

            // 2. Slightly darker box around all Foldout content
            VisualElement contentContainer = foldout.Q<VisualElement>("unity-content");
            if (contentContainer != null)
            {
                contentContainer.style.marginLeft = 0;
                contentContainer.style.marginRight = 0;
                contentContainer.style.marginBottom = foldout.value ? ExpandedBottomSpacing : 0f;
                contentContainer.style.paddingLeft = 6;
                contentContainer.style.paddingRight = 6;
                contentContainer.style.paddingTop = 4;
                contentContainer.style.paddingBottom = 4;
                contentContainer.style.backgroundColor = ContentBackgroundColor;
                SetBorder(contentContainer.style, BoxBorderColor, 1f, 3f);
            }

            foldout.RegisterValueChangedCallback(evt =>
            {
                property.isExpanded = evt.newValue;
                if (contentContainer != null)
                {
                    contentContainer.style.marginBottom = evt.newValue ? ExpandedBottomSpacing : 0f;
                }
            });

            SerializedProperty baseValueProp = property.FindPropertyRelative("baseValue");
            SerializedProperty increaseProp = property.FindPropertyRelative("increase");
            SerializedProperty limitsProp = property.FindPropertyRelative("valueLimits");

            // Base
            FloatField baseField = new FloatField("Base")
            {
                value = baseValueProp.floatValue
            };
            baseField.AddToClassList(BaseField<float>.alignedFieldUssClassName);
            baseField.BindProperty(baseValueProp);
            foldout.Add(baseField);

            // Increase
            FloatField increaseField = new FloatField("Increase")
            {
                value = increaseProp.floatValue
            };
            increaseField.AddToClassList(BaseField<float>.alignedFieldUssClassName);
            increaseField.BindProperty(increaseProp);
            foldout.Add(increaseField);

            // Value Limits via default / registered PropertyDrawer
            PropertyField limitsField = new PropertyField(limitsProp);
            limitsField.Bind(property.serializedObject);
            foldout.Add(limitsField);

            return foldout;
        }

        private static void SetBorder(IStyle style, Color color, float width, float radius)
        {
            style.borderTopWidth = width;
            style.borderBottomWidth = width;
            style.borderLeftWidth = width;
            style.borderRightWidth = width;

            style.borderTopColor = color;
            style.borderBottomColor = color;
            style.borderLeftColor = color;
            style.borderRightColor = color;

            style.borderTopLeftRadius = radius;
            style.borderTopRightRadius = radius;
            style.borderBottomLeftRadius = radius;
            style.borderBottomRightRadius = radius;
        }
    }
}