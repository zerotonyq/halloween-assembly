using UnityEngine;

namespace App.Services.Ghosts.Assembly.Release
{
    public class ReleasePlaceView : MonoBehaviour
    {
        [SerializeField] private ReleasePlaceButton releasePlaceButton;
        [SerializeField] private Transform place;
        private GhostAssemblyMachineView _machineView;

        public void Construct(GhostAssemblyMachineView machineView)
        {
            releasePlaceButton.ReleaseRequested += Release;
            _machineView = machineView;
        }

        private void Release() => _machineView.Release(place.position);
    }
    
}