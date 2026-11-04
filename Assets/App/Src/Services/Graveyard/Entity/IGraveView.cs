using System;
using UnityEngine;

namespace App.Services.Graveyard.Entity
{
    public interface IGraveView
    {
        event Action Clicked;
        Vector2 Position { get; }
        void Deactivate();
        void Activate();
        void MoveTo(Vector2 position);
    }
}