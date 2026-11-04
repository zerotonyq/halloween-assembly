using System;
using UnityEngine;

namespace App.Services.Abilities
{
    [Serializable]
    public class AbilityConfig
    {
        public UsageTriggerTiming timing;
        public Sprite icon;
        
        [SerializeReference, SubclassSelector]
        public Condition condition;
        
        [SerializeReference, SubclassSelector]
        public Effect effect;
    }
}