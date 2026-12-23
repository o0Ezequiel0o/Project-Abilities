using System;
using System.Text.RegularExpressions;
using TMPro;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Zeke.Items;

[CustomEditor(typeof(ItemData), true)]
public class ItemDataEditor : Editor
{
    [SerializeField] private TMP_StyleSheet styleSheet;

    private static readonly Regex StyleBlockRegex = new Regex(
        @"<style=""([^""]+)"">(.*?)</style>",
        RegexOptions.Singleline | RegexOptions.Compiled);

    public override VisualElement CreateInspectorGUI()
    {
        VisualElement root = new VisualElement();
        ItemData itemData = (ItemData)target;

        InspectorElement.FillDefaultInspector(root, serializedObject, this);

        string assetPath = AssetDatabase.GetAssetPath(target);
        string assetKey = string.IsNullOrEmpty(assetPath)
            ? target.GetEntityId().ToString()
            : AssetDatabase.AssetPathToGUID(assetPath);

        Foldout previewFoldout = new Foldout
        {
            text = "Preview",
            value = false,
            viewDataKey = $"ItemDataEditor.Preview.{assetKey}",
            style =
            {
                marginTop = 8
            }
        };

        Toggle headerToggle = previewFoldout.Q<Toggle>(className: "unity-foldout__toggle");
        if (headerToggle != null)
        {
            headerToggle.style.height = 20f;
            headerToggle.style.marginLeft = 0f;
            headerToggle.style.marginRight = 0f;
            headerToggle.style.paddingLeft = 8f;
            headerToggle.style.paddingRight = 8f;
            headerToggle.style.backgroundColor = new Color(0.24f, 0.24f, 0.24f, 1f);
            headerToggle.style.borderTopWidth = 1f;
            headerToggle.style.borderBottomWidth = 1f;
            headerToggle.style.borderLeftWidth = 1f;
            headerToggle.style.borderRightWidth = 1f;
            headerToggle.style.borderTopColor = new Color(0.14f, 0.14f, 0.14f, 1f);
            headerToggle.style.borderBottomColor = new Color(0.14f, 0.14f, 0.14f, 1f);
            headerToggle.style.borderLeftColor = new Color(0.14f, 0.14f, 0.14f, 1f);
            headerToggle.style.borderRightColor = new Color(0.14f, 0.14f, 0.14f, 1f);
            headerToggle.style.borderTopLeftRadius = 3f;
            headerToggle.style.borderTopRightRadius = 3f;
            headerToggle.style.borderBottomLeftRadius = 3f;
            headerToggle.style.borderBottomRightRadius = 3f;
            headerToggle.style.justifyContent = Justify.Center;
            headerToggle.style.alignItems = Align.Center;
        }

        VisualElement checkmark = previewFoldout.Q<VisualElement>(className: "unity-foldout__checkmark");
        if (checkmark != null)
        {
            checkmark.style.display = DisplayStyle.None;
        }

        Label headerLabel = previewFoldout.Q<Label>(className: "unity-foldout__text");
        if (headerLabel != null)
        {
            headerLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            headerLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
            headerLabel.style.flexGrow = 1f;
            headerLabel.style.marginLeft = 0f;
        }

        previewFoldout.contentContainer.style.marginLeft = 0f;
        previewFoldout.contentContainer.style.paddingTop = 6f;
        previewFoldout.contentContainer.style.paddingLeft = 6f;
        previewFoldout.contentContainer.style.paddingRight = 6f;

        Label namePreview = new Label
        {
            enableRichText = true,
            style =
            {
                unityFontStyleAndWeight = FontStyle.Bold,
                whiteSpace = WhiteSpace.Normal,
                marginBottom = 4
            }
        };

        Label descriptionPreview = new Label
        {
            enableRichText = true,
            style =
            {
                whiteSpace = WhiteSpace.Normal
            }
        };

        previewFoldout.Add(namePreview);
        previewFoldout.Add(descriptionPreview);
        root.Add(previewFoldout);

        void RefreshPreview()
        {
            string resolvedName = SafeEvaluate(() => itemData.Name, "Unnamed");
            string resolvedDesc = SafeEvaluate(() => itemData.Description, "No description");
            TMP_StyleSheet activeSheet = ResolveStyleSheet();

            namePreview.text = $"Name: {ConvertTmpStyles(resolvedName, activeSheet)}";
            descriptionPreview.text = $"Description: {ConvertTmpStyles(resolvedDesc, activeSheet)}";
        }

        RefreshPreview();
        root.TrackSerializedObjectValue(serializedObject, (SerializedObject _) => RefreshPreview());

        return root;
    }

    private TMP_StyleSheet ResolveStyleSheet()
    {
        if (styleSheet != null)
        {
            return styleSheet;
        }

        return TMP_Settings.defaultStyleSheet;
    }

    private static string ConvertTmpStyles(string input, TMP_StyleSheet sheet)
    {
        if (string.IsNullOrEmpty(input))
        {
            return string.Empty;
        }

        string converted = input;
        string previous;

        do
        {
            previous = converted;
            converted = StyleBlockRegex.Replace(converted, (Match match) =>
            {
                string styleName = match.Groups[1].Value;
                string inner = match.Groups[2].Value;

                TMP_Style tmpStyle = sheet != null ? sheet.GetStyle(styleName) : null;
                if (tmpStyle == null)
                {
                    return inner;
                }

                return $"{tmpStyle.styleOpeningDefinition}{inner}{tmpStyle.styleClosingDefinition}";
            });
        }
        while (converted != previous);

        return converted;
    }

    private static string SafeEvaluate(Func<string> getter, string fallback)
    {
        try
        {
            string value = getter();
            return string.IsNullOrEmpty(value) ? fallback : value;
        }
        catch (Exception ex)
        {
            return $"[Preview error: {ex.Message}]";
        }
    }
}