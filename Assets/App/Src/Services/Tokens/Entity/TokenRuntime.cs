using System;
using System.Numerics;
using App.Common;
using App.Services.Ghosts.Core.Types;
using App.Services.Tokens.Storage;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Vector2 = UnityEngine.Vector2;

namespace App.Services.Tokens.Entity
{
    public class TokenRuntime
    {
        public TokenView View { get; private set; }
        public GhostType GhostType { get; private set; }
        public PartType Part { get; private set; }
        public ValueWithOperation Scare { get; private set; }
        public TokenState State { get; private set; }

        private readonly ITokenStorage _tokenStorage;

        public TokenRuntime(
            GhostType ghostType, 
            PartType part, 
            ValueWithOperation scare, 
            TokenView view, 
            ITokenStorage tokenStorage)
        {
            _tokenStorage = tokenStorage;
            GhostType = ghostType;
            Part = part;
            Scare = scare;
            View = view;
            View.Clicked += Store;
        }

        public void Activate() => View.Activate();

        public void Deactivate() => View.Deactivate();
        
        public void Store() => StoreAsync().Forget();

        private async UniTask StoreAsync()
        {
            if (State == TokenState.Stored)
                return;

            View.MakeStored();
            await _tokenStorage.AddToken(this);
            State = TokenState.Stored;
        }

        public void PlaceToScene(Vector2? position = null)
        {
            if (State == TokenState.PlacedToScene)
                return;
            
            View.PlaceToScene(position);
            State = TokenState.PlacedToScene;
        }

        public bool TryUse()
        {
            var place = View.TryFindConsumePlace();
            
            return place && place.Consume(this);
        }
    }

    public enum TokenState
    {
        None,
        PlacedToScene,
        Stored
    }
}