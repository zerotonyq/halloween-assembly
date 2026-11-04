using UnityEngine;

namespace App.Services.Ghosts.Core.Types.Configs
{
    [CreateAssetMenu(fileName = "PartTypeConfig", menuName = "Configs/" + nameof(PartTypeConfig))]
    public class PartTypeConfig : ScriptableObject
    {
        public PartType part;
        public Sprite icon;
    }
}