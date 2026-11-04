using App.Services.Graveyard.Entity;
using UnityEngine;

namespace App.Services.Graveyard
{
    public class GravePlace
    {
        public Vector2 Position;
        public GraveRuntime Grave;
        public bool Empty => Grave == null;

        public GravePlace(Vector2 position) => Position = position;

        public void SetGrave(GraveRuntime graveRuntime)
        {
            Grave = graveRuntime;
            Grave.MoveTo(Position);
        }
    }
}