using System.Collections.Generic;
using System.Threading.Tasks;
using App.Common.Features.Views;
using App.Core.AssetLoader;
using App.Core.Pool;
using App.Core.SceneContainer;
using App.Services._Base;
using App.Services.Ghosts.Assembly;
using App.Services.Ghosts.Features.Handlers;
using App.Services.Ghosts.Parts;
using App.Services.Ghosts.Views;
using App.Services.Movement.Features;
using App.Services.Path;
using App.Services.Tokens.Entity;
using Cysharp.Threading.Tasks;
using Zenject;

namespace App.Services.Ghosts.Factory
{
    public class GhostFactory : IGameService, IGhostFactory
    {
        private readonly GhostAssembly _current;
        private readonly GhostFactoryConfig _config;
        private readonly IAssetLoader _assetLoader;
        private readonly GhostPartFactory _partFactory;
        private readonly IPathService _pathService;
        private readonly Pool<Ghost> _pool;

        [Inject]
        public GhostFactory(
            ISceneContainer sceneContainer,
            GhostFactoryConfig config,
            IAssetLoader assetLoader,
            GhostPartFactory partFactory,
            IPathService pathService,
            Pool<Ghost> pool)
        {
            _pool = pool;
            _config = config;
            _assetLoader = assetLoader;
            _partFactory = partFactory;
            _pathService = pathService;
            
            var machineView = sceneContainer.GhostAssemblyMahcine;
            machineView.Construct(this);
            _current = new(machineView);
        }

        public async UniTask InitializeAsync() => await FillPool();

        public bool AddTokenToAssembly(TokenRuntime token) => _current.AddToken(token);

        public void StartCreation()
        {
            if (_current.Empty())
                return;

            CreateAsync().Forget();
        }

        private async UniTask CreateAsync()
        {
            var ghost = await GetOrCreateGhost();
            ghost.ToDefaults();
            
            await ConstructGhostFromCurrentAssembly(ghost);
            
            await AddFeaturesToGhost(ghost);

            _current.View.Release(ghost);
            _current.Reset();
        }

        private async UniTask ConstructGhostFromCurrentAssembly(Ghost ghost)
        {
            foreach (var token in _current.GetTokens())
            {
                var part = await _partFactory.CreateFromToken(token);
                ghost.AddPart(part);
            }
        }

        private async UniTask FillPool()
        {
            for (var i = 0; i < _config.poolCount; i++)
            {
                var ghost = await GetOrCreateGhost();
                ghost.Deactivate();
                _pool.Put(ghost);
            }
        }

        private async UniTask<Ghost> GetOrCreateGhost()
        {
            var ghost = _pool.Get() ?? await CreateGhost();

            return ghost;
        }

        private async UniTask<Ghost> CreateGhost()
        {
            var ghostView = await _assetLoader.InstantiateAsync<GhostView>(_config.ghostViewReference);
            return new Ghost(ghostView);
        }

        private async UniTask AddFeaturesToGhost(Ghost ghost)
        {
            var interactionView = ghost.Features.GetView<InteractionView>(ghost.View.gameObject);
            var pathDragFeature = await _pathService.CreateDragFeature();
            
            var createPathFeatureHandler = new CreatePathFeatureHandler(interactionView, pathDragFeature);
            ghost.Features.Add(createPathFeatureHandler);

            var movementFeatureHandler = new MovementFeatureHandler(ghost.View.transform);
            ghost.Features.Add(movementFeatureHandler);
            
        }
    }
}