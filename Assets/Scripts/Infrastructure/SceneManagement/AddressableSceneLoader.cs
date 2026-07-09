using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace Infrastructure.SceneManagement
{
    public class AddressableSceneLoader : ISceneLoader
    {
        public async UniTask Load(string nextScene)
        {
            AsyncOperationHandle<SceneInstance> handle =
                Addressables.LoadSceneAsync(nextScene, activateOnLoad: false);

            await handle.ToUniTask();
            await handle.Result.ActivateAsync().ToUniTask();
        }
    }
}
