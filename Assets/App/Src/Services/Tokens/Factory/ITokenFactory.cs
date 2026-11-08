using App.Services.Tokens.Entity;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace App.Services.Tokens.Factory
{
    public interface ITokenFactory
    {
        UniTask<TokenRuntime> CreateAsync(Vector2 position);
    }
}