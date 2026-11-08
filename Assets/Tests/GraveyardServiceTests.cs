using System;
using System.Threading.Tasks;
using App.Common.AssetLoader;
using App.Common.SceneContainer;
using App.Services.Graveyard;
using App.Services.Graveyard.Entity;
using App.Services.Souls;
using App.Services.Tokens;
using App.Services.Tokens.Factory;
using Cysharp.Threading.Tasks;
using NSubstitute;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Tests
{
    public class GraveyardServiceTests
    {
        private GraveyardServiceConfig _config;
        private IAssetLoader _loader;
        private SoulService _soulService;
        private ITokenFactory _tokenFactory;
        private ISceneContainer _sceneContainer;

        [Test]
        public void Constructor_AllFields_Succeed()
        {
            CreateDependencies();
            var service = new GraveyardService(_loader, _config, _soulService, _tokenFactory, _sceneContainer);

            Assert.That(service, Is.Not.Null);
        }

        [Test]
        public void Initialize_Succeed()
        {
            CreateDependencies();
            var service = new GraveyardService(_loader, _config, _soulService, _tokenFactory, _sceneContainer);

            _loader
                .InstantiateAsync<IGraveView>(Arg.Any<AssetReferenceGameObject>())
                .ReturnsForAnyArgs(UniTask.FromResult<IGraveView>(new FakeGraveView()));

            Assert.DoesNotThrowAsync(async () => await service.InitializeAsync());
        }

        [Test]
        public async Task Initialize_PlacedGraves_Succeed()
        {
            CreateDependencies();
            var service = new GraveyardService(_loader, _config, _soulService, _tokenFactory, _sceneContainer);

            _config.startPlacesCount = 5;

            _loader
                .InstantiateAsync<IGraveView>(Arg.Any<AssetReferenceGameObject>())
                .ReturnsForAnyArgs(UniTask.FromResult<IGraveView>(new FakeGraveView()));

            await service.InitializeAsync();

            Assert.That(service.CurrentGraveCount == 5);
        }

        [Test]
        public async Task PlaceGrave_PlaceOneToFullGraveyard_CountStayed()
        {
            CreateDependencies();

            var service = new GraveyardService(_loader, _config, _soulService, _tokenFactory, _sceneContainer);

            _config.startPlacesCount = 5;

            _loader
                .InstantiateAsync<IGraveView>(Arg.Any<AssetReferenceGameObject>())
                .ReturnsForAnyArgs(UniTask.FromResult<IGraveView>(new FakeGraveView()));

            await service.InitializeAsync();
            await service.PlaceGraveAsync();

            Assert.That(service.CurrentGraveCount == _config.startPlacesCount);
        }

        [Test]
        public async Task DigGrave_CountDecremented()
        {
            CreateDependencies();
            var service = new GraveyardService(_loader, _config, _soulService, _tokenFactory, _sceneContainer);

            _config.startPlacesCount = 1;

            var grave = new FakeGraveView();

            _loader
                .InstantiateAsync<IGraveView>(Arg.Any<AssetReferenceGameObject>())
                .ReturnsForAnyArgs(UniTask.FromResult<IGraveView>(grave));

            await service.InitializeAsync();

            service.DigGrave(grave);

            Assert.That(service.CurrentGraveCount == _config.startPlacesCount - 1);
        }

        private void CreateDependencies()
        {
            _loader = Substitute.For<IAssetLoader>();
            _config = Substitute.For<GraveyardServiceConfig>();
            _soulService = Substitute.For<SoulService>();
            _tokenFactory = Substitute.For<ITokenFactory>();
            _sceneContainer = Substitute.For<ISceneContainer>();
        }
    }

    public class FakeGraveView : IGraveView
    {
        public event Action Clicked;

        public Vector2 Position { get; }

        public void Deactivate()
        {
        }

        public void Activate()
        {
        }

        public void MoveTo(Vector2 position)
        {
        }
    }
}