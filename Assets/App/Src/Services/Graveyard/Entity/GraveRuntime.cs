using UnityEngine;

namespace App.Services.Graveyard.Entity
{
    public class GraveRuntime
    {
        private readonly IGraveyardService _service;

        public GraveRuntime(IGraveView view, IGraveyardService service)
        {
            _service = service;
            View = view;
            View.Clicked += OnGraveViewClicked;
        }

        private void OnGraveViewClicked() => _service.DigGrave(View);

        public IGraveView View { get; }

        public void Activate() => View.Activate();

        public void Deactivate() => View.Deactivate();

        public void MoveTo(Vector2 position) => View.MoveTo(position);
    }
}