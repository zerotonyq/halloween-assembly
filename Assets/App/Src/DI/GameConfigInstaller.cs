using App.Services.DayNightCycle;
using App.Services.Tokens.Config;
using UnityEngine;
using Zenject;

namespace App.DI
{
    [CreateAssetMenu(fileName = "GameConfigInstaller", menuName = "DI/" + nameof(GameConfigInstaller))]
    public class GameConfigInstaller : ScriptableObjectInstaller
    {
        [SerializeField] private TokenServiceConfig tokenServiceConfig;
        [SerializeField] private DayNightCycleServiceConfig dayNightCycleServiceConfig;
        public override void InstallBindings() 
            => Container.BindInstances(
                tokenServiceConfig, 
                dayNightCycleServiceConfig);
    }
}