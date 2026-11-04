using App.Services.Tokens.Entity;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace App.Services.Tokens
{
    public interface ITokenService
    {
        UniTask<TokenRuntime> CreateAsync(Vector2 position);
    }
}