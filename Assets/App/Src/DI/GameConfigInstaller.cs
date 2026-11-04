using App.Services.DayNightCycle;
using App.Services.Graveyard;
using App.Services.Tokens.Config;
using App.Services.UI.Hud;
using UnityEngine;
using Zenject;

namespace App.DI
{
    [CreateAssetMenu(fileName = "GameConfigInstaller", menuName = "DI/" + nameof(GameConfigInstaller))]
    public class GameConfigInstaller : ScriptableObjectInstaller
    {
        [SerializeField] private TokenServiceConfig tokenServiceConfig;
        [SerializeField] private DayNightCycleServiceConfig dayNightCycleServiceConfig;
        [SerializeField] private GraveyardServiceConfig graveyardServiceConfig;
        [SerializeField] private HudServiceConfig hudServiceConfig;
        public override void InstallBindings() 
            => Container.BindInstances(
                tokenServiceConfig, 
                dayNightCycleServiceConfig,
                graveyardServiceConfig,
                hudServiceConfig);
    }
}