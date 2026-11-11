using App.Core.AssetLoader;
using App.Services._Base;
using App.Services.Path.Features;
using App.Services.Path.Views;
using Cysharp.Threading.Tasks;
using Zenject;

namespace App.Services.Path
{
    public class PathService : IGameService, IPathService
    {
        private readonly IAssetLoader _assetLoader;
        private readonly PathServiceConfig _config;

        [Inject]
        public PathService(IAssetLoader assetLoader, PathServiceConfig config)
        {
            _assetLoader = assetLoader;
            _config = config;
        }

        public async UniTask<CreatePathFeature> CreateDragFeature()
        {
            var createPathFeature =
                new CreatePathFeature(await _assetLoader.InstantiateAsync<PathMarkerView>(_config.markerReference));

            return createPathFeature;
        }
    }
}