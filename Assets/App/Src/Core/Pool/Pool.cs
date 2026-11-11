using System.Collections.Generic;

namespace App.Core.Pool
{
    public class Pool<T> where T : class, IPoolable<T>
    {
        private readonly Queue<T> _queue = new();
        
        public void Put(T poolable) => _queue.Enqueue(poolable);

        public T Get() => _queue.TryDequeue(out  var poolable) ? poolable : null;
        
        public void Clear() => _queue.Clear();
    }
    
    public class KeyedPool<K, T> where T : class, IPoolable<T>
    {
        private readonly Dictionary<K, Queue<T>> _pools = new();
        
        public void Put(K key, T poolable)
        {
            if(!_pools.ContainsKey(key))
                _pools.Add(key, new Queue<T>());
            
            _pools[key].Enqueue(poolable);
        }

        public T Get(K key) => _pools.TryGetValue(key, out var pool) ? pool.Dequeue() : null;

        public void Clear()
        {
            foreach (var pool in _pools.Values) 
                pool.Clear();
            
            _pools.Clear();
        }
    }
}