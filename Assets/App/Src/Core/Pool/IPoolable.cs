using System;

namespace App.Core.Pool
{
    public interface IPoolable<T>
    {
        event Action<T> BackToPoolRequested;
        void BackToPool();
    }
}