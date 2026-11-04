using App.Services._Base;
using Cysharp.Threading.Tasks;

namespace App.Services.Input
{
    public class PlayerInputService : IGameService
    {
        public PlayerInputActions PlayerInputActions { get; private set; } = new();

        public UniTask InitializeAsync()
        {
            PlayerInputActions.Enable();
            return UniTask.CompletedTask;
        }
    }
}