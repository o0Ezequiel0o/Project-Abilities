using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.ProjectWindowCallback;
using UnityEngine;

public static class CreateItemScripts
{
    private const string TemplatesFolder = "Scripts/Editor/Templates";

    [MenuItem("Assets/Create/Scripting/Create Item", priority = 80)]
    private static void CreateItem()
    {
        GenerateItemPairAction action = ScriptableObject.CreateInstance<GenerateItemPairAction>();
        ProjectWindowUtil.StartNameEditingIfProjectWindowExists(EntityId.None, action, "NewItem.cs", EditorGUIUtility.IconContent("cs Script Icon").image as Texture2D, null);
    }

    private sealed class GenerateItemPairAction : AssetCreationEndAction
    {
        public override void Action(EntityId entityId, string pathName, string resourceFile)
        {
            string rawName = Path.GetFileNameWithoutExtension(pathName).Trim();
            string baseName = rawName;

            if (baseName.EndsWith("ItemData"))
            {
                baseName = baseName[..^"ItemData".Length];
            }
            else if (baseName.EndsWith("Item"))
            {
                baseName = baseName[..^"Item".Length];
            }

            if (string.IsNullOrWhiteSpace(baseName)) return;

            string templatesDir = Path.Combine(Application.dataPath, TemplatesFolder);
            string dataTemplatePath = Path.Combine(templatesDir, "ItemDataTemplate.cs");
            string runtimeTemplatePath = Path.Combine(templatesDir, "ItemTemplate.cs");

            if (!File.Exists(dataTemplatePath) || !File.Exists(runtimeTemplatePath))
            {
                Debug.LogError($"Missing item templates in Assets/{TemplatesFolder}.");
                return;
            }

            string dataClassName = $"{baseName}ItemData";
            string runtimeClassName = $"{baseName}Item";
            string displayName = Regex.Replace(baseName, "(\\B[A-Z])", " $1");

            string parentFolder = (Path.GetDirectoryName(pathName) ?? "Assets").Replace('\\', '/');
            string folder = string.Equals(Path.GetFileName(parentFolder), baseName, StringComparison.OrdinalIgnoreCase)
                ? parentFolder
                : Path.Combine(parentFolder, baseName).Replace('\\', '/');

            Directory.CreateDirectory(folder);

            string dataPath = Path.Combine(folder, $"{dataClassName}.cs").Replace('\\', '/');
            string runtimePath = Path.Combine(folder, $"{runtimeClassName}.cs").Replace('\\', '/');

            string dataCode = File.ReadAllText(dataTemplatePath)
                .Replace("__DISPLAY_NAME__", displayName)
                .Replace("__BASE_NAME__", baseName)
                .Replace("__DATA_CLASS__", dataClassName)
                .Replace("__RUNTIME_CLASS__", runtimeClassName);

            string runtimeCode = File.ReadAllText(runtimeTemplatePath)
                .Replace("__DATA_CLASS__", dataClassName)
                .Replace("__RUNTIME_CLASS__", runtimeClassName);

            if (!File.Exists(dataPath)) File.WriteAllText(dataPath, dataCode);
            if (!File.Exists(runtimePath)) File.WriteAllText(runtimePath, runtimeCode);

            AssetDatabase.Refresh();
            UnityEngine.Object created = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(dataPath);
            if (created != null) ProjectWindowUtil.ShowCreatedAsset(created);
        }
    }
}