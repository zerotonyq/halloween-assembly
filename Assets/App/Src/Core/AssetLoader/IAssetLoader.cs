using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;

namespace App.Common.AssetLoader
{
    public interface IAssetLoader
    {
        UniTask<T> LoadAsync<T>(AssetReferenceGameObject key);
        UniTask<T> InstantiateAsync<T>(AssetReferenceGameObject key);
    }
}