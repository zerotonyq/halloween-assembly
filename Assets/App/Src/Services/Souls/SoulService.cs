using System;
using App.Services._Base;

namespace App.Services.Souls
{
    public class SoulService : IGameService
    {
        private int _currentCount;
        public event Action<int> Changed;

        public void Increase(int count)
        {
            _currentCount += count;
            Changed?.Invoke(_currentCount);
        }

        public bool TryDecrease(int count)
        {
            if (_currentCount - count < 0)
                return false;
            
            _currentCount -= count;
            Changed?.Invoke(_currentCount);
            return true;
        }
    }
}