using App.Services.Tokens.Entity;

namespace App.Services.Ghosts.Assembly
{
    public interface IGhostAssemblyService
    {
        bool AddTokenToAssembly(TokenRuntime token);
        void StartCreation();
    }
}