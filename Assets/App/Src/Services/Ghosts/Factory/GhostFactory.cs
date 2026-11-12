using App.Core.AssetLoader;
using App.Core.Pool;
using App.Core.SceneContainer;
using App.Services._Base;
using App.Services.Ghosts.Assembly;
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
        private readonly GhostAssembly _currentAssembly;
        private readonly GhostFactoryConfig _config;
        private readonly IAssetLoader _assetLoader;
        private readonly GhostPartFactory _partFactory;
        private readonly Pool<Ghost> _pool;
        private AssemblyStep _currentStep;
        private Ghost _result;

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

            var machineView = sceneContainer.GhostAssemblyMachine;
            machineView.Construct(this);
            _currentAssembly = new(machineView);
        }

        public async UniTask InitializeAsync()
        {
            _currentStep = AssemblyStep.Editing;
            await FillPool();
        }

        public bool AddTokenToAssembly(TokenRuntime token) => _currentAssembly.AddToken(token);

        public void StartCreation()
        {
            if (_currentAssembly.Empty() || _currentStep == AssemblyStep.Creating)
                return;

            _currentStep = AssemblyStep.Creating;
            CreateAsync().Forget();
        }

        private async UniTask CreateAsync()
        {
            var ghost = await GetOrCreateGhost();
            ghost.ToDefaults();
            
            await ConstructGhostFromCurrentAssembly(ghost);
            
            await AddFeaturesToGhost(ghost);

            _result = ghost;
            _currentStep = AssemblyStep.Created;
        }

        public Ghost CompleteCreation()
        {
            if (_result == null)
                return null;
            
            var result = _result;
            _currentAssembly.Reset();
            _result = null;
            _currentStep = AssemblyStep.Editing;
            return result;
        }

        private async UniTask ConstructGhostFromCurrentAssembly(Ghost ghost)
        {
            foreach (var token in _currentAssembly.GetTokens())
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
            var movementFeatureHandler = new MovementFeatureHandler(ghost.View.transform);
            ghost.Features.Add(movementFeatureHandler);
            
        }
    }

    public enum AssemblyStep
    {
        Editing,
        Creating,
        Created
    }
}