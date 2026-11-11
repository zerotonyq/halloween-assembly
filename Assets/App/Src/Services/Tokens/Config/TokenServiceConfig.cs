using System.Collections.Generic;
using App.Services.Abilities;
using App.Services.Ghosts.Enums;
using App.Services.Ghosts.Parts.Enums;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace App.Services.Tokens.Config
{
    [CreateAssetMenu(fileName = nameof(TokenServiceConfig), menuName = "Configs/Services/" + nameof(TokenServiceConfig))]
    public class TokenServiceConfig : ScriptableObject
    {
        public AssetReferenceGameObject tokenViewReference;
        public List<AbilityConfig> abilities;
        public List<PartTypeConfig> partTypes;
        public List<GhostTypeConfig> ghostTypes;
        public LayerMask InteractLayerMask;
    }
}