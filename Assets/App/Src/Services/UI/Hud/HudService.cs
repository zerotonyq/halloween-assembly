using App.Common.AssetLoader;
using App.Services._Base;
using App.Services.Souls;
using Cysharp.Threading.Tasks;

namespace App.Services.UI.Hud
{
    public class HudService : IGameService
    {
        private readonly HudServiceConfig _hudServiceConfig;
        private readonly SoulService _soulService;
        private readonly IAssetLoader _assetLoader;
        private HudContainer _container;

        public HudService(HudServiceConfig hudServiceConfig,  SoulService soulService, IAssetLoader assetLoader)
        {
            _hudServiceConfig = hudServiceConfig;
            _soulService = soulService;
            _assetLoader = assetLoader;
        }

        public async UniTask InitializeAsync()
        {
            _container = await _assetLoader.InstantiateAsync<HudContainer>(_hudServiceConfig.hudReference);
            _soulService.Changed += _container.ChangeSoulCount;
        }
    }
}