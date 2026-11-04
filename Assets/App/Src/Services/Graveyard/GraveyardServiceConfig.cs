using UnityEngine;
using UnityEngine.AddressableAssets;

namespace App.Services.Graveyard
{
    [CreateAssetMenu(fileName = nameof(GraveyardServiceConfig),  menuName = "Configs/Services" + nameof(GraveyardServiceConfig))]
    public class GraveyardServiceConfig : ScriptableObject
    {
        public AssetReferenceGameObject graveViewReference;
        public int startPlacesCount;
        public Vector2 startPointPosition;
    }
}