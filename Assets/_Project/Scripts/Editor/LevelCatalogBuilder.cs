#if UNITY_EDITOR
using System.Collections.Generic;
using Sokoban.Levels;
using UnityEditor;
using UnityEngine;

namespace Sokoban.Editor
{
    /// <summary>Validates the source levels, then updates their ordered catalog.</summary>
    public static class LevelCatalogBuilder
    {
        private const int SourceLevelCount = 150;
        private const string LevelDirectory = "Assets/_Project/Data/Levels";
        private const string CatalogPath = "Assets/Resources/LevelCatalog.asset";

        [MenuItem("Sokoban/Levels/Validate and Build 150-Level Catalog")]
        public static void BuildAndValidate()
        {
            var levels = new List<TextAsset>(SourceLevelCount);
            var failures = new List<string>();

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
