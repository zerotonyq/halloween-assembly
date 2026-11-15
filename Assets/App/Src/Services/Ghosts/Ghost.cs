using System;
using App.Services.Ghosts.Parts.Views;
using App.Services.Ghosts.Views;
using App.Core.Entities;
using App.Core.Features;
using App.Core.Pool;
using App.Services.Update;

namespace App.Services.Ghosts
{
    public class Ghost : Entity<GhostView>, IPoolable<Ghost>
    {
        public event Action<Ghost> BackToPoolRequested;

        public Ghost(GhostView view, FeatureContainer features = null) : base(view, features)
        {
        }

        public void AddPart(GhostPartView part) => View.AddPart(part);

        public void BackToPool() => BackToPoolRequested?.Invoke(this);
    }
}