using System.Threading.Tasks;
using App.Services.Path.Features;
using Cysharp.Threading.Tasks;

namespace App.Services.Path
{
    public interface IPathService
    {
        UniTask<CreatePathFeature> CreateDragFeature();
    }
}