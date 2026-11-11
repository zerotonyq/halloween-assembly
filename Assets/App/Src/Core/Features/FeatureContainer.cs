using System;
using System.Collections.Generic;
using App.Core.Features.Exceptions;
using UnityEngine;

namespace App.Core.Features
{
    public sealed class FeatureContainer
    {
        private readonly Dictionary<Type, IFeatureHandler> _features = new();

        public void Add(IFeatureHandler feature)
        {
            if (_features.ContainsKey(feature.GetType()))
                throw new FeatureAlreadyRegisteredException(feature.GetType());

            _features.Add(feature.GetType(), feature);
        }

        public void Remove(IFeatureHandler feature)
        {
            if (!_features.ContainsKey(feature.GetType()))
                throw new FeatureNotFoundException();

            _features.Remove(feature.GetType());
        }

        public T Get<T>() where T : IFeatureHandler
        {
            if (!_features.ContainsKey(typeof(T)))
                throw new FeatureNotFoundException();

            return (T)_features[typeof(T)];
        }

        public TView GetView<TView>(GameObject target) where TView : MonoBehaviour => 
            target.GetComponentInChildren<TView>() ?? throw new FeatureNotFoundException();
    }
}