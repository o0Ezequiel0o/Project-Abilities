using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Zeke.Items.Animations.Editor
{
    [CustomPropertyDrawer(typeof(ItemRevealProfile))]
    public class ItemRevealProfileDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            string stateKey = $"ItemRevealProfileDrawer.{property.serializedObject.targetObject.GetEntityId()}.{property.propertyPath}";
            bool isOpen = SessionState.GetBool(stateKey, property.isExpanded);

            Foldout foldout = new Foldout
            {
                text = property.displayName,
                value = isOpen
            };

            foldout.RegisterValueChangedCallback(evt =>
            {
                if (evt.target != foldout) return;

                SessionState.SetBool(stateKey, evt.newValue);
                property.isExpanded = evt.newValue;
            });

            SerializedProperty anticipationProp = property.FindPropertyRelative("AnticipationDuration");
            SerializedProperty shakeProp = property.FindPropertyRelative("ShakeStrength");
            SerializedProperty flipHalfProp = property.FindPropertyRelative("FlipHalfDuration");
            SerializedProperty edgeHoldProp = property.FindPropertyRelative("EdgeHoldDuration");

            SerializedProperty landScaleProp = property.FindPropertyRelative("LandScale");
            SerializedProperty flashPeakProp = property.FindPropertyRelative("FlashPeakAlpha");

            SerializedProperty useColorSurgeProp = property.FindPropertyRelative("UseColorSurge");
            SerializedProperty useTeaseRarityProp = property.FindPropertyRelative("UseTeaseRarity");
            SerializedProperty teaseRarityProp = property.FindPropertyRelative("TeaseRarity");
            SerializedProperty extraSpinProp = property.FindPropertyRelative("ExtraSpin");
            SerializedProperty postSwapTiltZProp = property.FindPropertyRelative("PostSwapTiltZ");
            SerializedProperty useIdleSwayProp = property.FindPropertyRelative("UseIdleSway");
            SerializedProperty idleSwayAngleProp = property.FindPropertyRelative("IdleSwayAngle");

            SerializedProperty overlayEffectsProp = property.FindPropertyRelative("OverlayEffects");

            PropertyField useTeaseField = CreateIndentedField(useTeaseRarityProp, 14f);
            PropertyField teaseRarityField = CreateIndentedField(teaseRarityProp, 28f);
            PropertyField idleSwayAngleField = CreateIndentedField(idleSwayAngleProp, 14f);

            foldout.Add(new PropertyField(anticipationProp));
            foldout.Add(new PropertyField(shakeProp));
            foldout.Add(new PropertyField(flipHalfProp));
            foldout.Add(new PropertyField(edgeHoldProp));

            foldout.Add(new PropertyField(landScaleProp));
            foldout.Add(new PropertyField(flashPeakProp));

            foldout.Add(new PropertyField(useColorSurgeProp));
            foldout.Add(useTeaseField);
            foldout.Add(teaseRarityField);
            foldout.Add(new PropertyField(extraSpinProp));
            foldout.Add(new PropertyField(postSwapTiltZProp));
            foldout.Add(new PropertyField(useIdleSwayProp));
            foldout.Add(idleSwayAngleField);

            foldout.Add(new PropertyField(overlayEffectsProp));

            void RefreshVisibility()
            {
                bool surgeEnabled = useColorSurgeProp.boolValue;
                SetVisible(useTeaseField, surgeEnabled);
                SetVisible(teaseRarityField, surgeEnabled && useTeaseRarityProp.boolValue);
                SetVisible(idleSwayAngleField, useIdleSwayProp.boolValue);
            }

            RefreshVisibility();
            foldout.TrackPropertyValue(useColorSurgeProp, _ => RefreshVisibility());
            foldout.TrackPropertyValue(useTeaseRarityProp, _ => RefreshVisibility());
            foldout.TrackPropertyValue(useIdleSwayProp, _ => RefreshVisibility());

            return foldout;
        }

        private static PropertyField CreateIndentedField(SerializedProperty prop, float leftMargin)
        {
            PropertyField field = new PropertyField(prop);
            field.style.marginLeft = leftMargin;
            return field;
        }

        private static void SetVisible(VisualElement element, bool visible)
        {
            element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}