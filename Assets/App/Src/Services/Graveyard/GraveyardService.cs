using System.Collections.Generic;
using System.Linq;
using App.Common.AssetLoader;
using App.Services._Base;
using App.Services.Graveyard.Entity;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace App.Services.Graveyard
{
    public class GraveyardService : IGameService
    {
        public int CurrentGraveCount => _places.Count(a => !a.Empty);
        
        private readonly GraveyardServiceConfig _config;
        private readonly IAssetLoader _assetLoader;
        private readonly List<GravePlace> _places = new();
        private readonly Queue<GraveRuntime> _gravesPool = new();
        private Vector2 _startPoint;

        [Inject]
        public GraveyardService(IAssetLoader assetLoader, GraveyardServiceConfig config)
        {
            _assetLoader = assetLoader;
            _config = config;
        }

        public async UniTask InitializeAsync()
        {
            _startPoint = _config.startPointPosition;

            await FillGravesPool(_config.startPlacesCount);

            await FillPlaces();
        }

        public async UniTask PlaceGraveAsync()
        {
            foreach (var place in _places.Where(place => place.Empty))
            {
                place.SetGrave(await GetOrCreateGrave());
                place.Grave.Activate();
            }
        }

        public void DigGrave(IGraveView grave)
        {
            var place = _places.Find(a => a.Grave.View == grave);

            if (place == null)
                return;

            place.Grave.Deactivate();
            
            _gravesPool.Enqueue(place.Grave);
            
            place.Grave = null;
        }

        private async UniTask FillPlaces()
        {
            for (var i = 0; i < _config.startPlacesCount; i++)
            {
                _places.Add(new GravePlace(_startPoint - i * Vector2.right));
                await PlaceGraveAsync();
            }
        }

        private async UniTask FillGravesPool(int count)
        {
            for (var i = 0; i < count; i++)
            {
                var runtime = await GetOrCreateGrave();
                runtime.Deactivate();
                _gravesPool.Enqueue(runtime);
                await UniTask.Delay(1000);
            }
        }

        private async UniTask<GraveRuntime> GetOrCreateGrave()
        {
            if (_gravesPool.TryDequeue(out var item))
                return item;
            
            var view = await _assetLoader.InstantiateAsync<IGraveView>(_config.graveViewReference);
            return new GraveRuntime(view);
        }
    }

    internal class GravePlace
    {
        public Vector2 Position;
        public GraveRuntime Grave;
        public bool Empty => Grave == null;

        public GravePlace(Vector2 position) => Position = position;

        public void SetGrave(GraveRuntime graveRuntime)
        {
            Grave = graveRuntime;
            Grave.MoveTo(Position);
        }
    }
}