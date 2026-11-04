using System;

namespace App.Services.Abilities
{
    [Serializable]
    public abstract class Effect
    {
        public abstract void Apply();
    }
}