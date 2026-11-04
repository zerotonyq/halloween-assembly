using System.Threading.Tasks;
using App.Common.AssetLoader;
using App.Services.Graveyard;
using App.Services.Graveyard.Entity;
using Cysharp.Threading.Tasks;
using NSubstitute;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Tests
{
    public class GraveyardServiceTests
    {
        [Test]
        public void Constructor_AllFields_Succeed()
        {
            var loader = Substitute.For<IAssetLoader>();
            var config = Substitute.For<GraveyardServiceConfig>();
            
            var service = new GraveyardService(loader, config);
            
            Assert.That(service, Is.Not.Null);
        }

        [Test]
        public void Initialize_Succeed()
        {
            var loader = Substitute.For<IAssetLoader>();
            var config = Substitute.For<GraveyardServiceConfig>();
            
            loader
                .InstantiateAsync<IGraveView>(Arg.Any<AssetReferenceGameObject>())
                .ReturnsForAnyArgs(UniTask.FromResult<IGraveView>(new FakeGraveView()));
            
            var service = new GraveyardService(loader, config);
            Assert.DoesNotThrowAsync(async () => await service.InitializeAsync());
        }

        [Test]
        public async Task Initialize_PlacedGraves_Succeed()
        {
            var loader = Substitute.For<IAssetLoader>();
            var config = Substitute.For<GraveyardServiceConfig>();
            
            config.startPlacesCount = 5;
            
            loader
                .InstantiateAsync<IGraveView>(Arg.Any<AssetReferenceGameObject>())
                .ReturnsForAnyArgs(UniTask.FromResult<IGraveView>(new FakeGraveView()));
            
            var service = new GraveyardService(loader, config);
            await service.InitializeAsync();
            
            Assert.That(service.CurrentGraveCount == 5);
        }
        
        [Test]
        public async Task PlaceGrave_PlaceOneToFullGraveyard_CountStayed()
        {
            var loader = Substitute.For<IAssetLoader>();
            var config = Substitute.For<GraveyardServiceConfig>();
            
            config.startPlacesCount = 5;
            
            loader
                .InstantiateAsync<IGraveView>(Arg.Any<AssetReferenceGameObject>())
                .ReturnsForAnyArgs(UniTask.FromResult<IGraveView>(new FakeGraveView()));
            
            var service = new GraveyardService(loader, config);
            await service.InitializeAsync();

            await service.PlaceGraveAsync();
            
            Assert.That(service.CurrentGraveCount == config.startPlacesCount);
        }
        
        [Test]
        public async Task DigGrave_CountDecremented()
        {
            var loader = Substitute.For<IAssetLoader>();
            var config = Substitute.For<GraveyardServiceConfig>();
            
            config.startPlacesCount = 1;
            var grave = new FakeGraveView();
            
            loader
                .InstantiateAsync<IGraveView>(Arg.Any<AssetReferenceGameObject>())
                .ReturnsForAnyArgs(UniTask.FromResult<IGraveView>(grave));
            
            var service = new GraveyardService(loader, config);
            await service.InitializeAsync();

            service.DigGrave(grave);
            
            Assert.That(service.CurrentGraveCount == config.startPlacesCount - 1);
        }
    }

    public class FakeGraveView : IGraveView
    {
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