using App.Core.Entities;
using App.Services.Ghosts.Parts.Enums;
using UnityEngine;

namespace App.Services.Ghosts.Parts.Views
{
    public class GhostPartSlotView : MonoBehaviour, IView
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

        public void Activate() => gameObject.SetActive(true);

        public void Deactivate() => gameObject.SetActive(false);

        public void ToDefaults()
        {
            if (!_ghostPartView)
                return;
            
            _ghostPartView.transform.SetParent(null);
            _ghostPartView = null;
        }
    }
}