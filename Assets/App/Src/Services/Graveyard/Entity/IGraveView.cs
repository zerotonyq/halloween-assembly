using UnityEngine;

namespace App.Services.Graveyard.Entity
{
    public interface IGraveView
    {
        void Deactivate();
        void Activate();
        void MoveTo(Vector2 position);
    }
}