using App.Common;
using App.Common.AssetLoader;
using App.Services._Base;
using App.Services.Tokens.Config;
using App.Services.Tokens.Entity;
using App.Services.Tokens.Storage;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace App.Services.Tokens.Factory
{
    public class TokenFactory : IGameService, ITokenFactory
    {
        private readonly TokenServiceConfig _config;
        private readonly IAssetLoader _assetLoader;
        private readonly ITokenStorage _tokenStorage;

        [Inject]
        public TokenFactory(
            TokenServiceConfig config, 
            IAssetLoader assetLoader, 
            ITokenStorage tokenStorage)
        {
            _config = config;
            _assetLoader = assetLoader;
            _tokenStorage = tokenStorage;
        }

        public async UniTask InitializeAsync() => await _assetLoader.LoadAsync<TokenView>(_config.tokenViewReference);
        
        public async UniTask<TokenRuntime> CreateAsync(Vector2 position)
        {
            var view = await _assetLoader.InstantiateAsync<TokenView>(_config.tokenViewReference);

            var ghostTypeConfig = _config.ghostTypes[0];
            var partTypeConfig = _config.partTypes[Random.Range(0, _config.partTypes.Count)];

            view.Construct(partTypeConfig.icon, ghostTypeConfig.icon, _config.InteractLayerMask);

            var token = new TokenRuntime(
                ghostTypeConfig.ghost,
                partTypeConfig.part,
                new ValueWithOperation(10, OperationType.Add),
                view, 
                _tokenStorage);
            
            token.Activate();
            token.PlaceToScene(position);
            
            return token;
        }
    }
}