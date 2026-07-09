using Cysharp.Threading.Tasks;

namespace Infrastructure.States.Interfaces
{
    public interface IPaylodedState<in TPayload> : IExitableState
    {
        UniTask Enter(TPayload payload);
    }
}