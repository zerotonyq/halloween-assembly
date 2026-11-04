using System;
using App.Common;
using App.Services._Base;
using App.Services.Pause;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace App.Services.DayNightCycle
{
    public class DayNightCycleService : IGameService, ITickable, IPausableService
    {
        public event Action<DayNightCycleState> StateChanged;
        public int CurrentHour => (int)(_dayNightToRealTimeMapModifier * _currentTimeSeconds / Constants.SecondsInHour);
        
        public bool Started { get; set; }
        public bool Paused { get; private set; }

        private float _wholeDaySeconds;
        private float _currentTimeSeconds;
        private DayNightCycleState _currentState;
        private float _dayNightToRealTimeMapModifier;
        
        [Inject] private DayNightCycleServiceConfig _config;

        public UniTask InitializeAsync()
        {
            CalculateDataFromConfig();
            return UniTask.CompletedTask;
        }

        public UniTask StartAsync()
        {
            Started = true;
            TryChangeState();
            return UniTask.CompletedTask;
        }

        public void Tick()
        {
            if (!Started)
                return;

            if (Paused)
                return;
            
            _currentTimeSeconds += Time.deltaTime;
            
            TryChangeState();
            
            if (_currentTimeSeconds >= _wholeDaySeconds)
                _currentTimeSeconds = 0;
        }

        public void Pause() => Paused = true;

        public void Resume() => Paused = false;

        private void CalculateDataFromConfig()
        {
            _wholeDaySeconds = _config.dayLengthSeconds + _config.nightLengthSeconds;
            _dayNightToRealTimeMapModifier = Constants.WholeRealDaySeconds / _wholeDaySeconds;
            _currentTimeSeconds = Constants.SecondsInHour * _config.startTimeHours / _dayNightToRealTimeMapModifier;
        }

        private void TryChangeState()
        {
            if (_currentTimeSeconds > 0f && _currentTimeSeconds < _config.nightLengthSeconds)
            {
                _currentState = DayNightCycleState.Night;
                StateChanged?.Invoke(_currentState);
            }
            else if (_currentTimeSeconds > _config.nightLengthSeconds)
            {
                _currentState = DayNightCycleState.Day;
                StateChanged?.Invoke(_currentState);
            }
        }
    }

    public enum DayNightCycleState
    {
        Day,
        Night
    }

    
}