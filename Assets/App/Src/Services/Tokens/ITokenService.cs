using App.Services.Tokens._Base;

namespace App.Services.Tokens
{
    public interface ITokenService
    {
        TokenRuntime Create();
    }
}