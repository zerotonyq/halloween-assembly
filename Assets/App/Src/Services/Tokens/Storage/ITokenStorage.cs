using App.Services.Tokens.Entity;
using Cysharp.Threading.Tasks;

namespace App.Services.Tokens.Storage
{
    public interface ITokenStorage
    {
        UniTask AddToken(TokenRuntime token);
    }
}