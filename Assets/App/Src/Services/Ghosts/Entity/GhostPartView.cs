using App.Services.Ghosts.Core.Types;
using UnityEngine;

namespace App.Services.Ghosts.Entity
{
    public class GhostPartView : MonoBehaviour 
    {
        [field: SerializeField] public PartType PartType { get; private set; }
    }
}