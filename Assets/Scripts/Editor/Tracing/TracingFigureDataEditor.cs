using StaticData.Tracing;
using UnityEditor;
using UnityEngine;

namespace Editor.Tracing
{
    [CustomEditor(typeof(TracingFigureData))]
    public class TracingFigureDataEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var figure = (TracingFigureData)target;
            if (figure.Strokes == null || figure.Strokes.Length == 0)
                return;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Circle Layout", EditorStyles.boldLabel);

            Vector2 center = TracingFigureCircleLayoutSettings.GetCenter(figure);
            float radius = TracingFigureCircleLayoutSettings.GetRadius(figure);
            float startAngle = TracingFigureCircleLayoutSettings.GetStartAngle(figure);

            EditorGUI.BeginChangeCheck();
            center = EditorGUILayout.Vector2Field("Center", center);
            radius = EditorGUILayout.FloatField("Radius", radius);
            startAngle = EditorGUILayout.FloatField("Start Angle (deg)", startAngle);
            if (EditorGUI.EndChangeCheck())
            {
                TracingFigureCircleLayoutSettings.SetCenter(figure, center);
                TracingFigureCircleLayoutSettings.SetRadius(figure, radius);
                TracingFigureCircleLayoutSettings.SetStartAngle(figure, startAngle);
            }

            EditorGUILayout.HelpBox(
                "Circle settings are editor-only. Set the point count on the stroke, " +
                "adjust radius, then click the button.",
                MessageType.None);

            if (GUILayout.Button("Distribute Points on Circle"))
            {
                Undo.RecordObject(figure, "Distribute Points on Circle");
                for (int i = 0; i < figure.Strokes.Length; i++)
                {
                    DistributeOnCircle(
                        figure.Strokes[i],
                        center,
                        radius,
                        startAngle);
                }

                EditorUtility.SetDirty(figure);
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("JSON Sync", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Runtime loads geometry from figures_config.json. " +
                "Use SO for authoring, then export to JSON.",
                MessageType.Info);

            if (GUILayout.Button("Export to JSON"))
                TracingFigureJsonSync.ExportFigure(figure);

            if (GUILayout.Button("Import from JSON"))
                TracingFigureJsonSync.TryImportFigure(figure);
        }

        public static void DistributeOnCircle(
            TracingStrokeData stroke,
            Vector2 center,
            float radius,
            float startAngleDeg)
        {
            if (stroke?.Points == null || stroke.Points.Length == 0)
                return;

            int count = stroke.Points.Length;
            float step = 360f / count;

            for (int i = 0; i < count; i++)
            {
                float radians = (startAngleDeg - i * step) * Mathf.Deg2Rad;
                stroke.Points[i] = new Vector2(
                    center.x + radius * Mathf.Cos(radians),
                    center.y + radius * Mathf.Sin(radians));
            }
        }
    }
}
