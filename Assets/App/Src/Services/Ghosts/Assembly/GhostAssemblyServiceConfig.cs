using UnityEngine;
using UnityEngine.AddressableAssets;

namespace App.Services.Ghosts.Assembly
{
    [CreateAssetMenu(fileName = nameof(GhostAssemblyServiceConfig), menuName = "Configs/Services/" + nameof(GhostAssemblyServiceConfig))]
    public class GhostAssemblyServiceConfig : ScriptableObject
    {
        public AssetReferenceGameObject ghostViewReference;
        public int poolCount;
    }
}