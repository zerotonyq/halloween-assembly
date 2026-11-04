using Cysharp.Threading.Tasks;

namespace App.Services._Base
{
    public interface IGameService
    {
        UniTask InitializeAsync()
        {
            return UniTask.CompletedTask;
        }

        UniTask StartAsync()
        {
            return UniTask.CompletedTask;
        }
    }
}