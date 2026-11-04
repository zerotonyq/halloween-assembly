using App.Common;
using App.Common.AssetLoader;
using App.Services._Base;
using App.Services.Tokens.Config;
using App.Services.Tokens.Entity;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace App.Services.Tokens
{
    public class TokenService : IGameService, ITokenService
    {
        private readonly TokenServiceConfig _config;
        private readonly IAssetLoader _assetLoader;

        [Inject]
        public TokenService(TokenServiceConfig config, IAssetLoader assetLoader)
        {
            _config = config;
            _assetLoader = assetLoader;
        }

        public async UniTask InitializeAsync() => await _assetLoader.LoadAsync<TokenView>(_config.tokenViewReference);
        
        public async UniTask<TokenRuntime> CreateAsync(Vector2 position)
        {
            var view = await _assetLoader.InstantiateAsync<TokenView>(_config.tokenViewReference);

            var ghostTypeConfig = _config.ghostTypes[0];
            var partTypeConfig = _config.partTypes[0];

            view.Construct(partTypeConfig.icon, ghostTypeConfig.icon, position);

            var token = new TokenRuntime(
                ghostTypeConfig.ghost,
                partTypeConfig.part,
                new ValueWithOperation(10, OperationType.Add),
                view);
            
            return token;
        }
    }
}