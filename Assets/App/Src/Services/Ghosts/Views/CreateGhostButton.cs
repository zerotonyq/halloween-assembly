using App.Services.Ghosts.Assembly;
using App.Services.Input.Mouse;
using UnityEngine;

namespace App.Services.Ghosts.Views
{
    [RequireComponent(typeof(Collider2D))]
    public class CreateGhostButton : MonoBehaviour, IClickable
    {
        private GhostAssemblyView _ghostsAssemblyView;
        public void Construct(GhostAssemblyView ghostsAssemblyView) => _ghostsAssemblyView = ghostsAssemblyView;
        public void Click() => _ghostsAssemblyView.TryCreate();
    }
}