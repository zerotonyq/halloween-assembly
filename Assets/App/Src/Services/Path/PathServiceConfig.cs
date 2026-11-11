using UnityEngine;
using UnityEngine.AddressableAssets;

namespace App.Services.Path
{
    [CreateAssetMenu(fileName = nameof(PathServiceConfig), menuName = "Configs/Services/" + nameof(PathServiceConfig))]
    public class PathServiceConfig : ScriptableObject
    {
        public AssetReferenceGameObject markerReference;
    }
}