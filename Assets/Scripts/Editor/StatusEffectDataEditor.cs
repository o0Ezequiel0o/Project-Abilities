using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Zeke.StatusEffects
{
    [CustomEditor(typeof(StatusEffectData), true)]
    public class StatusEffectDataEditor : Editor
    {
        private static readonly HashSet<string> BaseFields = new HashSet<string>
        {
            "icon",
            "alwaysApply",
            "isOverrideable",
            "maxStacks",
            "statusEffectType"
        };

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new VisualElement();
            StatusEffectData data = (StatusEffectData)target;

            VisualElement baseFieldsContainer = new VisualElement();
            VisualElement childFieldsContainer = new VisualElement();

            SerializedProperty scriptProp = serializedObject.FindProperty("m_Script");
            if (scriptProp != null)
            {
                PropertyField scriptField = new PropertyField(scriptProp);
                scriptField.SetEnabled(false);
                root.Add(scriptField);
            }

            SerializedProperty baseDataProp = serializedObject.FindProperty("baseEffectData");
            if (baseDataProp != null)
            {
                PropertyField baseDataField = new PropertyField(baseDataProp);
                root.Add(baseDataField);

                baseDataField.RegisterValueChangeCallback(_ =>
                {
                    serializedObject.Update();
                    baseFieldsContainer.style.display = data.IsEffectDataRoot
                        ? DisplayStyle.Flex
                        : DisplayStyle.None;
                });
            }

            root.Add(baseFieldsContainer);

            Label childHeader = new Label("Effect Data");
            childHeader.style.unityFontStyleAndWeight = FontStyle.Bold;
            childHeader.style.marginTop = 10;
            childHeader.style.marginBottom = 2;
            childHeader.style.marginLeft = 3;
            childHeader.style.fontSize = 15f;
            childFieldsContainer.Add(childHeader);
            root.Add(childFieldsContainer);

            SerializedProperty iterator = serializedObject.GetIterator();
            bool enterChildren = true;

            while (iterator.NextVisible(enterChildren))
            {
                enterChildren = false;

                if (iterator.name == "m_Script" || iterator.name == "baseEffectData")
                    continue;

                PropertyField field = new PropertyField(iterator);

                if (BaseFields.Contains(iterator.name))
                {
                    baseFieldsContainer.Add(field);
                }
                else
                {
                    childFieldsContainer.Add(field);
                }
            }

            childFieldsContainer.style.display = childFieldsContainer.childCount > 1
                ? DisplayStyle.Flex
                : DisplayStyle.None;

            baseFieldsContainer.style.display = data.IsEffectDataRoot
                ? DisplayStyle.Flex
                : DisplayStyle.None;

            return root;
        }
    }
}