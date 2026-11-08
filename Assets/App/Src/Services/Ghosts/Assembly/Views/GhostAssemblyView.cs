using App.Services.Tokens.Entity;
using UnityEngine;

namespace App.Services.Ghosts.Assembly.Views
{
    public class GhostAssemblyView : MonoBehaviour
    {
        [SerializeField] private TokenConsumePlace tokenConsumePlace;
        [SerializeField] private CreateGhostButton createGhostButton;
        private IGhostAssemblyService _ghostsAssemblyService;

        public void Construct(IGhostAssemblyService ghostsAssemblyService)
        {
            tokenConsumePlace.Construct(this);
            createGhostButton.Construct(this);
            
            _ghostsAssemblyService = ghostsAssemblyService;
        }

        public bool TryAdd(TokenRuntime token) => _ghostsAssemblyService.AddTokenToAssembly(token);

        public void TryCreate() => _ghostsAssemblyService.StartCreation();
    }
}