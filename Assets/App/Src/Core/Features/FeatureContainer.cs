using System;
using System.Collections.Generic;
using App.Core.Features.Exceptions;
using UnityEngine;

namespace App.Core.Features
{
    public sealed class FeatureContainer
    {
        private readonly Dictionary<Type, IFeature> _features = new();

        public void Add(IFeature feature)
        {
            if (_features.ContainsKey(feature.GetType()))
                throw new FeatureAlreadyRegisteredException(feature.GetType());

            _features.Add(feature.GetType(), feature);
        }

        public void Remove(IFeature feature)
        {
            if (!_features.ContainsKey(feature.GetType()))
                throw new FeatureNotFoundException();

            _features.Remove(feature.GetType());
        }

        public T Get<T>() where T : IFeature
        {
            if (!_features.ContainsKey(typeof(T)))
                throw new FeatureNotFoundException();

            return (T)_features[typeof(T)];
        }

        public TView GetView<TView>(GameObject target) where TView : MonoBehaviour => 
            target.GetComponentInChildren<TView>() ?? throw new FeatureNotFoundException();
    }
}