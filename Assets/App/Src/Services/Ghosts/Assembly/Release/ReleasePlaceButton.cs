using System;
using App.Services.Input.Mouse;
using UnityEngine;

namespace App.Services.Ghosts.Assembly.Release
{
    [RequireComponent(typeof(Collider2D))]
    public class ReleasePlaceButton : MonoBehaviour, IClickable
    {
        public event Action ReleaseRequested;
        public void Click() => ReleaseRequested?.Invoke();
    }
}