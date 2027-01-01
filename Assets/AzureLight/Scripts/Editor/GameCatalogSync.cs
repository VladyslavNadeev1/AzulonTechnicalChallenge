using System;
using System.Collections.Generic;
using AzureLight.Content;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AzureLight.Editor
{
    public sealed class GameCatalogSync : AssetPostprocessor
    {
        private const string AssetExtension = ".asset";

        [InitializeOnLoadMethod]
        private static void Initialize()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.ExitingEditMode)
            {
                SyncAll();
            }
            else if (change == PlayModeStateChange.EnteredPlayMode)
            {
                ReportIncomplete<RelicDefinition>();
                ReportIncomplete<ShipDefinition>();
            }
        }

        private static void OnPostprocessAllAssets(
            string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
        {
            if (ContainsAsset(importedAssets) || ContainsAsset(deletedAssets))
            {
                SyncAll();
            }
        }

        private static void SyncAll()
        {
            var catalogs = LoadAll<GameCatalog>();
            if (catalogs.Count == 0)
            {
                return;
            }

            var relics = LoadAll<RelicDefinition>();
            relics.RemoveAll(relic => !relic.IsComplete);
            relics.Sort(CompareRelics);

            var waters = LoadAll<WaterDefinition>();
            waters.Sort((left, right) => left.RequiredReach.CompareTo(right.RequiredReach));

            var ships = LoadAll<ShipDefinition>();
            ships.RemoveAll(ship => !ship.IsComplete);
            ships.Sort((left, right) => string.CompareOrdinal(left.name, right.name));

            foreach (var catalog in catalogs)
            {
                var serializedCatalog = new SerializedObject(catalog);
                WriteList(serializedCatalog.FindProperty("_relics"), relics);
                WriteList(serializedCatalog.FindProperty("_waters"), waters);
                WriteList(serializedCatalog.FindProperty("_ships"), ships);
                if (serializedCatalog.ApplyModifiedPropertiesWithoutUndo())
                {
                    AssetDatabase.SaveAssetIfDirty(catalog);
                }
            }
        }

        private static void ReportIncomplete<T>() where T : Object, ICatalogEntry
        {
            foreach (var entry in LoadAll<T>())
            {
                if (!entry.IsComplete)
                {
                    var missing = string.Join(", ", entry.FindMissingFields());
                    Debug.LogError($"{entry.name} stays out of the game. Missing: {missing}.", entry);
                }
            }
        }

        private static int CompareRelics(RelicDefinition left, RelicDefinition right)
        {
            var byReach = left.Water.RequiredReach.CompareTo(right.Water.RequiredReach);
            if (byReach != 0)
            {
                return byReach;
            }

            var byPrice = left.Price.CompareTo(right.Price);
            return byPrice != 0 ? byPrice : string.CompareOrdinal(left.name, right.name);
        }

        private static bool ContainsAsset(string[] paths) =>
            Array.Exists(paths, path => path.EndsWith(AssetExtension, StringComparison.OrdinalIgnoreCase));

        private static List<T> LoadAll<T>() where T : Object
        {
            var assets = new List<T>();
            foreach (var guid in AssetDatabase.FindAssets($"t:{typeof(T).Name}"))
            {
                var asset = AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid));
                if (asset != null)
                {
                    assets.Add(asset);
                }
            }

            return assets;
        }

        private static void WriteList<T>(SerializedProperty list, List<T> assets) where T : Object
        {
            list.arraySize = assets.Count;
            for (var i = 0; i < assets.Count; i++)
            {
                list.GetArrayElementAtIndex(i).objectReferenceValue = assets[i];
            }
        }
    }
}
