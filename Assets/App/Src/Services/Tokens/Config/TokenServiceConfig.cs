using System.Collections.Generic;
using App.Services.Abilities;
using App.Services.Ghosts.Core.Types.Configs;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace App.Services.Tokens.Config
{
    [CreateAssetMenu(fileName = "TokenServiceConfig", menuName = "Configs/" + nameof(TokenServiceConfig))]
    public class TokenServiceConfig : ScriptableObject
    {
        public AssetReferenceGameObject tokenViewReference;
        public List<AbilityConfig> abilities;
        public List<PartTypeConfig> partTypes;
        public List<GhostTypeConfig> ghostTypes;
    }
}