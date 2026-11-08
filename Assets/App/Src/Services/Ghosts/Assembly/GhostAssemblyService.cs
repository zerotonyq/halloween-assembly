using System.Collections.Generic;
using App.Common.AssetLoader;
using App.Common.SceneContainer;
using App.Services._Base;
using App.Services.Ghosts.Assembly.Parts;
using App.Services.Ghosts.Assembly.Views;
using App.Services.Ghosts.Entity;
using App.Services.Tokens.Entity;
using Cysharp.Threading.Tasks;
using Zenject;

namespace App.Services.Ghosts.Assembly
{
    public class GhostAssemblyService : IGameService, IGhostAssemblyService
    {
        private GhostAssembly _current;
        private readonly GhostAssemblyView _view;
        private readonly GhostAssemblyServiceConfig _config;
        private readonly IAssetLoader _assetLoader;
        private readonly GhostPartFactory _partFactory;
        private readonly Queue<Ghost> _pool = new();

        [Inject]
        public GhostAssemblyService(
            ISceneContainer sceneContainer,
            GhostAssemblyServiceConfig config,
            IAssetLoader assetLoader,
            GhostPartFactory partFactory)
        {
            _config = config;
            _assetLoader = assetLoader;
            _partFactory = partFactory;
            _view = sceneContainer.GhostAssemblyMahcine;
            _view.Construct(this);
            _current = new();
        }

        public async UniTask InitializeAsync() => await FillPool();

        public void StartCreation()
        {
            if (!_current.Check())
                return;

            Create().Forget();
        }

        public async UniTask Create()
        {
            var ghost = await GetOrCreateGhost();
            ghost.Reset();
            await ConstructGhostFromCurrentAssembly(ghost);
            ghost.Activate();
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
                _pool.Enqueue(ghost);
            }
        }

        public bool AddTokenToAssembly(TokenRuntime token) => _current.AddToken(token);

        private async UniTask<Ghost> GetOrCreateGhost()
        {
            if (_pool.TryDequeue(out var item))
                return item;

            var ghostView = await _assetLoader.InstantiateAsync<GhostView>(_config.ghostViewReference);

            return new Ghost(ghostView);
        }
    }
}