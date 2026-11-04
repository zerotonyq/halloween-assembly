using System;
using System.Collections;
using UnityEngine;

namespace App.Common
{
    public class CoroutineHandler : MonoBehaviour
    {
        private Coroutine _coroutine;
        
        public void AddNewCoroutineAndStart(Func<IEnumerator> coroutine)
        {
            _coroutine = StartCoroutine(coroutine());
        }

        public void StopCoroutineAndClear()
        {
            StopCoroutine(_coroutine);
            _coroutine = null;
        }
    }
}