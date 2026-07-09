using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Gameplay.Services
{
    public class CameraProvider : ICameraProvider
    {
        private Camera _camera;
        
        public UniTask Initialize()
        {
            if (_camera != null)
                return UniTask.CompletedTask;
            
            _camera = Camera.main;
            return UniTask.CompletedTask;
        }

        public Camera GetCamera()
        {
            if (_camera == null) 
                _camera = Camera.main;
            
            return _camera;
        }
    }
}