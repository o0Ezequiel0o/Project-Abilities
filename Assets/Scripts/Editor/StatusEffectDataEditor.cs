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
            "alwaysApply",
            "isOverrideable",
            "maxStacks",
            "statusEffectType"
        };

        private static readonly HashSet<string> TextFields = new HashSet<string>
        {
            "effectName",
            "description"
        };

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new VisualElement();
            StatusEffectData data = (StatusEffectData)target;

            HelpBox hierarchyHelpBox = new HelpBox(string.Empty, HelpBoxMessageType.Info);
            hierarchyHelpBox.style.display = DisplayStyle.None;
            hierarchyHelpBox.style.marginBottom = 6;
            root.Add(hierarchyHelpBox);

            VisualElement iconContainer = new VisualElement();
            VisualElement textFieldsContainer = new VisualElement();
            VisualElement baseFieldsContainer = new VisualElement();
            VisualElement childFieldsContainer = new VisualElement();

            void UpdateVisibility(SerializedProperty baseProp)
            {
                DisplayStyle rootDisplay = data.IsEffectDataRoot ? DisplayStyle.Flex : DisplayStyle.None;
                iconContainer.style.display = rootDisplay;
                baseFieldsContainer.style.display = rootDisplay;
                ValidateHierarchy(baseProp);
            }

            void ValidateHierarchy(SerializedProperty baseProp)
            {
                if (baseProp == null || baseProp.objectReferenceValue == null)
                {
                    hierarchyHelpBox.style.display = DisplayStyle.None;
                    return;
                }

                Object assignedObj = baseProp.objectReferenceValue;

                if (assignedObj == data)
                {
                    hierarchyHelpBox.style.display = DisplayStyle.None;
                    return;
                }

                HashSet<Object> visited = new HashSet<Object> { data };
                Object current = assignedObj;

                while (current != null)
                {
                    if (!visited.Add(current))
                    {
                        hierarchyHelpBox.messageType = HelpBoxMessageType.Error;
                        hierarchyHelpBox.text = $"Circular base dependency detected involving '{current.name}'. " +
                            $"Break the loop by setting one asset's Base Effect Data to null or itself.";
                        hierarchyHelpBox.style.display = DisplayStyle.Flex;
                        return;
                    }

                    using (SerializedObject currentSerialized = new SerializedObject(current))
                    {
                        SerializedProperty nextBaseProp = currentSerialized.FindProperty("baseEffectData");
                        Object nextObj = nextBaseProp?.objectReferenceValue;

                        if (nextObj == null || nextObj == current)
                            break;

                        current = nextObj;
                    }
                }

                using (SerializedObject baseSerializedObj = new SerializedObject(assignedObj))
                {
                    SerializedProperty parentBaseProp = baseSerializedObj.FindProperty("baseEffectData");
                    if (parentBaseProp != null &&
                        parentBaseProp.objectReferenceValue != null &&
                        parentBaseProp.objectReferenceValue != assignedObj)
                    {
                        hierarchyHelpBox.messageType = HelpBoxMessageType.Warning;
                        hierarchyHelpBox.text = $"Multi-level inheritance detected: '{assignedObj.name}' already inherits from '{parentBaseProp.objectReferenceValue.name}'." +
                            $" Only 1 level of BaseEffectData inheritance is allowed, this effect will inherit directly from '{assignedObj.name}' instead of the root.";
                        hierarchyHelpBox.style.display = DisplayStyle.Flex;
                        return;
                    }
                }

                hierarchyHelpBox.messageType = HelpBoxMessageType.Info;
                hierarchyHelpBox.text = $"Base fields are being overwritten by '{assignedObj.name}'.";
                hierarchyHelpBox.style.display = DisplayStyle.Flex;
            }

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
                    UpdateVisibility(baseDataProp);
                });
            }

            // Inspector layout order:
            // 1. Icon (hidden when inheriting)
            // 2. Effect Name & Description (always visible, right under Icon / Display header)
            // 3. Data fields: alwaysApply, isOverrideable, maxStacks, statusEffectType (hidden when inheriting)
            // 4. Child Effect Data fields
            root.Add(iconContainer);
            root.Add(textFieldsContainer);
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

                if (iterator.name == "icon")
                {
                    iconContainer.Add(field);
                }
                else if (TextFields.Contains(iterator.name))
                {
                    textFieldsContainer.Add(field);
                }
                else if (BaseFields.Contains(iterator.name))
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

            UpdateVisibility(baseDataProp);

            return root;
        }
    }
}