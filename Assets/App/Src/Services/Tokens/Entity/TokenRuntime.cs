using App.Common;
using App.Services.Ghosts.Core.Types;

namespace App.Services.Tokens.Entity
{
    public class TokenRuntime
    {
        public TokenView View { get; private set; }
        public GhostType GhostType { get; private set; }
        public PartType Part { get; private set; }
        public ValueWithOperation Scare { get; private set; }

        public TokenRuntime(GhostType ghostType, PartType part, ValueWithOperation scare, TokenView view)
        {
            GhostType = ghostType;
            Part = part;
            Scare = scare;
            View = view;
            View.StartFloating();
        }
    }
}