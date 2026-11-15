using System.Collections.Generic;
using App.Services._Base;
using Zenject;

namespace App.Services.Update
{
    public class UpdateService : IGameService, ITickable, IFixedTickable
    {
        private readonly Dictionary<TickGroup, List<IDependTickable>> _tickGroups = new();
        private readonly Dictionary<TickGroup, List<IDependFixedTickable>> _fixedTickGroups = new();
        public void Tick()
        {
            foreach (var tickGroup in _tickGroups)
            {
                foreach (var tickable in tickGroup.Value)
                {
                    tickable.Tick();
                }
            }
        }

        public void FixedTick()
        {
            foreach (var tickGroup in _fixedTickGroups)
            {
                foreach (var tickable in tickGroup.Value)
                {
                    tickable.FixedTick();
                }
            }
        }

        public void AddTickable(TickGroup group, IDependTickable tickable)
        {
            if (!_tickGroups.ContainsKey(group))
                _tickGroups.Add(group, new List<IDependTickable>());
            
            _tickGroups[group].Add(tickable);
        }
        
        public void RemoveTickable(TickGroup group, IDependTickable tickable)
        {
            if (!_tickGroups.TryGetValue(group, out var tickGroup))
                return;

            if (!tickGroup.Contains(tickable))
                return;
            
            tickGroup.Remove(tickable);
        }
        
        public void AddFixedTickable(TickGroup group, IDependFixedTickable tickable)
        {
            if (!_fixedTickGroups.ContainsKey(group))
                _fixedTickGroups.Add(group, new List<IDependFixedTickable>());
            
            _fixedTickGroups[group].Add(tickable);
        }
        
        public void RemoveFixedTickable(TickGroup group, IDependFixedTickable tickable)
        {
            if (!_fixedTickGroups.TryGetValue(group, out var tickGroup))
                return;

            if (!tickGroup.Contains(tickable))
                return;
            
            tickGroup.Remove(tickable);
        }
    }

    public interface IDependTickable
    {
        void Tick();
    }

    public interface IDependFixedTickable
    {
        void FixedTick();
    }

    public enum TickGroup
    {
        Entities
    }
}