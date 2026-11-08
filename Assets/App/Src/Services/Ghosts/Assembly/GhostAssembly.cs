using System.Collections.Generic;
using System.Linq;
using App.Services.Ghosts.Core.Types;
using App.Services.Tokens.Entity;

namespace App.Services.Ghosts.Assembly
{
    public class GhostAssembly
    {
        private Dictionary<PartType, TokenRuntime> _tokens = new();
        public bool AddToken(TokenRuntime token) => _tokens.TryAdd(token.Part, token);
        
        public void Reset() => _tokens.Clear();

        public bool Check() => _tokens.Count != 0;

        public List<TokenRuntime> GetTokens() => _tokens.Values.ToList();
    }
}