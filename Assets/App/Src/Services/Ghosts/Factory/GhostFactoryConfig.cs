using UnityEngine;
using UnityEngine.AddressableAssets;

namespace App.Services.Ghosts.Factory
{
    [CreateAssetMenu(fileName = nameof(GhostFactoryConfig), menuName = "Configs/Services/" + nameof(GhostFactoryConfig))]
    public class GhostFactoryConfig : ScriptableObject
    {
        public AssetReferenceGameObject ghostViewReference;
        public int poolCount;
    }
}