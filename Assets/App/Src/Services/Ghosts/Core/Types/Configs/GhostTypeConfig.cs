using UnityEngine;

namespace App.Services.Ghosts.Core.Types.Configs
{
    [CreateAssetMenu(fileName = "GhostTypeConfig", menuName = "Configs/" + nameof(GhostTypeConfig))]
    public class GhostTypeConfig : ScriptableObject
    {
        public GhostType ghost;
        public Sprite icon;
    }
}