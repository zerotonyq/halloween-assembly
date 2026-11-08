using App.Services.Ghosts.Core.Types;
using UnityEngine;

namespace App.Services.Ghosts.Entity
{
    public class GhostPartSlotView : MonoBehaviour
    {
        [SerializeField] private Transform anchor;
        public PartType partType;
        private GhostPartView _ghostPartView;

        public void Setup(GhostPartView part)
        {
            _ghostPartView = part;
            _ghostPartView.transform.SetParent(anchor);
            _ghostPartView.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        }
    }
}