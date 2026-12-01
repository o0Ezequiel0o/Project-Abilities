using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using UnityEngine;

namespace Zeke.Stats
{
    public abstract class StackStatDrawerBase : PropertyDrawer
    {
        protected abstract string GetFormulaText(float start, float increase, float coefficient);
        protected abstract float Evaluate(float start, float increase, float coefficient, int stacks);

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            Foldout foldout = new Foldout
            {
                text = property.displayName,
                value = property.isExpanded
            };

            VisualElement contentContainer = foldout.contentContainer;
            contentContainer.style.borderTopWidth = 1;
            contentContainer.style.borderBottomWidth = 1;
            contentContainer.style.borderLeftWidth = 1;
            contentContainer.style.borderRightWidth = 1;
            contentContainer.style.borderTopColor = new Color(0.2f, 0.2f, 0.2f);
            contentContainer.style.borderBottomColor = new Color(0.2f, 0.2f, 0.2f);
            contentContainer.style.borderLeftColor = new Color(0.2f, 0.2f, 0.2f);
            contentContainer.style.borderRightColor = new Color(0.2f, 0.2f, 0.2f);
            contentContainer.style.borderTopLeftRadius = 4;
            contentContainer.style.borderTopRightRadius = 4;
            contentContainer.style.borderBottomLeftRadius = 4;
            contentContainer.style.borderBottomRightRadius = 4;
            contentContainer.style.paddingTop = 6;
            contentContainer.style.paddingBottom = 6;
            contentContainer.style.paddingLeft = 8;
            contentContainer.style.paddingRight = 8;
            contentContainer.style.marginTop = 2;
            contentContainer.style.marginBottom = 4;
            contentContainer.style.backgroundColor = new Color(0.18f, 0.18f, 0.18f, 0.5f);

            foldout.RegisterValueChangedCallback(evt => property.isExpanded = evt.newValue);

            SerializedProperty startProp = property.FindPropertyRelative("startValue");
            SerializedProperty increaseProp = property.FindPropertyRelative("increase");
            SerializedProperty coefficientProp = property.FindPropertyRelative("coefficient");

            PropertyField startField = new PropertyField(startProp, "Start Value");
            PropertyField increaseField = new PropertyField(increaseProp, "Increase");
            PropertyField coefficientField = new PropertyField(coefficientProp, "Coefficient");

            VisualElement formulaBox = new VisualElement();
            formulaBox.style.marginTop = 6;
            formulaBox.style.paddingTop = 4;
            formulaBox.style.paddingBottom = 4;
            formulaBox.style.paddingLeft = 6;
            formulaBox.style.paddingRight = 6;
            formulaBox.style.backgroundColor = new Color(0.12f, 0.12f, 0.12f, 0.8f);
            formulaBox.style.borderTopLeftRadius = 3;
            formulaBox.style.borderTopRightRadius = 3;
            formulaBox.style.borderBottomLeftRadius = 3;
            formulaBox.style.borderBottomRightRadius = 3;

            Label formulaLabel = new Label();
            formulaLabel.style.unityFontStyleAndWeight = FontStyle.Italic;
            formulaLabel.style.marginBottom = 4;
            formulaBox.Add(formulaLabel);

            IntegerField previewStacksField = new IntegerField("Preview Stacks")
            {
                value = 0
            };

            Label previewResultLabel = new Label();
            previewResultLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            previewResultLabel.style.marginTop = 2;

            formulaBox.Add(previewStacksField);
            formulaBox.Add(previewResultLabel);

            void RefreshFormula()
            {
                float s = startProp.floatValue;
                float inc = increaseProp.floatValue;
                float coeff = coefficientProp.floatValue;
                int stacks = Mathf.Max(0, previewStacksField.value);

                if (previewStacksField.value < 0)
                {
                    previewStacksField.SetValueWithoutNotify(0);
                }

                float result = Evaluate(s, inc, coeff, stacks);

                formulaLabel.text = $"Formula: {GetFormulaText(s, inc, coeff)}";
                previewResultLabel.text = $"Result ({stacks} stacks): {result:0.##}";
            }

            RefreshFormula();
            startField.RegisterValueChangeCallback(_ => RefreshFormula());
            increaseField.RegisterValueChangeCallback(_ => RefreshFormula());
            coefficientField.RegisterValueChangeCallback(_ => RefreshFormula());
            previewStacksField.RegisterValueChangedCallback(_ => RefreshFormula());

            foldout.Add(startField);
            foldout.Add(increaseField);
            foldout.Add(coefficientField);
            foldout.Add(formulaBox);

            return foldout;
        }
    }
}