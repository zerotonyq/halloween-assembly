using App.Common;
using App.Services._Base;
using App.Services.Tokens._Base;
using App.Services.Tokens.Config;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace App.Services.Tokens
{
    public class TokenService : IGameService, ITokenService
    {
        [Inject] private TokenServiceConfig _config;
        private TokenView _viewPrefab;

        public async UniTask InitializeAsync()
        {
            _viewPrefab = (await Addressables.LoadAssetAsync<GameObject>(_config.tokenViewReference))
                .GetComponent<TokenView>();
            Create();
        }

        public TokenRuntime Create()
        {
            var view = Object.Instantiate(_viewPrefab);

            var ghostTypeConfig = _config.ghostTypes[0];
            var partTypeConfig = _config.partTypes[0];

            view.Construct(partTypeConfig.icon, ghostTypeConfig.icon);

            var token = new TokenRuntime(
                ghostTypeConfig.ghost,
                partTypeConfig.part,
                new ValueWithOperation(10, OperationType.Add),
                view);

            return token;
        }
    }
}