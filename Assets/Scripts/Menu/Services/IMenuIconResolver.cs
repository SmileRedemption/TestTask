using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Menu.Services
{
    public interface IMenuIconResolver
    {
        UniTask<Sprite> ResolveAsync(string iconKey);
        UniTask<IReadOnlyDictionary<string, Sprite>> ResolveAllAsync(IEnumerable<string> iconKeys);
    }
}
