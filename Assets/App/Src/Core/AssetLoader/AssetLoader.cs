using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace App.Common.AssetLoader
{
    public class AssetLoader : IAssetLoader
    {
        private readonly Dictionary<AssetReferenceGameObject, GameObject> _prefabs = new();

        public async UniTask<T> LoadAsync<T>(AssetReferenceGameObject key)
        {
            var result = (await Addressables.LoadAssetAsync<GameObject>(key));
            _prefabs.TryAdd(key, result);

            return result.GetComponent<T>();
        }

        public async UniTask<T> InstantiateAsync<T>(AssetReferenceGameObject key)
        {
            if (_prefabs.TryGetValue(key, out var result))
                return Object.Instantiate(result).GetComponent<T>();

            await LoadAsync<T>(key);

            return Object.Instantiate(_prefabs[key]).GetComponent<T>();
        }
    }
}