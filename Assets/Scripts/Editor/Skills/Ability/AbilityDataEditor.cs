using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using Zeke.Abilities;

[CustomEditor(typeof(AbilityData))]
public class AbilityDataEditor : Editor
{
    public override VisualElement CreateInspectorGUI()
    {
        VisualElement root = new VisualElement();

        InspectorElement.FillDefaultInspector(root, serializedObject, this);

        AbilityData ability = (AbilityData)target;
        HelpBox helpBox = new HelpBox(string.Empty, HelpBoxMessageType.Info);
        helpBox.style.marginTop = 8;

        void RefreshTokens()
        {
            string tokenPreview = GetAvailableTokensPreview(ability);
            if (string.IsNullOrEmpty(tokenPreview))
            {
                helpBox.style.display = DisplayStyle.None;
            }
            else
            {
                helpBox.style.display = DisplayStyle.Flex;
                helpBox.text = $"Available Localization Tokens:\n{tokenPreview}";
            }
        }

        RefreshTokens();

        root.TrackSerializedObjectValue(serializedObject, _ => RefreshTokens());

        root.Add(helpBox);
        return root;
    }

    private string GetAvailableTokensPreview(AbilityData ability)
    {
        if (ability.Modules == null || ability.Modules.Count == 0) return string.Empty;

        Dictionary<string, int> keyCounts = new Dictionary<string, int>();
        Dictionary<string, object> moduleTokens = new Dictionary<string, object>();

        List<string> tokens = new List<string>();

        foreach (var module in ability.Modules)
        {
            if (module == null) continue;

            moduleTokens.Clear();
            module.PopulateTokens(moduleTokens);

            string prefix = ability.GetModuleTokenPrefix(module, keyCounts);

            foreach (string field in moduleTokens.Keys)
            {
                tokens.Add($"{{{prefix}_{field}}}");
            }
        }

        return string.Join("   ", tokens);
    }
}