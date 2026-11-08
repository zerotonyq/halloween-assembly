using UnityEngine;
using UnityEngine.AddressableAssets;

namespace App.Services.Tokens.Storage
{
    [CreateAssetMenu(fileName = nameof(TokenStorageConfig), menuName = "Configs/Services/" + nameof(TokenStorageConfig))]
    public class TokenStorageConfig : ScriptableObject
    {
        public AssetReferenceGameObject tokenStorageCellViewReference;
        public int startCellCount;
    }
}