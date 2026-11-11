using App.Services.Ghosts.Assembly;
using App.Services.Tokens.Entity;
using UnityEngine;

namespace App.Services.Tokens.Views
{
    [RequireComponent(typeof(Collider2D))]
    public class TokenConsumePlace : MonoBehaviour
    {
        private GhostAssemblyView _assemblyView;

        public void Construct(GhostAssemblyView ghostAssemblyView) => _assemblyView = ghostAssemblyView;

        public bool Consume(TokenRuntime token) => _assemblyView.TryAdd(token);
    }
}