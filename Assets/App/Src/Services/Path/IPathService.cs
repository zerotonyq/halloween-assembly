using System.Threading.Tasks;
using Cysharp.Threading.Tasks;

namespace App.Services.Path
{
    public interface IPathService
    {
        UniTask<PathMarker> GetMarker();
    }
}