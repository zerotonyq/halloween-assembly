using UnityEngine;
using UnityEngine.AddressableAssets;

namespace App.Services.UI.Hud
{
    [CreateAssetMenu(fileName = nameof(HudServiceConfig),  menuName = "Configs/Services/" + nameof(HudServiceConfig))]
    public class HudServiceConfig : ScriptableObject
    {
        public AssetReferenceGameObject hudReference;
    }
}