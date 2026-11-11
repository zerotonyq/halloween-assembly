using App.Common.AssetLoader;
using App.Services._Base;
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

        public async UniTask<PathMarker> GetMarker()
        {
            var pathMarker = new PathMarker();

            pathMarker.Construct(await _assetLoader.InstantiateAsync<PathMarkerView>(_config.markerReference));
            
            return pathMarker;
        }
    }
}