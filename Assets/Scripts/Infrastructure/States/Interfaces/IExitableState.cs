using Cysharp.Threading.Tasks;

namespace Infrastructure.States.Interfaces
{
    public interface IExitableState
    {
        UniTask Exit();
    }
}
