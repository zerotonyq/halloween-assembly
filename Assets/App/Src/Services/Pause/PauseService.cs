using System.Collections.Generic;
using App.Services._Base;
using Zenject;

namespace App.Services.Pause
{
    public class PauseService : IPauseService, IGameService
    {
        [Inject] private List<IPausableService> _pausableServices;
        public bool IsPaused { get; private set; }

        public void Pause()
        {
            IsPaused = true;
            
            foreach (var pausableService in _pausableServices) 
                pausableService.Pause();
        }

        public void Resume()
        {
            IsPaused = false;
            
            foreach (var pausableService in _pausableServices) 
                pausableService.Resume();
        }
    }

   
}