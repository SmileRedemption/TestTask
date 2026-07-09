using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using StaticData.Tracing;
using UnityEditor;
using UnityEngine;

namespace Editor.Tracing
{
    public static class TracingFigureJsonSync
    {
        private const string JsonPath = "Assets/Configs/figures_config.json";
        private const string FiguresFolder = "Assets/Configs/Figures";

        [MenuItem("Tools/Tracing/Export All Figures to JSON")]
        public static void ExportAllMenuItem()
        {
            ExportAll();
            AssetDatabase.Refresh();
            Debug.Log($"Exported all figures to {JsonPath}");
        }

        public static void ExportAll()
        {
            string[] guids = AssetDatabase.FindAssets("t:TracingFigureData", new[] { FiguresFolder });
            var configs = new List<FigureConfig>(guids.Length);

            foreach (string guid in guids.OrderBy(AssetDatabase.GUIDToAssetPath))
            {
                var figure = AssetDatabase.LoadAssetAtPath<TracingFigureData>(AssetDatabase.GUIDToAssetPath(guid));
                if (figure != null)
                    configs.Add(figure.ToConfig());
            }

            Save(new FiguresStaticData
            {
                Figures = configs
                    .OrderBy(config => config.Key, StringComparer.Ordinal)
                    .ToArray()
            });
        }

        public static void ExportFigure(TracingFigureData figure)
        {
            FiguresStaticData data = LoadOrCreate();
            FigureConfig config = figure.ToConfig();
            var figures = data.Figures?.ToList() ?? new List<FigureConfig>();

            int index = figures.FindIndex(existing => existing.Key == config.Key);
            if (index >= 0)
                figures[index] = config;
            else
                figures.Add(config);

            data.Figures = figures
                .OrderBy(existing => existing.Key, StringComparer.Ordinal)
                .ToArray();

            Save(data);
            AssetDatabase.Refresh();
            Debug.Log($"Exported '{config.Key}' to {JsonPath}");
        }

        public static bool TryImportFigure(TracingFigureData figure)
        {
            FiguresStaticData data = LoadOrCreate();
            FigureConfig config = data.Figures?.FirstOrDefault(existing => existing.Key == figure.name);

            if (config == null)
            {
                Debug.LogWarning($"Figure '{figure.name}' was not found in {JsonPath}");
                return false;
            }

            Undo.RecordObject(figure, "Import Figure from JSON");
            figure.ApplyConfig(config);
            EditorUtility.SetDirty(figure);
            Debug.Log($"Imported '{figure.name}' from {JsonPath}");
            return true;
        }

        private static FiguresStaticData LoadOrCreate()
        {
            if (!File.Exists(JsonPath))
                return new FiguresStaticData { Figures = Array.Empty<FigureConfig>() };

            string json = File.ReadAllText(JsonPath);
            return JsonUtility.FromJson<FiguresStaticData>(json) ??
                   new FiguresStaticData { Figures = Array.Empty<FigureConfig>() };
        }

        private static void Save(FiguresStaticData data)
        {
            string directory = Path.GetDirectoryName(JsonPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(JsonPath, json);
        }
    }
}
