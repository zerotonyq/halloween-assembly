using UnityEngine;

namespace App.Services.Graveyard.Entity
{
    public class GraveRuntime
    {
        public GraveRuntime(IGraveView view) => View = view;
        public IGraveView View { get; }

        public void Activate() => View.Activate();

        public void Deactivate() => View.Deactivate();

        public void MoveTo(Vector2 position) => View.MoveTo(position);
    }
}