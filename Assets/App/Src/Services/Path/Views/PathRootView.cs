using System.Collections.Generic;
using UnityEngine;

namespace App.Services.Path.Views
{
    public class PathRootView : MonoBehaviour
    {
        [field: SerializeField] public List<PathMarkerView> PathMarkers { get; private set; }
    }
}