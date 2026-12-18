#if UNITY_EDITOR
using System.Collections.Generic;
using Sokoban.Levels;
using UnityEditor;
using UnityEngine;

namespace Sokoban.Editor
{
    /// <summary>Validates the custom opening level and source levels, then updates their ordered catalog.</summary>
    public static class LevelCatalogBuilder
    {
        private const int SourceLevelCount = 150;
        private const string CustomFirstLevelPath = "Assets/_Project/Data/Levels/Level_Custom_001.txt";
        private const string LevelDirectory = "Assets/_Project/Data/Levels";
        private const string CatalogPath = "Assets/Resources/LevelCatalog.asset";

        [MenuItem("Sokoban/Levels/Validate and Build 151-Level Catalog")]
        public static void BuildAndValidate()
        {
            var levels = new List<TextAsset>(SourceLevelCount + 1);
            var failures = new List<string>();
            TextAsset customLevel = AssetDatabase.LoadAssetAtPath<TextAsset>(CustomFirstLevelPath);
            if (customLevel == null)
                failures.Add($"Custom first level ({CustomFirstLevelPath}): asset missing.");
            else if (!LevelParser.TryParse(customLevel.text, out _, out string customError))
                failures.Add($"Custom first level ({customLevel.name}): {customError}");
            else
                levels.Add(customLevel);

            for (int i = 1; i <= SourceLevelCount; i++)
            {
                string path = $"{LevelDirectory}/Level_{i:000}.txt";
                TextAsset text = AssetDatabase.LoadAssetAtPath<TextAsset>(path);
                if (text == null)
                {
                    failures.Add($"Level {i} ({path}): asset missing.");
                    continue;
                }

                if (!LevelParser.TryParse(text.text, out _, out string error))
                    failures.Add($"Level {i} ({text.name}): {error}");
                levels.Add(text);
            }

            if (failures.Count > 0)
            {
                foreach (string failure in failures)
                    Debug.LogError(failure);
                Debug.LogError($"Level catalog not updated: {failures.Count} validation error(s).");
                return;
            }

            LevelCatalog catalog = AssetDatabase.LoadAssetAtPath<LevelCatalog>(CatalogPath);
            bool createCatalog = catalog == null;
            if (createCatalog)
                catalog = ScriptableObject.CreateInstance<LevelCatalog>();
            var serializedCatalog = new SerializedObject(catalog);
            SerializedProperty levelArray = serializedCatalog.FindProperty("_levels");
            levelArray.arraySize = levels.Count;
            for (int i = 0; i < levels.Count; i++)
                levelArray.GetArrayElementAtIndex(i).objectReferenceValue = levels[i];
            serializedCatalog.ApplyModifiedProperties();
            EditorUtility.SetDirty(catalog);
            if (createCatalog)
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            AssetDatabase.SaveAssets();
            Debug.Log($"Validated and updated ordered level catalog with {levels.Count} levels.");
        }
    }
}
#endif
