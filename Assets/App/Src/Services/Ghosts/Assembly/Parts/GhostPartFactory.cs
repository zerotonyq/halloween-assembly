using System.Linq;
using App.Common.AssetLoader;
using App.Services._Base;
using App.Services.Ghosts.Core.Types;
using App.Services.Ghosts.Entity;
using App.Services.Tokens.Entity;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace App.Services.Ghosts.Assembly.Parts
{
    public class GhostPartFactory : IGameService
    {
        private readonly GhostPartFactoryConfig _config;
        private readonly IAssetLoader _assetLoader;

        [Inject]
        public GhostPartFactory(IAssetLoader assetLoader, GhostPartFactoryConfig config)
        {
            _assetLoader = assetLoader;
            _config = config;
        }

        public async UniTask<GhostPartView> CreateFromToken(TokenRuntime token) =>
            await GetOrCreatePart(token.Part, token.GhostType);

        private async UniTask<GhostPartView> GetOrCreatePart(PartType part, GhostType ghostType)
        {
            var partConfig =
                _config
                    .partConfigs.FirstOrDefault(config => config.ghostType == ghostType)?
                    .parts.FirstOrDefault(p => p.partType == part);
            
            if (partConfig != null)
                return await _assetLoader.InstantiateAsync<GhostPartView>(partConfig.partReference);

            Debug.LogError("There is no config for such part type and ghost type combination");
            return null;
        }
    }
}