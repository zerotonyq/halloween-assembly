using System.Collections.Generic;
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
        private readonly PathFinder _pathFinder;

        [Inject]
        public PathService(
            IAssetLoader assetLoader,
            PathServiceConfig config,
            ISceneContainer sceneContainer)
        {
            _assetLoader = assetLoader;
            _config = config;
            _pathFinder = new PathFinder();
            _pathFinder.Setup(sceneContainer.Graph.Nodes);
        }

        public Vector3 GetClosestPositionOnGraph(Vector3 position) => _pathFinder.GetClosestPositionOnGraph(position);

        public Stack<Vector3> FindPath(Vector3 start, Vector3 end)
        {
            var closestPositionToStart = _pathFinder.GetClosestPositionOnGraph(start);
            var closestPositionToEnd = _pathFinder.GetClosestPositionOnGraph(end);

            return _pathFinder.FindPath(closestPositionToStart, closestPositionToEnd);
        }

        public async UniTask<CreatePathFeature> CreatePathFeature()
        {
            var createPathFeature =
                new CreatePathFeature(
                    await _assetLoader.InstantiateAsync<PathTargetMarkerView>(_config.markerReference),
                    this);

            return createPathFeature;
        }
    }
}