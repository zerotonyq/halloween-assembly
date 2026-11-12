using App.Services.Tokens.Entity;

namespace App.Services.Ghosts.Factory
{
    public interface IGhostFactory
    {
        bool AddTokenToAssembly(TokenRuntime token);
        void StartCreation();
        Ghost CompleteCreation();
    }
}