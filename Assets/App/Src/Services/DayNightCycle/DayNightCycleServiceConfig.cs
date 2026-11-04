using UnityEngine;

namespace App.Services.DayNightCycle
{
    [CreateAssetMenu(fileName =  "DayNightCycleServiceConfig", menuName = "Configs/Services/" + nameof(DayNightCycleServiceConfig))]
    public class DayNightCycleServiceConfig : ScriptableObject
    {
        public float dayLengthSeconds;
        public float nightLengthSeconds;
        public float startTimeHours;
    }
}