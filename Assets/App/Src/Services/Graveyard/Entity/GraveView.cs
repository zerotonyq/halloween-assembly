using UnityEngine;

namespace App.Services.Graveyard.Entity
{
    public class GraveView : MonoBehaviour, IGraveView
    {
        public void Deactivate() => gameObject.SetActive(false);

        public void Activate() => gameObject.SetActive(true);
        public void MoveTo(Vector2 position) => transform.position = position;
    }
}