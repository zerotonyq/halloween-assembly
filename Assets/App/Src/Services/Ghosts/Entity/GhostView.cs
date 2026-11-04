using UnityEngine;

namespace App.Services.Ghosts.Entity
{
    public class GhostView : MonoBehaviour
    {
        [SerializeField] private GameObject head;
        [SerializeField] private GameObject body;
        [SerializeField] private GameObject arms;
        [SerializeField] private GameObject legs;
    }
}