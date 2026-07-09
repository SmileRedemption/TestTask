using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Gameplay.Services
{
    public interface ICameraProvider
    {
        UniTask Initialize();
        Camera GetCamera();
    }
}