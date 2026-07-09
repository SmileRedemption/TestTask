using Cysharp.Threading.Tasks;

namespace Infrastructure.SceneManagement
{
    public interface ISceneLoader
    {
        UniTask Load(string nextScene);
    }
}