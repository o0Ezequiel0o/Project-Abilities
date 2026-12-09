using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using Zeke.Abilities;
using Zeke.Localization;

[CustomEditor(typeof(AbilityData))]
public class AbilityDataEditor : Editor
{
    public override VisualElement CreateInspectorGUI()
    {
        VisualElement root = new VisualElement();
        InspectorElement.FillDefaultInspector(root, serializedObject, this);

        if (target is ITokenProvider provider)
        {
            TokenPreviewElement tokenPreview = new TokenPreviewElement(provider);
            root.TrackSerializedObjectValue(serializedObject, _ => tokenPreview.Refresh());
            root.Add(tokenPreview);
        }

        return root;
    }
}