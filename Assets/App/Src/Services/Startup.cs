using System.Collections.Generic;
using App.Services._Base;
using Cysharp.Threading.Tasks;
using Zenject;

namespace App.Services
{
    public class Startup : IInitializable
    {
        [Inject] private List<IGameService> _gameServices;
        
        public void Initialize() => StartupAsync().Forget();

        private async UniTaskVoid StartupAsync()
        {
            await InitializeServices();
            await StartServicesAsync();
        }

        private async UniTask InitializeServices()
        {
            foreach (var gameService in _gameServices) 
                await gameService.InitializeAsync();
        }

        private async UniTask StartServicesAsync()
        {
            foreach (var gameService in _gameServices) 
                await gameService.StartAsync();
        }
    }
}