using Cysharp.Threading.Tasks;

namespace Gameplay.States.Interfaces
{
    public interface IGameplayStateTransitionFlow
    {
        UniTask EnterLevelIntro();
        UniTask EnterTracing();
        UniTask EnterLevelComplete();
    }
}
