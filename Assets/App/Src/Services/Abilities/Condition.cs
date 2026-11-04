using System;

namespace App.Services.Abilities
{
    [Serializable]
    public abstract class Condition
    {
        public abstract bool Check();
    }
}