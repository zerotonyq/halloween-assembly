using App.Services.Ghosts.Assembly;
using App.Services.Tokens.Entity;
using UnityEngine;

namespace App.Services.Tokens.Views
{
    [RequireComponent(typeof(Collider2D))]
    public class TokenConsumePlace : MonoBehaviour
    {
        private GhostAssemblyMachineView _assemblyMachineView;

        public void Construct(GhostAssemblyMachineView ghostAssemblyMachineView) => _assemblyMachineView = ghostAssemblyMachineView;

        public bool Consume(TokenRuntime token) => _assemblyMachineView.TryAdd(token);
    }
}