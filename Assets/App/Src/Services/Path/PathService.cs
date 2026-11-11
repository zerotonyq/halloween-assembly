using System.Linq;
using App.Core.AssetLoader;
using App.Core.SceneContainer;
using App.Services._Base;
using App.Services.Path.Features;
using App.Services.Path.Views;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace App.Services.Path
{
    public class PathService : IGameService, IPathService
    {
        private readonly IAssetLoader _assetLoader;
        private readonly PathServiceConfig _config;
        private readonly ISceneContainer _sceneContainer;
        private readonly PathRootView _pathRoot;

        [Inject]
        public PathService(
            IAssetLoader assetLoader,
            PathServiceConfig config,
            ISceneContainer sceneContainer)
        {
            _assetLoader = assetLoader;
            _config = config;
            _sceneContainer = sceneContainer;
            _pathRoot = sceneContainer.PathRoot;
        }

        public Vector3 GetClosestPoint(Vector3 position)
        {
            var minDistanceSqrMagnitude = float.MaxValue;
            var candidate = _pathRoot.PathMarkers[0];
            foreach (var marker in _pathRoot.PathMarkers)
            {
                if (!((position - marker.transform.position).sqrMagnitude <
                      minDistanceSqrMagnitude * minDistanceSqrMagnitude)) continue;
                
                minDistanceSqrMagnitude = (position - marker.transform.position).sqrMagnitude;
                candidate = marker;
            }

            return candidate.transform.position;
        }

        public async UniTask<CreatePathFeature> CreateDragFeature()
        {
            var createPathFeature =
                new CreatePathFeature(await _assetLoader.InstantiateAsync<PathMarkerView>(_config.markerReference),
                    this);

            return createPathFeature;
        }
    }
}