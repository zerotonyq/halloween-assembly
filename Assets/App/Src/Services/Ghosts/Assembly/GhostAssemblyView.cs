using App.Services.Ghosts.Factory;
using App.Services.Ghosts.Views;
using App.Services.Movement.Features;
using App.Services.Tokens.Entity;
using App.Services.Tokens.Views;
using UnityEngine;

namespace App.Services.Ghosts.Assembly
{
    public class GhostAssemblyView : MonoBehaviour
    {
        [SerializeField] private TokenConsumePlace tokenConsumePlace;
        [SerializeField] private CreateGhostButton createGhostButton;
        [SerializeField] private Transform releasePlace;
        private IGhostFactory _ghostsFactory;

        public void Construct(IGhostFactory ghostsFactory)
        {
            tokenConsumePlace.Construct(this);
            createGhostButton.Construct(this);
            
            _ghostsFactory = ghostsFactory;
        }

        public bool TryAdd(TokenRuntime token) => _ghostsFactory.AddTokenToAssembly(token);

        public void TryCreate() => _ghostsFactory.StartCreation();

        public void Release(Ghost ghost)
        {
            ghost.Features.Get<MovementFeatureHandler>().Move(releasePlace.position);
            ghost.Activate();
        }
    }
}