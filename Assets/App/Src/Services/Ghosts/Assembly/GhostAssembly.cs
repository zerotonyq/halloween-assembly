using System.Collections.Generic;
using System.Linq;
using App.Services.Ghosts.Parts.Enums;
using App.Services.Tokens.Entity;

namespace App.Services.Ghosts.Assembly
{
    public class GhostAssembly
    {
        public readonly GhostAssemblyMachineView MachineView;
        private readonly Dictionary<PartType, TokenRuntime> _tokens = new();

        public GhostAssembly(GhostAssemblyMachineView machineView) => MachineView = machineView;

        public bool AddToken(TokenRuntime token) => _tokens.TryAdd(token.Part, token);
        
        public void Reset() => _tokens.Clear();

        public bool Empty() => _tokens.Count == 0;

        public List<TokenRuntime> GetTokens() => _tokens.Values.ToList();
    }
}