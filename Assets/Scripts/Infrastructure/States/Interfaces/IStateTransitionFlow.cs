using System.Threading.Tasks;
using Cysharp.Threading.Tasks;

namespace Infrastructure.States.Interfaces
{
    public interface IStateTransitionFlow
    {
        UniTask EnterBootstrap();
        UniTask EnterGameLoading();
        UniTask EnterGameMenuState();
        UniTask EnterGamePlayState();
    }
}