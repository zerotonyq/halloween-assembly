using System.Collections.Generic;
using App.Services.Ghosts.Assembly.Release;
using App.Services.Ghosts.Factory;
using App.Services.Ghosts.Views;
using App.Services.Movement.Features;
using App.Services.Path.Features;
using App.Services.Tokens.Entity;
using App.Services.Tokens.Views;
using UnityEngine;

namespace App.Services.Ghosts.Assembly
{
    public class GhostAssemblyMachineView : MonoBehaviour
    {
        [SerializeField] private TokenConsumePlace tokenConsumePlace;
        [SerializeField] private CreateGhostButton createGhostButton;
        [SerializeField] private List<ReleasePlaceView> releasePlaces;
        private IGhostFactory _ghostsFactory;

        public void Construct(IGhostFactory ghostsFactory)
        {
            tokenConsumePlace.Construct(this);
            createGhostButton.Construct(this);
            
            foreach (var place in releasePlaces)
                place.Construct(this);
            
            _ghostsFactory = ghostsFactory;
        }

        public bool TryAdd(TokenRuntime token) => _ghostsFactory.AddTokenToAssembly(token);

        public void TryCreate() => _ghostsFactory.StartCreation();

        public void Release(Vector3 position)
        {
            var ghost = _ghostsFactory.CompleteCreation();

            if (ghost == null)
                return;
            
            ghost.View.transform.position = position;
            ghost.Activate();
        }
    }
}