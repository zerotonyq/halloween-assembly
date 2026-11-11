using System;
using App.Core.Entities;
using App.Core.Pool;
using App.Services.Ghosts.Enums;
using App.Services.Ghosts.Parts.Enums;
using UnityEngine;

namespace App.Services.Ghosts.Parts.Views
{
    public class GhostPartView : MonoBehaviour, IView, IPoolable<GhostPartView> 
    {
        [field: SerializeField] public PartType PartType { get; private set; }
        [field: SerializeField] public GhostType GhostType { get; private set; }
        public event Action<GhostPartView> BackToPoolRequested;
        public void BackToPool() => BackToPoolRequested?.Invoke(this);
        
        public void Activate() => gameObject.SetActive(true);

        public void Deactivate() => gameObject.SetActive(false);

        public void ToDefaults() => BackToPoolRequested = null;
    }
}