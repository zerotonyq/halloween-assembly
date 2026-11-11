using System;
using System.Collections.Generic;
using App.Services.Ghosts.Enums;
using App.Services.Ghosts.Parts.Enums;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace App.Services.Ghosts.Parts
{
    [CreateAssetMenu(fileName = nameof(GhostPartFactoryConfig),
        menuName = "Configs/Services/" + nameof(GhostPartFactoryConfig))]
    public class GhostPartFactoryConfig : ScriptableObject
    {
        public List<GhostConfig> partConfigs;
    }

    [Serializable]
    public class GhostConfig
    {
        public GhostType ghostType;
        public List<GhostPartConfig> parts;
    }
    
    [Serializable]
    public class GhostPartConfig
    {
        public PartType partType;
        public AssetReferenceGameObject partReference;
    }
}
