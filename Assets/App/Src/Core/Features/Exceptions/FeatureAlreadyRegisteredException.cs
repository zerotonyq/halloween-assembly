using System;

namespace App.Core.Features.Exceptions
{
    public class FeatureAlreadyRegisteredException : Exception
    {
        public FeatureAlreadyRegisteredException(Type t) : base($"Feature {t.Name} is already registered")
        {
        }
    }
}