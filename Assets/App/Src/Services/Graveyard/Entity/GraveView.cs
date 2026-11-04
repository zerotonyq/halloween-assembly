using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace App.Services.Graveyard.Entity
{
    public class GraveView : MonoBehaviour, IGraveView, IPointerClickHandler
    {
        public event Action Clicked;
        public Vector2 Position => transform.position;
        public void Deactivate() => gameObject.SetActive(false);

        public void Activate() => gameObject.SetActive(true);
        public void MoveTo(Vector2 position) => transform.position = position;
        public void OnPointerClick(PointerEventData eventData) => Clicked?.Invoke();
    }
}