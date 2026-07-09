using System;
using UnityEngine;
using Zenject;

namespace Gameplay.Services
{
    public sealed class TracingInputRouter : ITickable
    {
        private readonly Camera _camera;

        public event Action<Vector2> Pressed;
        public event Action<Vector2> Dragged;
        public event Action Released;

        public float LastInputTime { get; private set; }

        public TracingInputRouter(ICameraProvider cameraProvider)
        {
            _camera = cameraProvider.GetCamera();
            LastInputTime = Time.time;
        }

        public void Tick()
        {
            if (Input.GetMouseButtonDown(0))
            {
                LastInputTime = Time.time;
                Pressed?.Invoke(ScreenToWorld(Input.mousePosition));
            }
            else if (Input.GetMouseButton(0))
            {
                LastInputTime = Time.time;
                Dragged?.Invoke(ScreenToWorld(Input.mousePosition));
            }
            else if (Input.GetMouseButtonUp(0))
            {
                LastInputTime = Time.time;
                Released?.Invoke();
            }
        }

        private Vector2 ScreenToWorld(Vector3 screenPosition) =>
            _camera.ScreenToWorldPoint(screenPosition);
    }
}
