using System.Linq;
using App.Common.AssetLoader;
using App.Core.Pool;
using App.Services._Base;
using App.Services.Ghosts.Enums;
using App.Services.Ghosts.Parts.Enums;
using App.Services.Ghosts.Parts.Views;
using App.Services.Tokens.Entity;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace App.Services.Ghosts.Parts
{
    public class GhostPartFactory : IGameService
    {
        private readonly GhostPartFactoryConfig _config;
        private readonly KeyedPool<(GhostType, PartType), GhostPartView> _pool;
        private readonly IAssetLoader _assetLoader;

        [Inject]
        public GhostPartFactory(
            IAssetLoader assetLoader,
            GhostPartFactoryConfig config,
            KeyedPool<(GhostType, PartType), GhostPartView> pool)
        {
            _assetLoader = assetLoader;
            _config = config;
            _pool = pool;
        }

        public async UniTask<GhostPartView> CreateFromToken(TokenRuntime token)
        {
            var view = _pool.Get((token.GhostType, token.Part));
            
            if(!view)
                view = await CreatePart(token);
            
            view.BackToPoolRequested += OnViewBackToPoolRequested;

            return view;
        }

        private async UniTask<GhostPartView> CreatePart(TokenRuntime token)
        {
            var config = GetPartConfig(token.Part, token.GhostType);

            if (config == null)
            {
                Debug.LogError("There is no config for such part type and ghost type combination");
                return null;
            }

            return await _assetLoader.InstantiateAsync<GhostPartView>(config.partReference);
        }

        private GhostPartConfig GetPartConfig(PartType partType, GhostType ghostType) => _config
            .partConfigs.FirstOrDefault(config => config.ghostType == ghostType)?
            .parts.FirstOrDefault(p => p.partType == partType);


        private void OnViewBackToPoolRequested(GhostPartView view)
        {
            view.BackToPoolRequested -= OnViewBackToPoolRequested;
            _pool.Put((view.GhostType, view.PartType), view);
        }
    }
}