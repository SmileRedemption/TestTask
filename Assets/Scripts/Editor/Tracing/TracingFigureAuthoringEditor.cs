using StaticData.Tracing;
using UnityEditor;
using UnityEngine;

namespace Editor.Tracing
{
    [CustomEditor(typeof(TracingFigureAuthoring))]
    public class TracingFigureAuthoringEditor : UnityEditor.Editor
    {
        private static readonly Color[] StrokeColors =
        {
            new(0.90f, 0.22f, 0.21f),
            new(0.98f, 0.55f, 0.00f),
            new(0.26f, 0.63f, 0.28f),
            new(0.12f, 0.53f, 0.90f),
        };

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var authoring = (TracingFigureAuthoring)target;
            if (authoring.Figure == null)
            {
                EditorGUILayout.HelpBox("Assign a TracingFigureData asset to edit its strokes.", MessageType.Info);
                return;
            }

            EditorGUILayout.Space();
            EditorGUILayout.HelpBox(
                "Drag stroke points in the Scene view. " +
                "Add/remove strokes and points on the figure asset itself (it is pinged below).",
                MessageType.None);

            if (GUILayout.Button("Select Figure Asset"))
                Selection.activeObject = authoring.Figure;

            TracingFigureData figure = authoring.Figure;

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

            if (GUILayout.Button("Distribute Points on Circle"))
            {
                Undo.RecordObject(figure, "Distribute Points on Circle");
                for (int i = 0; i < figure.Strokes.Length; i++)
                {
                    TracingFigureDataEditor.DistributeOnCircle(
                        figure.Strokes[i],
                        center,
                        radius,
                        startAngle);
                }

                EditorUtility.SetDirty(figure);
            }
        }

        private void OnSceneGUI()
        {
            var authoring = (TracingFigureAuthoring)target;
            TracingFigureData figure = authoring.Figure;

            if (figure == null || authoring.SilhouetteSprite == null || figure.Strokes == null)
                return;

            Bounds spriteBounds = authoring.SilhouetteSprite.bounds;
            Transform root = authoring.transform;

            DrawCircleGuides(figure, spriteBounds, root);

            for (int strokeIndex = 0; strokeIndex < figure.Strokes.Length; strokeIndex++)
            {
                TracingStrokeData stroke = figure.Strokes[strokeIndex];
                if (stroke?.Points == null || stroke.Points.Length == 0)
                    continue;

                Color color = StrokeColors[strokeIndex % StrokeColors.Length];
                Handles.color = color;

                Vector3 previous = default;
                for (int pointIndex = 0; pointIndex < stroke.Points.Length; pointIndex++)
                {
                    Vector3 world = NormalizedToWorld(stroke.Points[pointIndex], spriteBounds, root);

                    float handleSize = HandleUtility.GetHandleSize(world) * 0.08f;

                    EditorGUI.BeginChangeCheck();
                    Vector3 moved = Handles.FreeMoveHandle(world, handleSize, Vector3.zero, Handles.SphereHandleCap);
                    if (EditorGUI.EndChangeCheck())
                    {
                        Undo.RecordObject(figure, "Move Tracing Point");
                        stroke.Points[pointIndex] = WorldToNormalized(moved, spriteBounds, root);
                        EditorUtility.SetDirty(figure);
                    }

                    if (pointIndex > 0)
                        Handles.DrawAAPolyLine(4f, previous, world);

                    previous = world;
                }

                Vector3 labelPosition = NormalizedToWorld(stroke.Points[0], spriteBounds, root);
                Handles.Label(labelPosition + Vector3.up * 0.3f, $"Stroke {strokeIndex + 1}");
            }
        }

        private static void DrawCircleGuides(TracingFigureData figure, Bounds spriteBounds, Transform root)
        {
            Vector2 circleCenter = TracingFigureCircleLayoutSettings.GetCenter(figure);
            float circleRadius = TracingFigureCircleLayoutSettings.GetRadius(figure);

            Vector3 center = NormalizedToWorld(circleCenter, spriteBounds, root);
            Vector3 radiusHandle = NormalizedToWorld(
                circleCenter + new Vector2(circleRadius, 0f),
                spriteBounds,
                root);

            Handles.color = new Color(1f, 0.85f, 0.2f, 0.9f);

            float worldRadius = Vector3.Distance(center, radiusHandle);
            Handles.DrawWireDisc(center, Vector3.forward, worldRadius);

            float handleSize = HandleUtility.GetHandleSize(radiusHandle) * 0.1f;
            EditorGUI.BeginChangeCheck();
            Vector3 movedRadius = Handles.FreeMoveHandle(
                radiusHandle,
                handleSize,
                Vector3.zero,
                Handles.SphereHandleCap);

            if (EditorGUI.EndChangeCheck())
            {
                Vector2 normalized = WorldToNormalized(movedRadius, spriteBounds, root);
                TracingFigureCircleLayoutSettings.SetRadius(
                    figure,
                    Mathf.Max(0.01f, normalized.x - circleCenter.x));
                circleRadius = TracingFigureCircleLayoutSettings.GetRadius(figure);
            }

            Handles.Label(radiusHandle + Vector3.up * 0.2f, $"Radius {circleRadius:0.###}");
        }

        private static Vector3 NormalizedToWorld(Vector2 normalized, Bounds spriteBounds, Transform root)
        {
            var local = new Vector3(
                spriteBounds.min.x + normalized.x * spriteBounds.size.x,
                spriteBounds.min.y + normalized.y * spriteBounds.size.y,
                0f);

            return root.TransformPoint(local);
        }

        private static Vector2 WorldToNormalized(Vector3 world, Bounds spriteBounds, Transform root)
        {
            Vector3 local = root.InverseTransformPoint(world);

            return new Vector2(
                (local.x - spriteBounds.min.x) / spriteBounds.size.x,
                (local.y - spriteBounds.min.y) / spriteBounds.size.y);
        }
    }
}
