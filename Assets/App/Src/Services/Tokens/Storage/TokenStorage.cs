using System.Collections.Generic;
using App.Core.AssetLoader;
using App.Core.SceneContainer;
using App.Services._Base;
using App.Services.Input.Mouse;
using App.Services.Tokens.Entity;
using Cysharp.Threading.Tasks;
using Zenject;

namespace App.Services.Tokens.Storage
{
    public class TokenStorage : ITokenStorage, IGameService
    {
        private readonly TokenStorageConfig _config;
        private readonly IAssetLoader _assetLoader;
        private readonly Queue<TokenStorageCellView> _cellPool = new();
        private readonly TokenStorageView _tokenStorageView;

        [Inject]
        public TokenStorage(ISceneContainer sceneContainer, TokenStorageConfig config, IAssetLoader assetLoader, CameraMouseInputService mouseInputService)
        {
            _config = config;
            _assetLoader = assetLoader;
            _tokenStorageView = sceneContainer.TokenStorageView;
            _tokenStorageView.Construct(this);
            mouseInputService.ZoomUpdated += OnZoomUpdated;
        }

        private void OnZoomUpdated() => _tokenStorageView.UpdateAnchor();

        public async UniTask InitializeAsync() => await FillCellPool(_config.startCellCount);

        private async UniTask FillCellPool(int count)
        {
            for (var i = 0; i < count; i++)
            {
                var cell = await GetOrCreateCell();
                AddCellToPool(cell);
                await UniTask.Delay(100);
            }
        }

        private void AddCellToPool(TokenStorageCellView view)
        {
            _cellPool.Enqueue(view);
            view.gameObject.SetActive(false);
        }

        private async UniTask<TokenStorageCellView> GetOrCreateCell()
        {
            if (_cellPool.TryDequeue(out var item))
                return item;

            var cell = await _assetLoader.InstantiateAsync<TokenStorageCellView>(_config.tokenStorageCellViewReference);
            cell.Construct(_tokenStorageView);
            return cell;
        }

        public async UniTask AddToken(TokenRuntime token)
        {
            var cell = await GetOrCreateCell();
            cell.gameObject.SetActive(true);
            cell.AttachToken(token);
            _tokenStorageView.AddCell(cell);
        }

        public void RemoveToken(TokenStorageCellView currentCell)
        {
            AddCellToPool(currentCell);
            currentCell.DetachToken();
        }
    }
}