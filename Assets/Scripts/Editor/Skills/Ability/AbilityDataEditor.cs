using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Zeke.Abilities;

[CustomEditor(typeof(AbilityData))]
public class AbilityDataEditor : Editor
{
    private readonly struct TokenEntry
    {
        public readonly string Token;
        public readonly string Value;
        public readonly string Type;

        public TokenEntry(string token, string value, string type)
        {
            Token = token;
            Value = value;
            Type = type;
        }
    }

    public override VisualElement CreateInspectorGUI()
    {
        VisualElement root = new VisualElement();

        InspectorElement.FillDefaultInspector(root, serializedObject, this);

        AbilityData ability = (AbilityData)target;

        Foldout foldout = new Foldout
        {
            text = "Localization Tokens",
            value = true
        };
        foldout.style.marginTop = 10;

        VisualElement container = new VisualElement();
        container.style.marginTop = 4;
        container.style.borderTopWidth = 1;
        container.style.borderBottomWidth = 1;
        container.style.borderLeftWidth = 1;
        container.style.borderRightWidth = 1;
        Color borderColor = new Color(0.16f, 0.16f, 0.16f, 1f);
        container.style.borderTopColor = borderColor;
        container.style.borderBottomColor = borderColor;
        container.style.borderLeftColor = borderColor;
        container.style.borderRightColor = borderColor;
        container.style.borderTopLeftRadius = 4;
        container.style.borderTopRightRadius = 4;
        container.style.borderBottomLeftRadius = 4;
        container.style.borderBottomRightRadius = 4;
        container.style.backgroundColor = new Color(0.22f, 0.22f, 0.22f, 0.45f);

        VisualElement header = new VisualElement();
        header.style.flexDirection = FlexDirection.Row;
        header.style.justifyContent = Justify.SpaceBetween;
        header.style.paddingLeft = 8;
        header.style.paddingRight = 8;
        header.style.paddingTop = 5;
        header.style.paddingBottom = 5;
        header.style.backgroundColor = new Color(0.15f, 0.15f, 0.15f, 0.6f);
        header.style.borderBottomWidth = 1;
        header.style.borderBottomColor = borderColor;

        Label tokenHeader = new Label("Token");
        tokenHeader.style.unityFontStyleAndWeight = FontStyle.Bold;
        tokenHeader.style.width = Length.Percent(45);

        Label valueHeader = new Label("Value");
        valueHeader.style.unityFontStyleAndWeight = FontStyle.Bold;
        valueHeader.style.width = Length.Percent(22);

        Label typeHeader = new Label("Type");
        typeHeader.style.unityFontStyleAndWeight = FontStyle.Bold;
        typeHeader.style.width = Length.Percent(20);

        Label actionHeader = new Label(string.Empty);
        actionHeader.style.width = Length.Percent(13);

        header.Add(tokenHeader);
        header.Add(valueHeader);
        header.Add(typeHeader);
        header.Add(actionHeader);
        container.Add(header);

        ScrollView scrollView = new ScrollView(ScrollViewMode.Vertical);
        scrollView.style.maxHeight = 200;
        container.Add(scrollView);

        foldout.Add(container);

        List<TokenEntry> entries = new List<TokenEntry>();

        void RefreshTokens()
        {
            entries.Clear();
            CollectAvailableTokens(ability, entries);

            if (entries.Count == 0)
            {
                foldout.style.display = DisplayStyle.None;
                return;
            }

            foldout.style.display = DisplayStyle.Flex;
            foldout.text = $"Localization Tokens ({entries.Count})";
            scrollView.Clear();

            for (int i = 0; i < entries.Count; i++)
            {
                TokenEntry entry = entries[i];

                VisualElement row = new VisualElement();
                row.style.flexDirection = FlexDirection.Row;
                row.style.alignItems = Align.Center;
                row.style.paddingLeft = 8;
                row.style.paddingRight = 8;
                row.style.paddingTop = 3;
                row.style.paddingBottom = 3;

                if (i % 2 == 1)
                {
                    row.style.backgroundColor = new Color(1f, 1f, 1f, 0.03f);
                }

                Label tokenLabel = new Label(entry.Token);
                tokenLabel.style.width = Length.Percent(45);
                tokenLabel.style.overflow = Overflow.Hidden;
                tokenLabel.style.textOverflow = TextOverflow.Ellipsis;
                tokenLabel.selection.isSelectable = true;
                tokenLabel.tooltip = entry.Token;

                Label valueLabel = new Label(entry.Value);
                valueLabel.style.width = Length.Percent(22);
                valueLabel.style.overflow = Overflow.Hidden;
                valueLabel.style.textOverflow = TextOverflow.Ellipsis;
                valueLabel.style.color = new Color(0.75f, 0.85f, 1f, 1f);
                valueLabel.selection.isSelectable = true;
                valueLabel.tooltip = entry.Value;

                Label typeLabel = new Label(entry.Type);
                typeLabel.style.width = Length.Percent(20);
                typeLabel.style.overflow = Overflow.Hidden;
                typeLabel.style.textOverflow = TextOverflow.Ellipsis;
                typeLabel.style.color = new Color(0.65f, 0.65f, 0.65f, 1f);
                typeLabel.selection.isSelectable = true;
                typeLabel.tooltip = entry.Type;

                Button copyButton = new Button();
                copyButton.text = "Copy";
                copyButton.style.width = Length.Percent(13);
                copyButton.style.height = 18;
                copyButton.style.marginLeft = 2;
                copyButton.style.marginRight = 0;
                copyButton.style.paddingLeft = 2;
                copyButton.style.paddingRight = 2;
                copyButton.style.fontSize = 10;

                copyButton.clicked += () =>
                {
                    EditorGUIUtility.systemCopyBuffer = entry.Token;
                    copyButton.text = "Copied!";
                    copyButton.schedule.Execute(() => copyButton.text = "Copy").StartingIn(800);
                };

                row.Add(tokenLabel);
                row.Add(valueLabel);
                row.Add(typeLabel);
                row.Add(copyButton);
                scrollView.Add(row);
            }
        }

        RefreshTokens();
        root.TrackSerializedObjectValue(serializedObject, _ => RefreshTokens());

        root.Add(foldout);
        return root;
    }

    private void CollectAvailableTokens(AbilityData ability, List<TokenEntry> output)
    {
        Dictionary<string, object> baseTokens = new Dictionary<string, object>();
        ability.PopulateTokens(baseTokens);
        CollectTokenPaths(string.Empty, baseTokens, output);

        if (ability.Modules == null || ability.Modules.Count == 0) return;

        Dictionary<string, int> keyCounts = new Dictionary<string, int>();
        Dictionary<string, object> moduleTokens = new Dictionary<string, object>();

        foreach (var module in ability.Modules)
        {
            if (module == null) continue;

            moduleTokens.Clear();
            module.PopulateTokens(moduleTokens);

            string prefix = ability.GetModuleTokenPrefix(module, keyCounts);
            CollectTokenPaths(prefix, moduleTokens, output);
        }
    }

    private void CollectTokenPaths(string prefix, Dictionary<string, object> dict, List<TokenEntry> output)
    {
        foreach (var kvp in dict)
        {
            string path = string.IsNullOrEmpty(prefix) ? kvp.Key : $"{prefix}.{kvp.Key}";

            if (kvp.Value is Dictionary<string, object> nestedDict)
            {
                CollectTokenPaths(path, nestedDict, output);
            }
            else
            {
                string formattedValue = FormatTokenValue(kvp.Value);
                string formattedType = FormatTokenType(kvp.Value);
                output.Add(new TokenEntry($"{{{path}}}", formattedValue, formattedType));
            }
        }
    }

    private string FormatTokenValue(object value)
    {
        if (value == null) return "null";
        if (value is float f) return f.ToString("0.##");
        if (value is double d) return d.ToString("0.##");

        string text = value.ToString();
        return text == value.GetType().FullName ? "-" : text;
    }

    private string FormatTokenType(object value)
    {
        return value == null ? "null" : value.GetType().Name;
    }
}