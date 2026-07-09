using StaticData.Tracing;
using UnityEditor;
using UnityEngine;

namespace Editor.Tracing
{
    internal static class TracingFigureCircleLayoutSettings
    {
        private const string CenterXSuffix = ".CircleCenterX";
        private const string CenterYSuffix = ".CircleCenterY";
        private const string RadiusSuffix = ".CircleRadius";
        private const string StartAngleSuffix = ".CircleStartAngle";

        public static Vector2 GetCenter(TracingFigureData figure) =>
            new(
                EditorPrefs.GetFloat(Key(figure, CenterXSuffix), 0.5f),
                EditorPrefs.GetFloat(Key(figure, CenterYSuffix), 0.5f));

        public static float GetRadius(TracingFigureData figure) =>
            EditorPrefs.GetFloat(Key(figure, RadiusSuffix), 0.41f);

        public static float GetStartAngle(TracingFigureData figure) =>
            EditorPrefs.GetFloat(Key(figure, StartAngleSuffix), 180f);

        public static void SetCenter(TracingFigureData figure, Vector2 center)
        {
            EditorPrefs.SetFloat(Key(figure, CenterXSuffix), center.x);
            EditorPrefs.SetFloat(Key(figure, CenterYSuffix), center.y);
        }

        public static void SetRadius(TracingFigureData figure, float radius) =>
            EditorPrefs.SetFloat(Key(figure, RadiusSuffix), radius);

        public static void SetStartAngle(TracingFigureData figure, float startAngle) =>
            EditorPrefs.SetFloat(Key(figure, StartAngleSuffix), startAngle);

        private static string Key(TracingFigureData figure, string suffix)
        {
            string guid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(figure));
            return guid + suffix;
        }
    }
}
